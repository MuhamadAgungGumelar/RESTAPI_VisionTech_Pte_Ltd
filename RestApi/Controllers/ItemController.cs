using RestApi.Models;
using RestApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace RestApi.Controllers
{
    /// <summary>
    /// Items management controller
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ItemsController : ControllerBase
    {
        private readonly IItemService _itemService;
        private readonly ILogger<ItemsController> _logger;

        public ItemsController(IItemService itemService, ILogger<ItemsController> logger)
        {
            _itemService = itemService;
            _logger = logger;
        }

        /// <summary>
        /// Get all items
        /// </summary>
        /// <returns>List of all items</returns>
        /// <response code="200">Returns the list of items</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<Item>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var items = await _itemService.GetAllItemsAsync();
                return Ok(new ApiResponse<IEnumerable<Item>>
                {
                    Success = true,
                    Message = "Items retrieved successfully",
                    Data = items
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all items");
                return StatusCode(500, new ApiResponse<IEnumerable<Item>>
                {
                    Success = false,
                    Message = "Internal server error"
                });
            }
        }

        /// <summary>
        /// Get item by ID
        /// </summary>
        /// <param name="id">Item ID</param>
        /// <returns>Item details</returns>
        /// <response code="200">Returns the item</response>
        /// <response code="404">Item not found</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<Item>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<Item>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var item = await _itemService.GetItemByIdAsync(id);

                if (item == null)
                {
                    return NotFound(new ApiResponse<Item>
                    {
                        Success = false,
                        Message = $"Item with id {id} not found"
                    });
                }

                return Ok(new ApiResponse<Item>
                {
                    Success = true,
                    Message = "Item retrieved successfully",
                    Data = item
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving item with id {Id}", id);
                return StatusCode(500, new ApiResponse<Item>
                {
                    Success = false,
                    Message = "Internal server error"
                });
            }
        }

        /// <summary>
        /// Create a new item
        /// </summary>
        /// <param name="dto">Item data</param>
        /// <returns>Created item</returns>
        /// <response code="201">Item created successfully</response>
        /// <response code="400">Invalid input</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<Item>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<Item>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateItemDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new ApiResponse<Item>
                    {
                        Success = false,
                        Message = "Invalid input data"
                    });
                }

                var item = await _itemService.CreateItemAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = item.Id },
                    new ApiResponse<Item>
                    {
                        Success = true,
                        Message = "Item created successfully",
                        Data = item
                    });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse<Item>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating item");
                return StatusCode(500, new ApiResponse<Item>
                {
                    Success = false,
                    Message = "Internal server error"
                });
            }
        }

        /// <summary>
        /// Update an existing item
        /// </summary>
        /// <param name="id">Item ID</param>
        /// <param name="dto">Updated item data</param>
        /// <returns>Updated item</returns>
        /// <response code="200">Item updated successfully</response>
        /// <response code="404">Item not found</response>
        /// <response code="400">Invalid input</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<Item>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<Item>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<Item>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateItemDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new ApiResponse<Item>
                    {
                        Success = false,
                        Message = "Invalid input data"
                    });
                }

                var item = await _itemService.UpdateItemAsync(id, dto);

                if (item == null)
                {
                    return NotFound(new ApiResponse<Item>
                    {
                        Success = false,
                        Message = $"Item with id {id} not found"
                    });
                }

                return Ok(new ApiResponse<Item>
                {
                    Success = true,
                    Message = "Item updated successfully",
                    Data = item
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new ApiResponse<Item>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating item with id {Id}", id);
                return StatusCode(500, new ApiResponse<Item>
                {
                    Success = false,
                    Message = "Internal server error"
                });
            }
        }

        /// <summary>
        /// Delete an item
        /// </summary>
        /// <param name="id">Item ID</param>
        /// <returns>Deletion status</returns>
        /// <response code="200">Item deleted successfully</response>
        /// <response code="404">Item not found</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _itemService.DeleteItemAsync(id);

                if (!deleted)
                {
                    return NotFound(new ApiResponse<object>
                    {
                        Success = false,
                        Message = $"Item with id {id} not found"
                    });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = $"Item with id {id} deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting item with id {Id}", id);
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Internal server error"
                });
            }
        }
    }
}
