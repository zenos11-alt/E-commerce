using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyStore.Services;
using System.Security.Claims;

namespace MyStore.Controllers
{
    [Authorize]
    public class UserController(OrderService _orderService) : Controller
    {
        public async Task<IActionResult> MyOrders()
        {
            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var ordersVM = await _orderService.GetAllByUserAsync(int.Parse(userId));
            return View(ordersVM);
        }
    }
}
