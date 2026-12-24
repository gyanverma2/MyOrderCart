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
        public async Task<IActionResult> Products(string category)
        {
            return Ok(await _products.GetProductsAsync(category));
        }

        [HttpGet("products/first")]
        public async Task<IActionResult> FirstProducts()
        {
            return Ok(await _products.GetFirstProductsAsync());
        }

        [HttpGet("products/{id}")]
        public async Task<IActionResult> Product(int id)
        {
            var product = await _products.GetProductAsync(id);
            return product == null ? NotFound() : Ok(product);
        }

        [Authorize]
        [HttpPost("{orderId}/confirm")]
        public async Task<IActionResult> Confirm(int orderId, ExternalConfirmationData request)
        {
            var confirmed = await _confirmations.ConfirmOrderInExternalSystemAsync(request);
            return confirmed ? Ok(new { orderId }) : StatusCode(502);
        }

        [HttpPost("{orderId}/refund")]
        public async Task<IActionResult> Refund(int orderId, double amount)
        {
            var refunded = await _confirmations.RefundOrderAsync(orderId, amount);
            return refunded ? Ok(new { orderId, amount }) : StatusCode(502);
        }
    }
}
