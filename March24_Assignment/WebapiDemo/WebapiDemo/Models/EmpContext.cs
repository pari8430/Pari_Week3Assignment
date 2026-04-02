using Microsoft.EntityFrameworkCore;

namespace WebapiDemo.Models
{
    public class EmpContext : DbContext
    {
        public EmpContext(DbContextOptions dbContextOptions) :
            base(dbContextOptions)
        {

        }
        public DbSet<Employee> employees
        {
            get; set;
        }
    }
}
