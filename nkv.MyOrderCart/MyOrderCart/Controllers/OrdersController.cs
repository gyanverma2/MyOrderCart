using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyOrderCart.Data;
using MyOrderCart.Services;
using System.Threading.Tasks;

namespace MyOrderCart.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IFakeApiService _products;
        private readonly IDummyRequestAPI _confirmations;

        public OrdersController(IFakeApiService products, IDummyRequestAPI confirmations)
        {
            _products = products;
            _confirmations = confirmations;
        }

        [HttpGet("products")]
        public async Task<IActionResult> Products()
        {
            return Ok(await _products.GetProductsAsync());
        }

        [Authorize]
        [HttpPost("{orderId}/confirm")]
        public async Task<IActionResult> Confirm(int orderId, ExternalConfirmationData request)
        {
            var confirmed = await _confirmations.ConfirmOrderInExternalSystemAsync(request);
            return confirmed ? Ok(new { orderId }) : StatusCode(502);
        }
    }
}
