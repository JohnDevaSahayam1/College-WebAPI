using DepartmentAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DepartmentAPI.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):base(options)
        {

        }
        public DbSet<Department> Department { get; set; }
        public DbSet<Section> Section { get; set; }

    }
}
