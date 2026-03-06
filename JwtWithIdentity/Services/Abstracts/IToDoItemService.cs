using JwtWithIdentity.Models.DTOS;

namespace JwtWithIdentity.Services.Abstracts
{
    public interface IToDoItemService
    {
        Task<bool> CreateTodoItem(ToDoItemAddDTO todoItem);
    }
}
