using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using todoProject.Models;
using TodoProject.Domain;

namespace Todoproject.Services.Contracts
{
    public interface ITodoService
    {
        
        Task<IEnumerable<TodoResponse>> GetAllTodosAsync();
        Task<IEnumerable<TodoResponse>> GetAllTodosByNameAsync(string name);

        Task<bool> AddTodoAsync(TodoRequest todoRequest);
        Task<bool> DeleteTodosAsync(int todoId);
    }
}
