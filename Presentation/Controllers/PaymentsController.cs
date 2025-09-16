using Application.Features.Payments.Command.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize] // لو عندك نظام Auth
    public class PaymentsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _config;

        public PaymentsController(IMediator mediator, IConfiguration config)
        {
            _mediator = mediator;
            _config = config;
        }
        /// <summary>
        /// إنشاء طلب دفع جديد لكورس
        /// </summary>
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateOrderCommand command)
        {
            // لو عندك Auth → اربط اليوزر بالطلب
            command.UserId = User.Identity?.Name ?? "anonymous";

            var result = await _mediator.Send(command);
            return StatusCode((int)result.StatusCode, result);
        }

        /// <summary>
        /// تنفيذ الدفع بعد موافقة PayPal
        /// </summary>
        [HttpPost("capture/{paypalOrderId}")]
        public async Task<IActionResult> Capture(string paypalOrderId)
        {
            var command = new CaptureOrderCommand { PayPalOrderId = paypalOrderId };
            var result = await _mediator.Send(command);
            return StatusCode((int)result.StatusCode, result);
        }


        /// <summary>
        /// PayPal يرجع هنا بعد الدفع الناجح
        /// </summary>
        [AllowAnonymous]
        [HttpGet("return")]
        public IActionResult Return([FromQuery] string token, [FromQuery] string PayerID)
        {
            // ممكن هنا تعمل Redirect للـ Frontend مع بيانات الطلب
            var frontendUrl = _config["Frontend:SuccessUrl"] ?? "https://localhost:3000/payment-success";
            return Redirect($"{frontendUrl}?token={token}&payerId={PayerID}");
        }

        /// <summary>
        /// PayPal يرجع هنا لو المستخدم لغى الدفع
        /// </summary>
        [AllowAnonymous]
        [HttpGet("cancel")]
        public IActionResult Cancel()
        {
            var frontendUrl = _config["Frontend:CancelUrl"] ?? "https://localhost:3000/payment-cancel";
            return Redirect(frontendUrl);
        }



    }
}
