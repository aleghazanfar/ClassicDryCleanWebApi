using Infrastructure.Features.OrderManagement;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace ClassicDryCleanApiProject.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderService orderService, ILogger<OrderController> logger)
        {
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Create a new order.
        /// Returns 201 with created resource id on success.
        /// Translates validation and domain errors to appropriate HTTP responses.
        /// </summary>

        // GET: api/order/listOrders
        [HttpGet("listOrders")]
        public async Task<IActionResult> GetListOrders()
        {
            //check results
            var result = await _orderService.GetListOrder();
            if (result is null)
            {
                return NotFound(new { Message = $"Orders not exitst." });
            }
            return Ok(result);
        }
        //GET: api/Order/GetOrderById/5
        [HttpGet("GetOrderById/{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var result = await _orderService.GetOrderItemsByOrderId(id);
            if (result is null || result.Count == 0)
            {
                return NotFound(new { Message = $"Order with ID {id} not found." });
            }
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderDTO dto, int? OrderId)
        {
            if (dto == null)
                return BadRequest("Request body is required.");

            try
            {
                var orderId = await _orderService.CreateOrderAsync(dto,OrderId);

                // Return Created with location header pointing to a resource route.
                // There is no Get by id implemented in the service; return location URI using the controller route.
                var location = Url.Action(nameof(GetByIdPlaceholder), "Order", new { id = orderId }, Request.Scheme) ?? $"/Order/{orderId}";
                return Created(location, new { id = orderId });
            }
            catch (ArgumentException ae)
            {
                _logger.LogWarning(ae, "Validation failed while creating order.");
                return BadRequest(ae.Message);
            }
            catch (InvalidOperationException ioe)
            {
                _logger.LogWarning(ioe, "Domain error while creating order.");
                return NotFound(ioe.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while creating order.");
                return Problem(detail: ex.Message, statusCode: 500);
            }
        }

        // Placeholder action used only to generate a Url.Action target for Created responses.
        // Marked NonAction so Swagger and routing won't expose it as an actual endpoint.
        [NonAction]
        public IActionResult GetByIdPlaceholder(int id) => NoContent();
    }
}