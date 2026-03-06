using JwtWithIdentity.Datas;
using JwtWithIdentity.Models.Entities.Concretes;
using JwtWithIdentity.Repositories.Abstracts.Interfaces;
using JwtWithIdentity.Repositories.Concretes.Common;
using Microsoft.EntityFrameworkCore;

namespace JwtWithIdentity.Repositories.Concretes.Implementations;

public class TodoListRepository : GenericRepository<ToDoItem>, ITodoListRepository
{
    public TodoListRepository(AppDbContext context) : base(context) { }
    public Task<ToDoItem> GetByTitleAndUserIdAsync(string title, string userId)
    {

        return _table.FirstOrDefaultAsync(x => x.Title == title && x.UserId == userId)!;
    }

    public async Task<ToDoItem> GetByTitleAsync(string title)
    {
        return await _table.FirstOrDefaultAsync(x => x.Title == title);
    }
}
