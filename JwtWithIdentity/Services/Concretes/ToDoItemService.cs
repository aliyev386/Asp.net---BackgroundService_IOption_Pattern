using JwtWithIdentity.Datas;
using JwtWithIdentity.Models.DTOS;
using JwtWithIdentity.Models.Entities.Concretes;
using JwtWithIdentity.Services.Abstracts;

namespace JwtWithIdentity.Services.Concretes
{
    public class ToDoItemService : IToDoItemService
    {
        private readonly AppDbContext _context;

        public ToDoItemService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateTodoItem(ToDoItemAddDTO todoItem)
        {
            try
            {
                var newEntity = new ToDoItem
                {
                    Title = todoItem.Title,
                    Description = todoItem.Description,
                    UserId = todoItem.UserId,
                    ExpireDate = todoItem.Expiredate,
                    IsCompleted = false,
                    CreatedAt = DateTime.Now
                };

                await _context.ToDoItems.AddAsync(newEntity);

                var result = await _context.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
}
