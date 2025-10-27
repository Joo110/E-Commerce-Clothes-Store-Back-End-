using ECommerce_BLL;
using ECommerce_BLL.DTOS;
using ECommerce_BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly PaymentService _paymentService;

    public PaymentsController(PaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    /// <summary>
    /// حفظ تفاصيل دفع جديد.
    /// </summary>
    [HttpPost("create")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreatePayment([FromBody] Payment paymentDto)
    {
        if (paymentDto == null || paymentDto.Amount <= 0)
            return BadRequest(new { status = 400, message = "بيانات الدفع غير صحيحة." });

        await _paymentService.CreatePaymentAsync(paymentDto);

        return StatusCode(201, new { status = 201, message = "تم تسجيل الدفع بنجاح." });
    }

    /// <summary>
    /// الحصول على تفاصيل الدفع حسب الـ OrderId.
    /// </summary>
    [HttpGet("order/{orderId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPaymentByOrder(int orderId)
    {
        var payment = await _paymentService.GetPaymentByOrderIdAsync(orderId);

        if (payment == null)
            return NotFound(new { status = 404, message = $"لا يوجد دفع مرتبط بالطلب {orderId}." });

        return Ok(new { status = 200, data = payment });
    }

    [HttpGet("all")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllPayments()
    {
        var payments = await _paymentService.GetAllPaymentsAsync();
        return Ok(payments);
    }

}
