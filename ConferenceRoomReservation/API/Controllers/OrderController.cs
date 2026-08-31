using ConferenceRoomReservation.Domain.DTO.Order;
using ConferenceRoomReservation.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceRoomReservation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<ActionResult<OrderResponse>> CreateOrder(
            CreateOrderRequest request)
        {
            var response =
                await _orderService.CreateOrder(request);

            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderResponse>>> GetAllOrders()
        {
            var response =
                await _orderService.GetAllOrders();

            return Ok(response);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<OrderResponse>> GetOrderById(long id)
        {
            var response =
                await _orderService.GetOrderById(id);

            if (response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> CancelOrder(long id)
        {
            var order = await _orderService.GetOrderById(id);

            if (order == null)
            {
                return NotFound();
            }

            await _orderService.CancelOrder(id);

            return NoContent();
        }
    }
}