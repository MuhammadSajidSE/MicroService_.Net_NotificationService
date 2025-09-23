using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NotificationService.DTO;
using NotificationService.Service;

namespace NotificationService.Controllers
{
    [Route("api/Notification")]
    [ApiController]
    public class PaymentNotificationController : ControllerBase
    {
        private readonly PaymentService _paymentservice;
        public PaymentNotificationController(PaymentService paymentservice)
        {
            _paymentservice = paymentservice;
        }
        [HttpPost("AddPayment")]
        public async Task<IActionResult> GenerateNotification(PaymentDTO paymentdto)
        {
            try
            {
                var result = await _paymentservice.AddPayment(paymentdto);
                return Ok(new
                {
                    Message = "Notification sent successfully",
                    Notification = paymentdto,
                    ServiceResponse = result
                });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(500, new { Message = "Failed to send notification", Error = ex.Message });
            }
        }
    }
}
