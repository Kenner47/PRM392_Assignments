using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Carts;
using ApplicationLayer.DTOs.Response.Carts;
using AutoMapper;
using DomainLayer.Entities;
using DomainLayer.InterfaceJWT;
using DomainLayer.InterfaceRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.Services.Carts
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IProductVariantRepository _variantRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        public CartService(
            ICartRepository cartRepository,
            ICartItemRepository cartItemRepository,
            IProductVariantRepository variantRepository,
            ICurrentUserService currentUserService,
            IMapper mapper)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _variantRepository = variantRepository;
            _currentUserService = currentUserService;
            _mapper = mapper;
        }

        public async Task<ApiResponse<CartResp>> GetCartAsync()
        {
            try
            {
                var userId = _currentUserService.GetUserId();
                var cart = await _cartRepository.GetCartWithItemsAndProductsAsync(userId);
                
                if (cart == null)
                {
                    cart = new Cart { UserId = userId };
                    await _cartRepository.AddAsync(cart);
                    await _cartRepository.SaveChangesAsync();
                }

                var cartResp = MapCartToResponse(cart);
                return ApiResponse<CartResp>.SuccessResponse(cartResp, "Lấy giỏ hàng thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<CartResp>.ErrorResponse(ResponseCode.Unauthorized, "Vui lòng đăng nhập");
            }
            catch (Exception ex)
            {
                return ApiResponse<CartResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CartResp>> AddToCartAsync(AddToCartReq request)
        {
            try
            {
                var userId = _currentUserService.GetUserId();

                var cart = await _cartRepository.GetByUserIdWithItemsAsync(userId);
                if (cart == null)
                {
                    cart = new Cart { UserId = userId };
                    await _cartRepository.AddAsync(cart);
                    await _cartRepository.SaveChangesAsync();
                }

                var variant = await _variantRepository.GetByIdWithProductAsync(request.ProductVariantId);
                if (variant == null || !variant.IsActive)
                {
                    return ApiResponse<CartResp>.ErrorResponse(ResponseCode.NotFound, "Sản phẩm không tồn tại hoặc đã ngừng bán");
                }

                if (variant.StockQuantity < request.Quantity)
                {
                    return ApiResponse<CartResp>.ErrorResponse(ResponseCode.BadRequest, $"Chỉ còn {variant.StockQuantity} sản phẩm trong kho");
                }

                var existingItem = await _cartItemRepository.GetByCartAndVariantAsync(cart.Id, request.ProductVariantId);
                if (existingItem != null)
                {
                    var newQuantity = existingItem.Quantity + request.Quantity;
                    if (newQuantity > variant.StockQuantity)
                    {
                        return ApiResponse<CartResp>.ErrorResponse(ResponseCode.BadRequest, $"Tổng số lượng vượt quá tồn kho ({variant.StockQuantity})");
                    }
                    
                    existingItem.Quantity = newQuantity;
                    _cartItemRepository.Update(existingItem);
                }
                else
                {
                    var cartItem = new CartItem
                    {
                        CartId = cart.Id,
                        ProductVariantId = request.ProductVariantId,
                        Quantity = request.Quantity
                    };
                    await _cartItemRepository.AddAsync(cartItem);
                }

                await _cartItemRepository.SaveChangesAsync();

                var updatedCart = await _cartRepository.GetCartWithItemsAndProductsAsync(userId);
                var cartResp = MapCartToResponse(updatedCart);
                
                return ApiResponse<CartResp>.SuccessResponse(cartResp, "Thêm vào giỏ hàng thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<CartResp>.ErrorResponse(ResponseCode.Unauthorized, "Vui lòng đăng nhập");
            }
            catch (Exception ex)
            {
                return ApiResponse<CartResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CartResp>> UpdateCartItemAsync(UpdateCartItemReq request)
        {
            try
            {
                var userId = _currentUserService.GetUserId();

                var cart = await _cartRepository.GetByUserIdWithItemsAsync(userId);
                if (cart == null)
                {
                    return ApiResponse<CartResp>.ErrorResponse(ResponseCode.NotFound, "Giỏ hàng không tồn tại");
                }

                var cartItem = await _cartItemRepository.GetByIdAsync(request.CartItemId);
                if (cartItem == null || cartItem.CartId != cart.Id)
                {
                    return ApiResponse<CartResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy sản phẩm trong giỏ hàng");
                }

                var variant = await _variantRepository.GetByIdAsync(cartItem.ProductVariantId);
                if (request.Quantity > variant.StockQuantity)
                {
                    return ApiResponse<CartResp>.ErrorResponse(ResponseCode.BadRequest, $"Chỉ còn {variant.StockQuantity} sản phẩm trong kho");
                }

                cartItem.Quantity = request.Quantity;
                _cartItemRepository.Update(cartItem);
                await _cartItemRepository.SaveChangesAsync();

                var updatedCart = await _cartRepository.GetCartWithItemsAndProductsAsync(userId);
                var cartResp = MapCartToResponse(updatedCart);
                
                return ApiResponse<CartResp>.SuccessResponse(cartResp, "Cập nhật giỏ hàng thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<CartResp>.ErrorResponse(ResponseCode.Unauthorized, "Vui lòng đăng nhập");
            }
            catch (Exception ex)
            {
                return ApiResponse<CartResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> RemoveCartItemAsync(Guid cartItemId)
        {
            try
            {
                var userId = _currentUserService.GetUserId();

                var cart = await _cartRepository.GetByUserIdWithItemsAsync(userId);
                if (cart == null)
                {
                    return ApiResponse<bool>.ErrorResponse(ResponseCode.NotFound, "Giỏ hàng không tồn tại");
                }

                var cartItem = await _cartItemRepository.GetByIdAsync(cartItemId);
                if (cartItem == null || cartItem.CartId != cart.Id)
                {
                    return ApiResponse<bool>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy sản phẩm trong giỏ hàng");
                }

                _cartItemRepository.Delete(cartItem);
                await _cartItemRepository.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Xóa sản phẩm khỏi giỏ hàng thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<bool>.ErrorResponse(ResponseCode.Unauthorized, "Vui lòng đăng nhập");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> ClearCartAsync()
        {
            try
            {
                var userId = _currentUserService.GetUserId();

                var cart = await _cartRepository.GetByUserIdWithItemsAsync(userId);
                if (cart == null)
                {
                    return ApiResponse<bool>.SuccessResponse(true, "Giỏ hàng đã trống");
                }

                var cartItems = await _cartItemRepository.GetByCartIdAsync(cart.Id);
                _cartItemRepository.DeleteRange(cartItems);
                await _cartItemRepository.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Xóa toàn bộ giỏ hàng thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<bool>.ErrorResponse(ResponseCode.Unauthorized, "Vui lòng đăng nhập");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        private CartResp MapCartToResponse(Cart cart)
        {
            var items = new List<CartItemResp>();
            decimal subtotal = 0;
            int totalItems = 0;

            if (cart.CartItems != null)
            {
                foreach (var item in cart.CartItems)
                {
                    var variant = item.ProductVariant;
                    var product = variant?.Product;
                    var unitPrice = (product?.BasePrice ?? 0) + (variant?.PriceAdjustment ?? 0);
                    var itemSubtotal = unitPrice * item.Quantity;

                    items.Add(new CartItemResp
                    {
                        Id = item.Id,
                        ProductVariantId = item.ProductVariantId,
                        ProductId = product?.Id ?? Guid.Empty,
                        ProductName = product?.ProductName ?? "",
                        BrandName = product?.Brand?.BrandName ?? "",
                        Size = variant?.Size,
                        Color = variant?.Color,
                        Sku = variant?.Sku ?? "",
                        ImageUrl = product?.ProductImages?.FirstOrDefault(i => i.IsPrimary)?.ImageUrl,
                        UnitPrice = unitPrice,
                        Quantity = item.Quantity,
                        Subtotal = itemSubtotal,
                        StockQuantity = variant?.StockQuantity ?? 0,
                        IsAvailable = (variant?.IsActive ?? false) && (variant?.StockQuantity ?? 0) >= item.Quantity
                    });

                    subtotal += itemSubtotal;
                    totalItems += item.Quantity;
                }
            }

            return new CartResp
            {
                Id = cart.Id,
                UserId = cart.UserId,
                Items = items,
                Subtotal = subtotal,
                TotalItems = totalItems
            };
        }
    }
}
