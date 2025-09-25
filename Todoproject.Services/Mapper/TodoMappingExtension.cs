using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using todoProject.Models;
using TodoProject.Domain;

namespace Todoproject.Services.Mapper
{
    public static class TodoMappingExtension
    {

        // Mapping 
        public static IEnumerable<TodoResponse> ToTodoResponses( this IEnumerable<Todos> todos)
        {
            //maping
            List<TodoResponse> todoList = new List<TodoResponse>();
            if (todos.Any())
            {
                foreach (var todo in todos)
                {
                    TodoResponse response =
                        new TodoResponse()
                        {
                            CreatedDate = todo.CreatedDate,
                            IsCompleted = todo.IsCompleted,
                            TodoId = todo.TodoId,
                            TodoName = todo.TodoName,
                        };
                }
            }
            return todoList;
        }
        //both methods will do same things

        public static IEnumerable<TodoResponse> ToTodoResponsesLinq(this IEnumerable<Todos> todos)
        {
            return todos.Select(x => x.TodoresponceLinq());
        }
        //mapping
        public static TodoResponse TodoresponceLinq(this Todos todos)
        {
            return new TodoResponse
            {
                CreatedDate = todos.CreatedDate,
                IsCompleted = todos.IsCompleted,
                TodoId = todos.TodoId, 
                TodoName = todos.TodoName,
            };
        }
        //used for PUT  below method is mapping
        public static Todos ToTodos( this TodoRequest todoRequest)
        {
            //Todorequest is converted in to Todos domain model
            return new Todos
            {
                TodoName=todoRequest.TodoName,
                IsCompleted=todoRequest.IsCompleted
            };

        }

    }
}
