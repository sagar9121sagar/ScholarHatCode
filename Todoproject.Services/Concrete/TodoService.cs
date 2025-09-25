using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using todoProject.Models;
using Todoproject.Services.Contracts;
using Todoproject.Services.Mapper;
using TodoProject.Repositories.Repositories.Contracts;
using Todoproject.Services.Mapper;
using Microsoft.EntityFrameworkCore;

namespace Todoproject.Services.Concrete
{
    public class TodoService : ITodoService
    {
        // my service layer is connecting to Database layer(ITodoRepository)
        private readonly ITodoRepository _repository;
        private readonly IUserRepository _userRepository;
        public TodoService(ITodoRepository todoRepository) 
        {
            _repository = todoRepository;
            _repository= todoRepository;
        }

        public Task<bool> AddTodoAsync(TodoRequest todos)
        {
            //we need to do maping 
            var domainTodos = todos.ToTodos();// request to domain model
           return  _repository.AddTodosAsync(domainTodos);
        }

        public async Task<bool> DeleteTodosAsync(int todoId)
        {
            return  await _repository.DeletedTodoIdsAsync(todoId);
        }

        public async Task< IEnumerable<TodoResponse>> GetAllTodosAsync()
        {
            var todos = await _repository.GetAllTodosAsync();

            //return todos.ToTodoResponses();
            return  todos.ToTodoResponsesLinq();

            //Maping -- extention methods

            //return todos.ToTodoResponses(); will replace below code
            //if (todos.Any())
            //{
            //    foreach (var todo in todos)
            //    {
            //        TodoResponse response = 
            //            new TodoResponse()
            //            {
            //                CreatedDate = todo.CreatedDate,
            //                IsCompleted = todo.IsCompleted,
            //                TodoId=todo.TodoId,
            //                TodoName=todo.TodoName,
            //            };
            //    }
            //}
            //return todoList;
        }

        //service layer to get Todos by name
        public async Task<IEnumerable<TodoResponse>> GetAllTodosByNameAsync(string name)
        {
            //need tro call repository layer
            var todos = await _repository.GetAllTodosAsync(name);
            // Mapping ToTodoResponsesLinq
            return todos.ToTodoResponsesLinq();
            // call this method in side controller
        }
    }
}
