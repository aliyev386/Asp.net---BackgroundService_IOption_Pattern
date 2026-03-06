using JwtWithIdentity.Models.Entities.Concretes;
using JwtWithIdentity.Repositories.Abstracts.Common;

namespace JwtWithIdentity.Repositories.Abstracts.Interfaces
{
    public interface ITodoListRepository : IGenericRepository<ToDoItem>
    {
        Task<ToDoItem> GetByTitleAsync(string title);
        Task<ToDoItem> GetByTitleAndUserIdAsync(string title, string userId);
    }
}
