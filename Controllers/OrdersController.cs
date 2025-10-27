using ECommerce_BLL;
using ECommerce_BLL.DTOS;
using ECommerce_BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrdersController(OrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>
    /// إنشاء طلب جديد.
    /// </summary>
    [HttpPost("create")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrder([FromBody] Order orderDto)
    {
        if (orderDto == null || orderDto.OrderItems.Count == 0)
            return BadRequest(new { status = 400, message = "الطلب لا يمكن أن يكون فارغ." });

        await _orderService.CreateOrderAsync(orderDto);

        return StatusCode(201, new { status = 201, message = "تم إنشاء الطلب بنجاح." });
    }

    /// <summary>
    /// عرض طلبات مستخدم.
    /// </summary>
    [HttpGet("user/{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUserOrders(string userId)
    {
        var orders = await _orderService.GetUserOrdersAsync(userId);

        if (orders == null || orders.Count == 0)
            return NotFound(new { status = 404, message = "لا توجد طلبات لهذا المستخدم." });

        return Ok(new { status = 200, data = orders });
    }

    /// <summary>
    /// تحديث حالة الطلب.
    /// </summary>
    [HttpPut("{orderId}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateOrderStatus(int orderId, [FromQuery] string status)
    {
        await _orderService.UpdateOrderStatusAsync(orderId, status);

        return Ok(new { status = 200, message = $"تم تحديث حالة الطلب {orderId} إلى {status}." });
    }
}