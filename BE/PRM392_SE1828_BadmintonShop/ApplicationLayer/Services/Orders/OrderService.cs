using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Orders;
using ApplicationLayer.DTOs.Response.Orders;
using AutoMapper;
using DomainLayer.Entities;
using DomainLayer.InterfaceJWT;
using DomainLayer.InterfaceRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.Services.Orders
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderDetailRepository _orderDetailRepository;
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IProductVariantRepository _variantRepository;
        private readonly IVoucherRepository _voucherRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        public OrderService(
            IOrderRepository orderRepository,
            IOrderDetailRepository orderDetailRepository,
            ICartRepository cartRepository,
            ICartItemRepository cartItemRepository,
            IProductVariantRepository variantRepository,
            IVoucherRepository voucherRepository,
            IAddressRepository addressRepository,
            IPaymentRepository paymentRepository,
            ICurrentUserService currentUserService,
            IMapper mapper)
        {
            _orderRepository = orderRepository;
            _orderDetailRepository = orderDetailRepository;
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _variantRepository = variantRepository;
            _voucherRepository = voucherRepository;
            _addressRepository = addressRepository;
            _paymentRepository = paymentRepository;
            _currentUserService = currentUserService;
            _mapper = mapper;
        }

        public async Task<ApiResponse<OrderResp>> CreateOrderAsync(CreateOrderReq request)
        {
            try
            {
                // Get current user ID (token)
                var userId = _currentUserService.GetUserId();

                using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

                // 1) Get cart theo userId, include items + product info
                var cart = await _cartRepository.GetCartWithItemsAndProductsAsync(userId);
                if (cart == null || !cart.CartItems.Any())
                    return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.BadRequest, "Giỏ hàng trống");

                // 2) Validate stock
                foreach (var item in cart.CartItems)
                {
                    var variantDb = await _variantRepository.GetByIdAsync(item.ProductVariantId);
                    if (variantDb == null || !variantDb.IsActive)
                        return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.BadRequest,
                            $"Sản phẩm {item.ProductVariant?.Product?.ProductName} không còn bán");

                    if (variantDb.StockQuantity < item.Quantity)
                        return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.BadRequest,
                            $"Sản phẩm {item.ProductVariant?.Product?.ProductName} chỉ còn {variantDb.StockQuantity} trong kho");
                }

                // 3) Calculate subtotal
                decimal subtotal = 0m;
                foreach (var item in cart.CartItems)
                {
                    var unitPrice = item.ProductVariant.Product.BasePrice + item.ProductVariant.PriceAdjustment;
                    subtotal += unitPrice * item.Quantity;
                }

                // 4) Apply voucher
                decimal discountAmount = 0m;
                Guid? voucherId = null;

                if (request.VoucherId.HasValue)
                {
                    var voucher = await _voucherRepository.GetByIdAsync(request.VoucherId.Value);
                    if (voucher != null)
                    {
                        var isValid = await _voucherRepository.IsVoucherValidAsync(voucher.Code, subtotal);
                        if (isValid)
                        {
                            if (voucher.DiscountAmount > 0)
                            {
                                discountAmount = voucher.DiscountAmount;
                            }
                            else if (voucher.DiscountPercentage > 0)
                            {
                                discountAmount = subtotal * voucher.DiscountPercentage / 100m;
                                if (voucher.MaximumDiscountAmount > 0 && discountAmount > voucher.MaximumDiscountAmount)
                                    discountAmount = voucher.MaximumDiscountAmount;
                            }
                            voucherId = voucher.Id;
                        }
                    }
                }

                // 5) Shipping info
                string shippingAddress, recipientName, recipientPhone;

                if (request.AddressId.HasValue)
                {
                    var address = await _addressRepository.GetByIdAsync(request.AddressId.Value);
                    if (address == null || address.UserId != userId)
                        return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.NotFound, "Địa chỉ không tồn tại");

                    if (string.IsNullOrWhiteSpace(address.RecipientName) || string.IsNullOrWhiteSpace(address.Phone))
                        return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.BadRequest, "Địa chỉ này thiếu tên/SDT người nhận");

                    recipientName = address.RecipientName;
                    recipientPhone = address.Phone;
                    shippingAddress = $"{address.DetailAddress}, {address.Ward}, {address.District}, {address.Province}";
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(request.RecipientName) ||
                        string.IsNullOrWhiteSpace(request.RecipientPhone) ||
                        string.IsNullOrWhiteSpace(request.ShippingAddress))
                        return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.BadRequest, "Vui lòng nhập đầy đủ thông tin giao hàng");

                    recipientName = request.RecipientName!;
                    recipientPhone = request.RecipientPhone!;
                    shippingAddress = request.ShippingAddress!;
                }

                // 6) Fees + total
                decimal shippingFee = 30000m;
                decimal totalAmount = subtotal + shippingFee - discountAmount;
                if (totalAmount < 0) totalAmount = 0;

                // 7) Order number
                var orderNumber = await _orderRepository.GenerateOrderNumberAsync();

                // 8) Create order
                var order = new Order
                {
                    UserId = userId,
                    VoucherId = voucherId,
                    OrderNumber = orderNumber,
                    Status = OrderStatus.Pending,
                    RecipientName = recipientName,
                    RecipientPhone = recipientPhone,
                    ShippingAddress = shippingAddress,
                    Subtotal = subtotal,
                    ShippingFee = shippingFee,
                    DiscountAmount = discountAmount,
                    TotalAmount = totalAmount,
                    PaymentMethod = request.PaymentMethod,
                    PaymentStatus = PaymentStatus.Pending,

                    Notes = request.Notes ?? string.Empty,
                    CancelledReason = string.Empty
                };

                await _orderRepository.AddAsync(order);
                await _orderRepository.SaveChangesAsync();

                // 9) Details + reserve stock
                foreach (var item in cart.CartItems)
                {
                    var variantDb = await _variantRepository.GetByIdAsync(item.ProductVariantId);
                    var product = item.ProductVariant.Product;
                    var unitPrice = product.BasePrice + item.ProductVariant.PriceAdjustment;

                    var orderDetail = new OrderDetail
                    {
                        OrderId = order.Id,
                        ProductVariantId = item.ProductVariantId,
                        ProductName = product.ProductName,
                        VariantInfo = $"{item.ProductVariant.Size} - {item.ProductVariant.Color}".Trim(' ', '-'),
                        UnitPrice = unitPrice,
                        Quantity = item.Quantity,
                        Subtotal = unitPrice * item.Quantity
                    };

                    await _orderDetailRepository.AddAsync(orderDetail);

                    variantDb!.StockQuantity -= item.Quantity;
                    _variantRepository.Update(variantDb);
                }

                await _orderDetailRepository.SaveChangesAsync();
                await _variantRepository.SaveChangesAsync();

                // 10) Voucher usedcount (COD only)
                if (voucherId.HasValue && request.PaymentMethod == PaymentMethod.COD)
                {
                    var voucher = await _voucherRepository.GetByIdAsync(voucherId.Value);
                    if (voucher != null)
                    {
                        voucher.UsedCount++;
                        _voucherRepository.Update(voucher);
                        await _voucherRepository.SaveChangesAsync();
                    }
                }

                // 11) Payment record
                var now = DateTime.UtcNow;

                var payment = new Payment
                {
                    OrderId = order.Id,
                    TransactionId = $"INIT-{orderNumber}-{now:yyyyMMddHHmmss}",
                    PaymentMethod = request.PaymentMethod,
                    Status = PaymentStatus.Pending,
                    Amount = totalAmount,

                    ResponseData = string.Empty,
                    Notes = string.Empty,

                    CreatedAt = now,
                    UpdatedAt = now
                };

                await _paymentRepository.AddAsync(payment);
                await _paymentRepository.SaveChangesAsync();

                // 12) Clear cart
                _cartItemRepository.DeleteRange(cart.CartItems);
                await _cartItemRepository.SaveChangesAsync();

                var orderResp = await MapOrderToResponse(order);

                scope.Complete();
                return ApiResponse<OrderResp>.SuccessResponse(orderResp, "Tạo đơn hàng thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.Unauthorized, "Vui lòng đăng nhập");
            }
            catch (Exception ex)
            {
                return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<OrderListResp>> GetUserOrdersAsync(PaginationReq pagination)
        {
            try
            {
                var userId = _currentUserService.GetUserId();

                var (orders, totalCount) = await _orderRepository.GetPagedByUserIdAsync(userId, pagination.Page, pagination.PageSize);
                var orderResps = new List<OrderResp>();

                foreach (var order in orders)
                {
                    orderResps.Add(await MapOrderToResponse(order));
                }

                var response = new OrderListResp
                {
                    Orders = orderResps,
                    Pagination = new PaginationResp
                    {
                        Page = pagination.Page,
                        PageSize = pagination.PageSize,
                        Total = totalCount
                    }
                };

                return ApiResponse<OrderListResp>.SuccessResponse(response, "Lấy danh sách đơn hàng thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<OrderListResp>.ErrorResponse(ResponseCode.Unauthorized, "Vui lòng đăng nhập");
            }
            catch (Exception ex)
            {
                return ApiResponse<OrderListResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<OrderDetailFullResp>> GetOrderByIdAsync(Guid orderId)
        {
            try
            {
                var userId = _currentUserService.GetUserId();

                var order = await _orderRepository.GetByIdWithDetailsAsync(orderId);
                if (order == null)
                {
                    return ApiResponse<OrderDetailFullResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy đơn hàng");
                }

                if (order.UserId != userId)
                {
                    return ApiResponse<OrderDetailFullResp>.ErrorResponse(ResponseCode.Forbidden, "Không có quyền truy cập đơn hàng này");
                }

                var orderResp = await MapOrderToDetailFullResponse(order);
                return ApiResponse<OrderDetailFullResp>.SuccessResponse(orderResp, "Lấy thông tin đơn hàng thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<OrderDetailFullResp>.ErrorResponse(ResponseCode.Unauthorized, "Vui lòng đăng nhập");
            }
            catch (Exception ex)
            {
                return ApiResponse<OrderDetailFullResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> CancelOrderAsync(CancelOrderReq request)
        {
            try
            {
                var userId = _currentUserService.GetUserId();

                var order = await _orderRepository.GetByIdWithDetailsAsync(request.OrderId);
                if (order == null)
                {
                    return ApiResponse<bool>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy đơn hàng");
                }

                if (order.UserId != userId)
                {
                    return ApiResponse<bool>.ErrorResponse(ResponseCode.Forbidden, "Không có quyền hủy đơn hàng này");
                }

                if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Confirmed)
                {
                    return ApiResponse<bool>.ErrorResponse(ResponseCode.BadRequest, "Chỉ có thể hủy đơn hàng ở trạng thái Chờ xử lý hoặc Đã xác nhận");
                }

                await RestoreStockAndVoucher(order);

                order.Status = OrderStatus.Cancelled;
                order.CancelledReason = request.Reason;
                order.CancelledAt = DateTime.UtcNow;

                _orderRepository.Update(order);
                await _orderRepository.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Hủy đơn hàng thành công");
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

        // Admin tạo đơn hàng trực tiếp (không qua Cart)
        public async Task<ApiResponse<OrderResp>> AdminCreateOrderAsync(AdminCreateOrderReq request)
        {
            try
            {
                using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

                // 1) Validate items và lấy thông tin variants
                var variantInfos = new List<(ProductVariant variant, AdminOrderItemReq item)>();
                
                foreach (var item in request.Items)
                {
                    var variant = await _variantRepository.GetByIdAsync(item.ProductVariantId);
                    if (variant == null || !variant.IsActive)
                    {
                        return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.BadRequest,
                            $"Sản phẩm variant {item.ProductVariantId} không tồn tại hoặc không còn bán");
                    }

                    if (variant.StockQuantity < item.Quantity)
                    {
                        return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.BadRequest,
                            $"Sản phẩm {variant.Product?.ProductName} ({variant.Sku}) chỉ còn {variant.StockQuantity} trong kho");
                    }

                    variantInfos.Add((variant, item));
                }

                // 2) Tính subtotal
                decimal subtotal = 0m;
                foreach (var (variant, item) in variantInfos)
                {
                    var unitPrice = item.CustomPrice ?? (variant.Product!.BasePrice + variant.PriceAdjustment);
                    subtotal += unitPrice * item.Quantity;
                }

                // 3) Apply voucher (nếu có)
                decimal discountAmount = 0m;
                Guid? voucherId = null;

                if (request.VoucherId.HasValue)
                {
                    var voucher = await _voucherRepository.GetByIdAsync(request.VoucherId.Value);
                    if (voucher != null)
                    {
                        var isValid = await _voucherRepository.IsVoucherValidAsync(voucher.Code, subtotal);
                        if (isValid)
                        {
                            if (voucher.DiscountAmount > 0)
                            {
                                discountAmount = voucher.DiscountAmount;
                            }
                            else if (voucher.DiscountPercentage > 0)
                            {
                                discountAmount = subtotal * voucher.DiscountPercentage / 100m;
                                if (voucher.MaximumDiscountAmount > 0 && discountAmount > voucher.MaximumDiscountAmount)
                                    discountAmount = voucher.MaximumDiscountAmount;
                            }
                            voucherId = voucher.Id;
                        }
                    }
                }

                // 4) Tính tổng
                decimal shippingFee = request.ShippingFee;
                decimal totalAmount = subtotal + shippingFee - discountAmount;
                if (totalAmount < 0) totalAmount = 0;

                // 5) Tạo order number
                var orderNumber = await _orderRepository.GenerateOrderNumberAsync();

                // 6) Tạo order - Nếu không có UserId, dùng Admin UserId
                var adminUserId = _currentUserService.GetUserId();

                var order = new Order
                {
                    UserId = request.UserId ?? adminUserId, // Dùng Admin nếu khách vãng lai
                    VoucherId = voucherId,
                    OrderNumber = orderNumber,
                    Status = OrderStatus.Confirmed, // Admin tạo thì mặc định Confirmed
                    RecipientName = request.RecipientName,
                    RecipientPhone = request.RecipientPhone,
                    ShippingAddress = request.ShippingAddress,
                    Subtotal = subtotal,
                    ShippingFee = shippingFee,
                    DiscountAmount = discountAmount,
                    TotalAmount = totalAmount,
                    PaymentMethod = request.PaymentMethod,
                    PaymentStatus = request.PaymentMethod == PaymentMethod.COD ? PaymentStatus.Pending : PaymentStatus.Pending,
                    Notes = request.Notes ?? $"[Admin tạo đơn] {DateTime.UtcNow:dd/MM/yyyy HH:mm}",
                    CancelledReason = string.Empty
                };

                await _orderRepository.AddAsync(order);
                await _orderRepository.SaveChangesAsync();

                // 7) Tạo order details và trừ stock
                foreach (var (variant, item) in variantInfos)
                {
                    var unitPrice = item.CustomPrice ?? (variant.Product!.BasePrice + variant.PriceAdjustment);

                    var orderDetail = new OrderDetail
                    {
                        OrderId = order.Id,
                        ProductVariantId = variant.Id,
                        ProductName = variant.Product!.ProductName,
                        VariantInfo = $"{variant.Size} - {variant.Color}".Trim(' ', '-'),
                        UnitPrice = unitPrice,
                        Quantity = item.Quantity,
                        Subtotal = unitPrice * item.Quantity
                    };

                    await _orderDetailRepository.AddAsync(orderDetail);

                    // Trừ stock
                    variant.StockQuantity -= item.Quantity;
                    _variantRepository.Update(variant);
                }

                await _orderDetailRepository.SaveChangesAsync();
                await _variantRepository.SaveChangesAsync();

                // 8) Tăng voucher usage count
                if (voucherId.HasValue)
                {
                    var voucher = await _voucherRepository.GetByIdAsync(voucherId.Value);
                    if (voucher != null)
                    {
                        voucher.UsedCount++;
                        _voucherRepository.Update(voucher);
                        await _voucherRepository.SaveChangesAsync();
                    }
                }

                // 9) Tạo payment record
                var now = DateTime.UtcNow;
                var payment = new Payment
                {
                    OrderId = order.Id,
                    TransactionId = $"ADMIN-{orderNumber}-{now:yyyyMMddHHmmss}",
                    PaymentMethod = request.PaymentMethod,
                    Status = PaymentStatus.Pending,
                    Amount = totalAmount,
                    ResponseData = string.Empty,
                    Notes = $"Đơn hàng được Admin tạo",
                    CreatedAt = now,
                    UpdatedAt = now
                };

                await _paymentRepository.AddAsync(payment);
                await _paymentRepository.SaveChangesAsync();

                var orderResp = await MapOrderToResponse(order);

                scope.Complete();
                return ApiResponse<OrderResp>.SuccessResponse(orderResp, "Admin tạo đơn hàng thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.Unauthorized, "Vui lòng đăng nhập");
            }
            catch (Exception ex)
            {
                return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<OrderListResp>> GetAllOrdersAsync(OrderSearchReq request)
        {
            try
            {
                var query = await _orderRepository.GetPagedAsync(
                    o => (!request.Status.HasValue || o.Status == request.Status.Value) &&
                         (!request.FromDate.HasValue || o.CreatedAt >= request.FromDate.Value) &&
                         (!request.ToDate.HasValue || o.CreatedAt <= request.ToDate.Value) &&
                         (string.IsNullOrEmpty(request.OrderNumber) || o.OrderNumber.Contains(request.OrderNumber)) &&
                         (!request.UserId.HasValue || o.UserId == request.UserId.Value) &&
                         (string.IsNullOrEmpty(request.RecipientPhone) || o.RecipientPhone.Contains(request.RecipientPhone)),
                    request.Page,
                    request.PageSize,
                    o => o.CreatedAt,
                    false
                );

                var orderResps = new List<OrderResp>();
                foreach (var order in query.Items)
                {
                    orderResps.Add(await MapOrderToResponse(order));
                }

                var response = new OrderListResp
                {
                    Orders = orderResps,
                    Pagination = new PaginationResp
                    {
                        Page = request.Page,
                        PageSize = request.PageSize,
                        Total = query.TotalCount
                    }
                };

                return ApiResponse<OrderListResp>.SuccessResponse(response, "Lấy danh sách đơn hàng thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<OrderListResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        // Admin lấy chi tiết đơn hàng (không kiểm tra quyền sở hữu)
        public async Task<ApiResponse<OrderDetailFullResp>> AdminGetOrderByIdAsync(Guid orderId)
        {
            try
            {
                var order = await _orderRepository.GetByIdWithDetailsAsync(orderId);
                if (order == null)
                {
                    return ApiResponse<OrderDetailFullResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy đơn hàng");
                }

                var orderResp = await MapOrderToDetailFullResponse(order);
                return ApiResponse<OrderDetailFullResp>.SuccessResponse(orderResp, "Lấy thông tin đơn hàng thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<OrderDetailFullResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<OrderResp>> UpdateOrderStatusAsync(UpdateOrderStatusReq request)
        {
            try
            {
                var order = await _orderRepository.GetByIdAsync(request.OrderId);
                if (order == null)
                {
                    return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy đơn hàng");
                }

                // Validate status transition
                var validTransition = ValidateStatusTransition(order.Status, request.Status);
                if (!validTransition.isValid)
                {
                    return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.BadRequest, validTransition.message);
                }

                // Update payment status when order completed
                if (request.Status == OrderStatus.Completed && order.PaymentMethod == PaymentMethod.COD)
                {
                    order.PaymentStatus = PaymentStatus.Paid;
                    
                    // Update payment record
                    var payment = await _paymentRepository.GetByOrderIdAsync(order.Id);
                    if (payment != null)
                    {
                        payment.Status = PaymentStatus.Paid;
                        payment.PaidAt = DateTime.UtcNow;
                        _paymentRepository.Update(payment);
                        await _paymentRepository.SaveChangesAsync();
                    }
                }

                order.Status = request.Status;
                if (!string.IsNullOrWhiteSpace(request.Notes))
                {
                    order.Notes = request.Notes;
                }

                _orderRepository.Update(order);
                await _orderRepository.SaveChangesAsync();

                var orderResp = await MapOrderToResponse(order);
                return ApiResponse<OrderResp>.SuccessResponse(orderResp, "Cập nhật trạng thái đơn hàng thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<OrderResp>> AdminUpdateOrderAsync(AdminUpdateOrderReq request)
        {
            try
            {
                var order = await _orderRepository.GetByIdAsync(request.OrderId);
                if (order == null)
                {
                    return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy đơn hàng");
                }

                // Chỉ cho phép cập nhật khi đơn chưa hoàn thành hoặc hủy
                if (order.Status == OrderStatus.Completed || order.Status == OrderStatus.Cancelled)
                {
                    return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.BadRequest, 
                        "Không thể cập nhật đơn hàng đã hoàn thành hoặc đã hủy");
                }

                // Update các field nếu có giá trị mới
                if (!string.IsNullOrWhiteSpace(request.RecipientName))
                    order.RecipientName = request.RecipientName;

                if (!string.IsNullOrWhiteSpace(request.RecipientPhone))
                    order.RecipientPhone = request.RecipientPhone;

                if (!string.IsNullOrWhiteSpace(request.ShippingAddress))
                    order.ShippingAddress = request.ShippingAddress;

                if (request.ShippingFee.HasValue)
                {
                    order.ShippingFee = request.ShippingFee.Value;
                    // Recalculate total
                    order.TotalAmount = order.Subtotal + order.ShippingFee - order.DiscountAmount;
                    if (order.TotalAmount < 0) order.TotalAmount = 0;
                }

                if (request.DiscountAmount.HasValue)
                {
                    order.DiscountAmount = request.DiscountAmount.Value;
                    // Recalculate total
                    order.TotalAmount = order.Subtotal + order.ShippingFee - order.DiscountAmount;
                    if (order.TotalAmount < 0) order.TotalAmount = 0;
                }

                if (!string.IsNullOrWhiteSpace(request.Notes))
                    order.Notes = request.Notes;

                order.UpdatedAt = DateTime.UtcNow;

                _orderRepository.Update(order);
                await _orderRepository.SaveChangesAsync();

                // Update payment amount if total changed
                var payment = await _paymentRepository.GetByOrderIdAsync(order.Id);
                if (payment != null && payment.Amount != order.TotalAmount)
                {
                    payment.Amount = order.TotalAmount;
                    payment.UpdatedAt = DateTime.UtcNow;
                    _paymentRepository.Update(payment);
                    await _paymentRepository.SaveChangesAsync();
                }

                var orderResp = await MapOrderToResponse(order);
                return ApiResponse<OrderResp>.SuccessResponse(orderResp, "Cập nhật đơn hàng thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<OrderResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        // Admin hủy đơn hàng (không kiểm tra quyền sở hữu)
        public async Task<ApiResponse<bool>> AdminCancelOrderAsync(AdminCancelOrderReq request)
        {
            try
            {
                var order = await _orderRepository.GetByIdWithDetailsAsync(request.OrderId);
                if (order == null)
                {
                    return ApiResponse<bool>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy đơn hàng");
                }

                if (order.Status == OrderStatus.Completed)
                {
                    return ApiResponse<bool>.ErrorResponse(ResponseCode.BadRequest, "Không thể hủy đơn hàng đã hoàn thành");
                }

                if (order.Status == OrderStatus.Cancelled)
                {
                    return ApiResponse<bool>.ErrorResponse(ResponseCode.BadRequest, "Đơn hàng này đã được hủy trước đó");
                }

                // Restore stock and voucher
                await RestoreStockAndVoucher(order);

                order.Status = OrderStatus.Cancelled;
                order.CancelledReason = $"[Admin hủy] {request.Reason}";
                order.CancelledAt = DateTime.UtcNow;

                _orderRepository.Update(order);
                await _orderRepository.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Admin hủy đơn hàng thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        // Admin xóa đơn hàng (soft delete)
        public async Task<ApiResponse<bool>> AdminDeleteOrderAsync(Guid orderId)
        {
            try
            {
                var order = await _orderRepository.GetByIdWithDetailsAsync(orderId);
                if (order == null)
                {
                    return ApiResponse<bool>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy đơn hàng");
                }

                // Nếu đơn chưa hủy, phải restore stock trước
                if (order.Status != OrderStatus.Cancelled)
                {
                    await RestoreStockAndVoucher(order);
                }

                // Soft delete - chỉ đánh dấu IsDeleted = true (nếu có field này)
                // Hoặc hard delete nếu không có soft delete
                _orderRepository.Delete(order);
                await _orderRepository.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Xóa đơn hàng thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        private async Task RestoreStockAndVoucher(Order order)
        {
            // Restore stock
            foreach (var detail in order.OrderDetails)
            {
                var variant = await _variantRepository.GetByIdAsync(detail.ProductVariantId);
                if (variant != null)
                {
                    variant.StockQuantity += detail.Quantity;
                    _variantRepository.Update(variant);
                }
            }
            await _variantRepository.SaveChangesAsync();

            // Restore voucher usage
            if (order.VoucherId.HasValue)
            {
                var voucher = await _voucherRepository.GetByIdAsync(order.VoucherId.Value);
                if (voucher != null && voucher.UsedCount > 0)
                {
                    voucher.UsedCount--;
                    _voucherRepository.Update(voucher);
                    await _voucherRepository.SaveChangesAsync();
                }
            }
        }

        private (bool isValid, string message) ValidateStatusTransition(OrderStatus currentStatus, OrderStatus newStatus)
        {
            // Cancelled order cannot be changed
            if (currentStatus == OrderStatus.Cancelled)
                return (false, "Đơn hàng đã hủy không thể thay đổi trạng thái");

            // Completed order can only be cancelled (for refund cases)
            if (currentStatus == OrderStatus.Completed && newStatus != OrderStatus.Cancelled)
                return (false, "Đơn hàng đã hoàn thành chỉ có thể chuyển sang trạng thái Hủy");

            // Valid transitions
            var validTransitions = new Dictionary<OrderStatus, OrderStatus[]>
            {
                { OrderStatus.Pending, new[] { OrderStatus.Confirmed, OrderStatus.Cancelled } },
                { OrderStatus.Confirmed, new[] { OrderStatus.Shipping, OrderStatus.Cancelled } },
                { OrderStatus.Shipping, new[] { OrderStatus.Completed, OrderStatus.Cancelled } },
                { OrderStatus.Completed, new[] { OrderStatus.Cancelled } }
            };

            if (validTransitions.TryGetValue(currentStatus, out var allowedStatuses))
            {
                if (!allowedStatuses.Contains(newStatus))
                {
                    return (false, $"Không thể chuyển từ {currentStatus} sang {newStatus}");
                }
            }

            return (true, string.Empty);
        }

        private async Task<OrderResp> MapOrderToResponse(Order order)
        {
            var orderDetails = await _orderDetailRepository.GetByOrderIdAsync(order.Id);
            
            return new OrderResp
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                Status = order.Status,
                StatusDisplay = GetStatusDisplayVietnamese(order.Status),
                RecipientName = order.RecipientName,
                RecipientPhone = order.RecipientPhone,
                ShippingAddress = order.ShippingAddress,
                Subtotal = order.Subtotal,
                ShippingFee = order.ShippingFee,
                DiscountAmount = order.DiscountAmount,
                TotalAmount = order.TotalAmount,
                PaymentMethod = order.PaymentMethod,
                PaymentMethodDisplay = GetPaymentMethodDisplayVietnamese(order.PaymentMethod),
                PaymentStatus = order.PaymentStatus,
                PaymentStatusDisplay = GetPaymentStatusDisplayVietnamese(order.PaymentStatus),
                Notes = order.Notes,
                CreatedAt = order.CreatedAt,
                OrderDetails = orderDetails.Select(od => new OrderDetailResp
                {
                    Id = od.Id,
                    ProductVariantId = od.ProductVariantId,
                    ProductName = od.ProductName,
                    VariantInfo = od.VariantInfo,
                    UnitPrice = od.UnitPrice,
                    Quantity = od.Quantity,
                    Subtotal = od.Subtotal
                }).ToList()
            };
        }

        private async Task<OrderDetailFullResp> MapOrderToDetailFullResponse(Order order)
        {
            var basicResp = await MapOrderToResponse(order);
            var payment = await _paymentRepository.GetByOrderIdAsync(order.Id);

            return new OrderDetailFullResp
            {
                Id = basicResp.Id,
                OrderNumber = basicResp.OrderNumber,
                Status = basicResp.Status,
                StatusDisplay = basicResp.StatusDisplay,
                RecipientName = basicResp.RecipientName,
                RecipientPhone = basicResp.RecipientPhone,
                ShippingAddress = basicResp.ShippingAddress,
                Subtotal = basicResp.Subtotal,
                ShippingFee = basicResp.ShippingFee,
                DiscountAmount = basicResp.DiscountAmount,
                TotalAmount = basicResp.TotalAmount,
                PaymentMethod = basicResp.PaymentMethod,
                PaymentMethodDisplay = basicResp.PaymentMethodDisplay,
                PaymentStatus = basicResp.PaymentStatus,
                PaymentStatusDisplay = basicResp.PaymentStatusDisplay,
                Notes = basicResp.Notes,
                CreatedAt = basicResp.CreatedAt,
                OrderDetails = basicResp.OrderDetails,
                VoucherCode = order.Voucher?.Code,
                CancelledReason = order.CancelledReason,
                CancelledAt = order.CancelledAt,
                Payment = payment != null ? new PaymentResp
                {
                    Id = payment.Id,
                    TransactionId = payment.TransactionId,
                    PaymentMethod = payment.PaymentMethod,
                    Status = payment.Status,
                    Amount = payment.Amount,
                    PaidAt = payment.PaidAt
                } : null
            };
        }

        private string GetStatusDisplayVietnamese(OrderStatus status)
        {
            return status switch
            {
                OrderStatus.Pending => "Chờ xử lý",
                OrderStatus.Confirmed => "Đã xác nhận",
                OrderStatus.Shipping => "Đang giao hàng",
                OrderStatus.Completed => "Hoàn thành",
                OrderStatus.Cancelled => "Đã hủy",
                _ => status.ToString()
            };
        }

        private string GetPaymentMethodDisplayVietnamese(PaymentMethod method)
        {
            return method switch
            {
                PaymentMethod.COD => "Thanh toán khi nhận hàng",
                PaymentMethod.Momo => "Ví MoMo",
                PaymentMethod.VNPay => "VNPay",
                _ => method.ToString()
            };
        }

        private string GetPaymentStatusDisplayVietnamese(PaymentStatus status)
        {
            return status switch
            {
                PaymentStatus.Pending => "Chờ thanh toán",
                PaymentStatus.Paid => "Đã thanh toán",
                PaymentStatus.Failed => "Thanh toán thất bại",
                PaymentStatus.Refunded => "Đã hoàn tiền",
                _ => status.ToString()
            };
        }
    }
}
