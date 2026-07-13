using Microsoft.EntityFrameworkCore;

namespace Rdcl.Models
{
    public class DatabaseContext:DbContext
    {
        public DatabaseContext(DbContextOptions options): base(options)
        {

        }
        public DbSet<StudentsData> studentsData { get; set; }
    }
}
