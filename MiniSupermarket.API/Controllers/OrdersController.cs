using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến: /api/orders
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. Thanh toán giỏ hàng tại Quầy POS (POST /api/orders/checkout - Dành cho Cashier & Admin)
        [HttpPost("checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            }

            Customer? customer = null;
            if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
            {
                string phone = request.CustomerPhone.Trim();
                customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
            }

            decimal totalAmount = 0m;
            var details = new List<OrderDetail>();

            foreach (var item in request.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null)
                {
                    return BadRequest(new { message = $"Sản phẩm mã {item.ProductId} không tồn tại!" });
                }
                if (product.StockQuantity < item.Quantity)
                {
                    return BadRequest(new { message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!" });
                }

                // Trừ tồn kho sản phẩm
                product.StockQuantity -= item.Quantity;

                decimal unitPrice = item.UnitPrice > 0 ? item.UnitPrice : product.Price;
                totalAmount += unitPrice * item.Quantity;

                details.Add(new OrderDetail
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice
                });
            }

            // Cộng điểm tích lũy cho khách hàng thân thiết (1 điểm / 10.000đ)
            if (customer != null)
            {
                int bonusPoints = (int)(totalAmount / 10000m);
                customer.RewardPoints += bonusPoints;
                if (customer.RewardPoints >= 500) customer.MembershipRank = "Bạch Kim";
                else if (customer.RewardPoints >= 150) customer.MembershipRank = "Vàng";
                else if (customer.RewardPoints >= 50) customer.MembershipRank = "Bạc";
            }

            var order = new Order
            {
                OrderDate = DateTime.Now,
                CashierUsername = string.IsNullOrWhiteSpace(request.CashierUsername)
                    ? (User.Identity?.Name ?? "cashier01")
                    : request.CashierUsername,
                CustomerId = customer?.CustomerId,
                TotalAmount = totalAmount,
                OrderDetails = details
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Thanh toán thành công và đã lưu hóa đơn!",
                orderId = order.OrderId,
                totalAmount = order.TotalAmount,
                customerName = customer?.CustomerName ?? "Khách vãng lai"
            });
        }

        // 2. Báo cáo doanh thu nhanh theo ngày (GET /api/orders/quick-report?date=yyyy-MM-dd - Chỉ Admin)
        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date)
        {
            DateTime targetDate = (date ?? DateTime.Today).Date;
            DateTime nextDate = targetDate.AddDays(1);

            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails!)
                    .ThenInclude(od => od.Product)
                .AsNoTracking()
                .Where(o => o.OrderDate >= targetDate && o.OrderDate < nextDate)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            int totalOrders = orders.Count;
            decimal totalRevenue = orders.Sum(o => o.TotalAmount);

            var bestSellerGroup = orders
                .SelectMany(o => o.OrderDetails ?? Enumerable.Empty<OrderDetail>())
                .GroupBy(od => od.Product?.ProductName ?? $"SP #{od.ProductId}")
                .Select(g => new { ProductName = g.Key, TotalQty = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.TotalQty)
                .FirstOrDefault();

            string bestSeller = bestSellerGroup != null
                ? $"{bestSellerGroup.ProductName} ({bestSellerGroup.TotalQty} SP)"
                : "Chưa có giao dịch";

            var orderSummaries = orders.Select(o => new
            {
                o.OrderId,
                OrderTime = o.OrderDate.ToString("HH:mm:ss dd/MM/yyyy"),
                o.CashierUsername,
                CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                ItemCount = o.OrderDetails?.Sum(d => d.Quantity) ?? 0,
                o.TotalAmount
            }).ToList();

            return Ok(new
            {
                ReportDate = targetDate.ToString("dd/MM/yyyy"),
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                BestSeller = bestSeller,
                Orders = orderSummaries
            });
        }
    }

    public class CheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public List<CheckoutItemDto> Items { get; set; } = new();
    }

    public class CheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
