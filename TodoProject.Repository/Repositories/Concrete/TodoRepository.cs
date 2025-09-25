using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Abstractions;
using TodoProject.Domain;
using TodoProject.Repositories.Repositories.Contracts;


// IQueryable
// IEnumerable


namespace TodoProject.Repositories.Repositories.Concrete
{
    public class TodoRepository : ITodoRepository
    {
        private readonly TodoDbcontext _dbContext;

        public TodoRepository(TodoDbcontext todoDbContext)
        {
            _dbContext = todoDbContext;
        }

        public async Task<bool> AddTodosAsync(Todos todos)
        {
            //   TodoDbContext ss = new TodoDbContext();


            _dbContext.Todos.Add(todos);
            _dbContext.Entry(todos).State = EntityState.Added;
            int rowsInserted = await _dbContext.SaveChangesAsync();

            return rowsInserted > 0;

            // insert into dbo.Todos(TodoName, IsCompleted, CreatedDate) values ('','','')
        }

        public async Task<bool> DeletedTodoIdsAsync(int todoId)
        {
            var records = await _dbContext.Todos.FindAsync(todoId);
            if(records != null)
            {
                _dbContext.Todos.Remove(records);
                _dbContext.Entry(records).State = EntityState.Deleted; // tells the current state and teklls Entityframe that we are adding, deleting modifying record
               int recordsDeleted= await _dbContext.SaveChangesAsync();
                return recordsDeleted > 0;
            }
            throw new Exception($"todo with Id {todoId} doesent exists");
        }

        public async Task<IEnumerable<Todos>> GetAllTodosAsync()
        {
            return await _dbContext.Todos.ToListAsync();

            // select * from Todos WHERE COMPLEtion_Date > getdate() + 1
        }

        public async Task<IEnumerable<Todos>> GetAllTodosAsync(string todoName)
        {
            return await _dbContext.Todos.Where(x => x.TodoName.StartsWith(todoName)).ToListAsync();


            // select * from todos where name like '%ss%'
        }
    }
}
