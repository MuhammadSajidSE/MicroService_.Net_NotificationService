using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NotificationService.Common_Repository;
using NotificationService.DTO;
using NotificationService.Models;
using NotificationService.Return_Data;

namespace NotificationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly CommonRepoInterface<Notification, NotificationDTO> orderinterface;
        public NotificationController(CommonRepoInterface<Notification, NotificationDTO> _orderinterface)
        {
            orderinterface = _orderinterface;
        }
        [HttpPost("AddNotification")]
        public async Task<CommonReturn> InsertNotification(NotificationDTO userDTO)
        {
            var data = await orderinterface.AddNotification(userDTO);
            return data;
        }
        [HttpGet("AllNotification")]
        public async Task<CommonReturn> GetAllNotification ()
        {
            var data = await orderinterface.GetAllNotification();
            return data;
        }
    }
}
