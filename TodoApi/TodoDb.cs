using Microsoft.EntityFrameworkCore;

namespace TodoApi
{
    public class TodoDb:DbContext
    {
        public TodoDb(DbContextOptions<TodoDb> options) :base(options)
        {
            
        }

        public DbSet<Todoitem> Todos { get; set; }
    }
}
