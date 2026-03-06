using JwtWithIdentity.Datas;
using JwtWithIdentity.Models.DTOS;
using JwtWithIdentity.Models.Entities.Concretes;
using JwtWithIdentity.Services.Abstracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JwtWithIdentity.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ToDoItemController : ControllerBase
    {
        private readonly IToDoItemService _todoItemService;

        public ToDoItemController(IToDoItemService todoItemService)
        {
            _todoItemService = todoItemService;
        }
        [Authorize]
        [HttpPost("AddItem")]
        public async Task<IActionResult> AddItem([FromBody] ToDoItemAddDTO item)
        {
            if (item == null)
            {
                return BadRequest("TodoItem cannot be null");
            }

            var created = await _todoItemService.CreateTodoItem(item);

            if (!created)
                return BadRequest("Todo item could not be created. Maybe duplicate or invalid.");

            return Ok("Todo item created...");
        }
    }

}
