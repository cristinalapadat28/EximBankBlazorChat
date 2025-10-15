using Microsoft.AspNetCore.Mvc;

namespace EximBankBlazorChat.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post([FromBody] ChatMessage message)
        {
            if (message == null || string.IsNullOrWhiteSpace(message.Text))
                return BadRequest();

            var response = new
            {
                reply = $"Exi spune: Am primit mesajul tău – '{message.Text}'. În curând voi putea oferi răspunsuri din documentele EximBank. 😊"
            };

            return Ok(response);
        }
    }

    public class ChatMessage
    {
        public string Text { get; set; } = "";
    }
}
