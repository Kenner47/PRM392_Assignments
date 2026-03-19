using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.StockImports;
using ApplicationLayer.DTOs.Response.StockImports;
using AutoMapper;
using DomainLayer.Entities;
using DomainLayer.InterfaceJWT;
using DomainLayer.InterfaceRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.Services.StockImports
{
    public class StockImportService : IStockImportService
    {
        private readonly IStockImportRepository _stockImportRepository;
        private readonly IStockImportDetailRepository _stockImportDetailRepository;
        private readonly IStockHistoryRepository _stockHistoryRepository;
        private readonly IProductVariantRepository _productVariantRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        public StockImportService(
            IStockImportRepository stockImportRepository,
            IStockImportDetailRepository stockImportDetailRepository,
            IStockHistoryRepository stockHistoryRepository,
            IProductVariantRepository productVariantRepository,
            IUserRepository userRepository,
            ICurrentUserService currentUserService,
            IMapper mapper)
        {
            _stockImportRepository = stockImportRepository;
            _stockImportDetailRepository = stockImportDetailRepository;
            _stockHistoryRepository = stockHistoryRepository;
            _productVariantRepository = productVariantRepository;
            _userRepository = userRepository;
            _currentUserService = currentUserService;
            _mapper = mapper;
        }

        public async Task<ApiResponse<StockImportFullResp>> CreateStockImportAsync(CreateStockImportReq request)
        {
            try
            {
                var currentUserId = _currentUserService.GetUserId();

                // Validate supplier
                var supplier = await _userRepository.GetByIdAsync(request.SupplierId);
                if (supplier == null || supplier.Role != UserRoleEnum.Supplier)
                {
                    return ApiResponse<StockImportFullResp>.ErrorResponse(ResponseCode.BadRequest, "Nhà cung cấp không hợp lệ");
                }

                // Validate product variants
                decimal totalAmount = 0;
                var validatedDetails = new List<(CreateStockImportDetailReq Detail, ProductVariant Variant)>();

                foreach (var detail in request.Details)
                {
                    var variant = await _productVariantRepository.GetByIdWithProductAsync(detail.ProductVariantId);
                    if (variant == null || !variant.IsActive)
                    {
                        return ApiResponse<StockImportFullResp>.ErrorResponse(ResponseCode.BadRequest, 
                            $"Sản phẩm với ID {detail.ProductVariantId} không tồn tại hoặc đã ngừng kinh doanh");
                    }

                    totalAmount += detail.Quantity * detail.UnitPrice;
                    validatedDetails.Add((detail, variant));
                }

                // Generate import code
                var importCode = await _stockImportRepository.GenerateImportCodeAsync();

                // Create stock import
                var stockImport = new StockImport
                {
                    ImportCode = importCode,
                    SupplierId = request.SupplierId,
                    CreatedByUserId = currentUserId,
                    ImportDate = DateTime.UtcNow,
                    TotalAmount = totalAmount,
                    Status = StockImportStatus.Pending,
                    Note = request.Note
                };

                await _stockImportRepository.AddAsync(stockImport);
                await _stockImportRepository.SaveChangesAsync();

                // Create stock import details
                var stockImportDetails = new List<StockImportDetail>();
                foreach (var (detail, variant) in validatedDetails)
                {
                    var importDetail = new StockImportDetail
                    {
                        StockImportId = stockImport.Id,
                        ProductVariantId = detail.ProductVariantId,
                        Quantity = detail.Quantity,
                        UnitPrice = detail.UnitPrice,
                        TotalPrice = detail.Quantity * detail.UnitPrice,
                        Note = detail.Note
                    };
                    stockImportDetails.Add(importDetail);
                }

                await _stockImportDetailRepository.AddRangeAsync(stockImportDetails);
                await _stockImportDetailRepository.SaveChangesAsync();

                // Get full response
                var createdImport = await _stockImportRepository.GetByIdWithDetailsAsync(stockImport.Id);
                var response = await MapToStockImportFullResp(createdImport!);

                return ApiResponse<StockImportFullResp>.SuccessResponse(response, "Tạo phiếu nhập kho thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<StockImportFullResp>.ErrorResponse(ResponseCode.Unauthorized, "Vui lòng đăng nhập");
            }
            catch (Exception ex)
            {
                return ApiResponse<StockImportFullResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StockImportFullResp>> GetStockImportByIdAsync(Guid id)
        {
            try
            {
                var stockImport = await _stockImportRepository.GetByIdWithDetailsAsync(id);
                if (stockImport == null)
                {
                    return ApiResponse<StockImportFullResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy phiếu nhập kho");
                }

                var response = await MapToStockImportFullResp(stockImport);
                return ApiResponse<StockImportFullResp>.SuccessResponse(response, "Lấy thông tin phiếu nhập kho thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<StockImportFullResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StockImportFullResp>> GetStockImportByCodeAsync(string importCode)
        {
            try
            {
                var stockImport = await _stockImportRepository.GetByImportCodeAsync(importCode);
                if (stockImport == null)
                {
                    return ApiResponse<StockImportFullResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy phiếu nhập kho");
                }

                var response = await MapToStockImportFullResp(stockImport);
                return ApiResponse<StockImportFullResp>.SuccessResponse(response, "Lấy thông tin phiếu nhập kho thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<StockImportFullResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StockImportListResp>> SearchStockImportsAsync(SearchStockImportReq request)
        {
            try
            {
                var (items, totalCount) = await _stockImportRepository.SearchStockImportsAsync(
                    request.ImportCode,
                    request.SupplierId,
                    request.Status,
                    request.FromDate,
                    request.ToDate,
                    request.Page,
                    request.PageSize);

                var stockImportResps = new List<StockImportResp>();
                foreach (var item in items)
                {
                    stockImportResps.Add(MapToStockImportResp(item));
                }

                var response = new StockImportListResp
                {
                    StockImports = stockImportResps,
                    Pagination = new PaginationResp
                    {
                        Page = request.Page,
                        PageSize = request.PageSize,
                        Total = totalCount
                    }
                };

                return ApiResponse<StockImportListResp>.SuccessResponse(response, "Tìm kiếm phiếu nhập kho thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<StockImportListResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StockImportResp>> UpdateStockImportStatusAsync(UpdateStockImportStatusReq request)
        {
            try
            {
                var stockImport = await _stockImportRepository.GetByIdAsync(request.StockImportId);
                if (stockImport == null)
                {
                    return ApiResponse<StockImportResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy phiếu nhập kho");
                }

                // Validate status transition
                if (!IsValidStatusTransition(stockImport.Status, request.Status))
                {
                    return ApiResponse<StockImportResp>.ErrorResponse(ResponseCode.BadRequest, 
                        $"Không thể chuyển trạng thái từ {GetStatusDisplay(stockImport.Status)} sang {GetStatusDisplay(request.Status)}");
                }

                stockImport.Status = request.Status;
                if (!string.IsNullOrWhiteSpace(request.Note))
                {
                    stockImport.Note = request.Note;
                }

                _stockImportRepository.Update(stockImport);
                await _stockImportRepository.SaveChangesAsync();

                var response = MapToStockImportResp(stockImport);
                return ApiResponse<StockImportResp>.SuccessResponse(response, "Cập nhật trạng thái phiếu nhập kho thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<StockImportResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StockImportResp>> ApproveStockImportAsync(Guid stockImportId)
        {
            try
            {
                var stockImport = await _stockImportRepository.GetByIdAsync(stockImportId);
                if (stockImport == null)
                {
                    return ApiResponse<StockImportResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy phiếu nhập kho");
                }

                if (stockImport.Status != StockImportStatus.Pending)
                {
                    return ApiResponse<StockImportResp>.ErrorResponse(ResponseCode.BadRequest, "Chỉ có thể duyệt phiếu nhập ở trạng thái Chờ duyệt");
                }

                stockImport.Status = StockImportStatus.Approved;
                _stockImportRepository.Update(stockImport);
                await _stockImportRepository.SaveChangesAsync();

                var response = MapToStockImportResp(stockImport);
                return ApiResponse<StockImportResp>.SuccessResponse(response, "Duyệt phiếu nhập kho thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<StockImportResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StockImportResp>> CompleteStockImportAsync(Guid stockImportId)
        {
            try
            {
                var currentUserId = _currentUserService.GetUserId();

                var stockImport = await _stockImportRepository.GetByIdWithDetailsAsync(stockImportId);
                if (stockImport == null)
                {
                    return ApiResponse<StockImportResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy phiếu nhập kho");
                }

                if (stockImport.Status != StockImportStatus.Approved)
                {
                    return ApiResponse<StockImportResp>.ErrorResponse(ResponseCode.BadRequest, "Chỉ có thể hoàn thành phiếu nhập đã được duyệt");
                }

                // Update stock for each variant and create stock history
                foreach (var detail in stockImport.StockImportDetails)
                {
                    var variant = await _productVariantRepository.GetByIdAsync(detail.ProductVariantId);
                    if (variant != null)
                    {
                        var stockBefore = variant.StockQuantity;
                        variant.StockQuantity += detail.Quantity;
                        _productVariantRepository.Update(variant);

                        // Create stock history record
                        var stockHistory = new StockHistory
                        {
                            ProductVariantId = detail.ProductVariantId,
                            TransactionType = StockTransactionType.Import,
                            QuantityChange = detail.Quantity,
                            StockBefore = stockBefore,
                            StockAfter = variant.StockQuantity,
                            ReferenceCode = stockImport.ImportCode,
                            ReferenceId = stockImport.Id,
                            CreatedByUserId = currentUserId,
                            Note = $"Nhập kho từ phiếu {stockImport.ImportCode}"
                        };

                        await _stockHistoryRepository.AddAsync(stockHistory);
                    }
                }

                await _productVariantRepository.SaveChangesAsync();
                await _stockHistoryRepository.SaveChangesAsync();

                // Update stock import status
                stockImport.Status = StockImportStatus.Completed;
                _stockImportRepository.Update(stockImport);
                await _stockImportRepository.SaveChangesAsync();

                var response = MapToStockImportResp(stockImport);
                return ApiResponse<StockImportResp>.SuccessResponse(response, "Hoàn thành phiếu nhập kho và cập nhật tồn kho thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<StockImportResp>.ErrorResponse(ResponseCode.Unauthorized, "Vui lòng đăng nhập");
            }
            catch (Exception ex)
            {
                return ApiResponse<StockImportResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StockImportResp>> CancelStockImportAsync(Guid stockImportId, string? reason)
        {
            try
            {
                var stockImport = await _stockImportRepository.GetByIdAsync(stockImportId);
                if (stockImport == null)
                {
                    return ApiResponse<StockImportResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy phiếu nhập kho");
                }

                if (stockImport.Status == StockImportStatus.Completed)
                {
                    return ApiResponse<StockImportResp>.ErrorResponse(ResponseCode.BadRequest, "Không thể hủy phiếu nhập đã hoàn thành");
                }

                if (stockImport.Status == StockImportStatus.Cancelled)
                {
                    return ApiResponse<StockImportResp>.ErrorResponse(ResponseCode.BadRequest, "Phiếu nhập đã bị hủy");
                }

                stockImport.Status = StockImportStatus.Cancelled;
                if (!string.IsNullOrWhiteSpace(reason))
                {
                    stockImport.Note = $"{stockImport.Note}\nLý do hủy: {reason}".Trim();
                }

                _stockImportRepository.Update(stockImport);
                await _stockImportRepository.SaveChangesAsync();

                var response = MapToStockImportResp(stockImport);
                return ApiResponse<StockImportResp>.SuccessResponse(response, "Hủy phiếu nhập kho thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<StockImportResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StockHistoryListResp>> GetStockHistoryByVariantAsync(Guid productVariantId, PaginationReq pagination)
        {
            try
            {
                var request = new SearchStockHistoryReq
                {
                    ProductVariantId = productVariantId,
                    Page = pagination.Page,
                    PageSize = pagination.PageSize
                };

                return await SearchStockHistoriesAsync(request);
            }
            catch (Exception ex)
            {
                return ApiResponse<StockHistoryListResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StockHistoryListResp>> SearchStockHistoriesAsync(SearchStockHistoryReq request)
        {
            try
            {
                var (items, totalCount) = await _stockHistoryRepository.SearchStockHistoriesAsync(
                    request.ProductVariantId,
                    request.TransactionType,
                    request.ReferenceCode,
                    request.FromDate,
                    request.ToDate,
                    request.Page,
                    request.PageSize);

                var stockHistoryResps = new List<StockHistoryResp>();
                foreach (var item in items)
                {
                    stockHistoryResps.Add(MapToStockHistoryResp(item));
                }

                var response = new StockHistoryListResp
                {
                    StockHistories = stockHistoryResps,
                    Pagination = new PaginationResp
                    {
                        Page = request.Page,
                        PageSize = request.PageSize,
                        Total = totalCount
                    }
                };

                return ApiResponse<StockHistoryListResp>.SuccessResponse(response, "Lấy lịch sử biến động kho thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<StockHistoryListResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ProductVariantStockResp>> GetProductVariantStockInfoAsync(Guid productVariantId)
        {
            try
            {
                var variant = await _productVariantRepository.GetByIdWithProductAsync(productVariantId);
                if (variant == null)
                {
                    return ApiResponse<ProductVariantStockResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy sản phẩm");
                }

                var histories = await _stockHistoryRepository.GetByProductVariantIdAsync(productVariantId);

                var totalImported = histories
                    .Where(h => h.TransactionType == StockTransactionType.Import || h.TransactionType == StockTransactionType.Return)
                    .Sum(h => h.QuantityChange);

                var totalExported = histories
                    .Where(h => h.TransactionType == StockTransactionType.Export || h.TransactionType == StockTransactionType.Damage)
                    .Sum(h => Math.Abs(h.QuantityChange));

                var lastImport = histories
                    .Where(h => h.TransactionType == StockTransactionType.Import)
                    .OrderByDescending(h => h.CreatedAt)
                    .FirstOrDefault();

                var response = new ProductVariantStockResp
                {
                    ProductVariantId = variant.Id,
                    ProductName = variant.Product?.ProductName ?? string.Empty,
                    VariantInfo = BuildVariantInfo(variant),
                    Sku = variant.Sku ?? string.Empty,
                    CurrentStock = variant.StockQuantity,
                    TotalImported = totalImported,
                    TotalExported = totalExported,
                    LastImportDate = lastImport?.CreatedAt
                };

                return ApiResponse<ProductVariantStockResp>.SuccessResponse(response, "Lấy thông tin tồn kho thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductVariantStockResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        private StockImportResp MapToStockImportResp(StockImport stockImport)
        {
            return new StockImportResp
            {
                Id = stockImport.Id,
                ImportCode = stockImport.ImportCode,
                SupplierId = stockImport.SupplierId,
                SupplierName = stockImport.Supplier?.FullName ?? string.Empty,
                CreatedByUserId = stockImport.CreatedByUserId,
                CreatedByUserName = stockImport.CreatedByUser?.FullName ?? string.Empty,
                ImportDate = stockImport.ImportDate,
                TotalAmount = stockImport.TotalAmount,
                Status = stockImport.Status,
                StatusDisplay = GetStatusDisplay(stockImport.Status),
                Note = stockImport.Note,
                CreatedAt = stockImport.CreatedAt,
                UpdatedAt = stockImport.UpdatedAt
            };
        }

        private async Task<StockImportFullResp> MapToStockImportFullResp(StockImport stockImport)
        {
            var details = await _stockImportDetailRepository.GetByStockImportIdWithProductAsync(stockImport.Id);

            return new StockImportFullResp
            {
                Id = stockImport.Id,
                ImportCode = stockImport.ImportCode,
                SupplierId = stockImport.SupplierId,
                SupplierName = stockImport.Supplier?.FullName ?? string.Empty,
                CreatedByUserId = stockImport.CreatedByUserId,
                CreatedByUserName = stockImport.CreatedByUser?.FullName ?? string.Empty,
                ImportDate = stockImport.ImportDate,
                TotalAmount = stockImport.TotalAmount,
                Status = stockImport.Status,
                StatusDisplay = GetStatusDisplay(stockImport.Status),
                Note = stockImport.Note,
                CreatedAt = stockImport.CreatedAt,
                UpdatedAt = stockImport.UpdatedAt,
                Details = details.Select(d => new StockImportDetailResp
                {
                    Id = d.Id,
                    StockImportId = d.StockImportId,
                    ProductVariantId = d.ProductVariantId,
                    ProductName = d.ProductVariant?.Product?.ProductName ?? string.Empty,
                    VariantInfo = BuildVariantInfo(d.ProductVariant),
                    Sku = d.ProductVariant?.Sku ?? string.Empty,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    TotalPrice = d.TotalPrice,
                    Note = d.Note
                }).ToList()
            };
        }

        private StockHistoryResp MapToStockHistoryResp(StockHistory stockHistory)
        {
            return new StockHistoryResp
            {
                Id = stockHistory.Id,
                ProductVariantId = stockHistory.ProductVariantId,
                ProductName = stockHistory.ProductVariant?.Product?.ProductName ?? string.Empty,
                VariantInfo = BuildVariantInfo(stockHistory.ProductVariant),
                Sku = stockHistory.ProductVariant?.Sku ?? string.Empty,
                TransactionType = stockHistory.TransactionType,
                TransactionTypeDisplay = GetTransactionTypeDisplay(stockHistory.TransactionType),
                QuantityChange = stockHistory.QuantityChange,
                StockBefore = stockHistory.StockBefore,
                StockAfter = stockHistory.StockAfter,
                ReferenceCode = stockHistory.ReferenceCode,
                ReferenceId = stockHistory.ReferenceId,
                CreatedByUserId = stockHistory.CreatedByUserId,
                CreatedByUserName = stockHistory.CreatedByUser?.FullName,
                Note = stockHistory.Note,
                CreatedAt = stockHistory.CreatedAt
            };
        }

        private string BuildVariantInfo(ProductVariant? variant)
        {
            if (variant == null) return string.Empty;

            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(variant.Size)) parts.Add(variant.Size);
            if (!string.IsNullOrWhiteSpace(variant.Color)) parts.Add(variant.Color);
            if (!string.IsNullOrWhiteSpace(variant.Weight)) parts.Add(variant.Weight);

            return string.Join(" - ", parts);
        }

        private string GetStatusDisplay(StockImportStatus status)
        {
            return status switch
            {
                StockImportStatus.Pending => "Chờ duyệt",
                StockImportStatus.Approved => "Đã duyệt",
                StockImportStatus.Completed => "Hoàn thành",
                StockImportStatus.Cancelled => "Đã hủy",
                _ => status.ToString()
            };
        }

        private string GetTransactionTypeDisplay(StockTransactionType type)
        {
            return type switch
            {
                StockTransactionType.Import => "Nhập kho",
                StockTransactionType.Export => "Xuất kho",
                StockTransactionType.Adjustment => "Điều chỉnh",
                StockTransactionType.Return => "Trả hàng",
                StockTransactionType.Damage => "Hàng hỏng/mất",
                StockTransactionType.Transfer => "Chuyển kho",
                _ => type.ToString()
            };
        }

        private bool IsValidStatusTransition(StockImportStatus currentStatus, StockImportStatus newStatus)
        {
            return (currentStatus, newStatus) switch
            {
                (StockImportStatus.Pending, StockImportStatus.Approved) => true,
                (StockImportStatus.Pending, StockImportStatus.Cancelled) => true,
                (StockImportStatus.Approved, StockImportStatus.Completed) => true,
                (StockImportStatus.Approved, StockImportStatus.Cancelled) => true,
                _ => false
            };
        }
    }
}
