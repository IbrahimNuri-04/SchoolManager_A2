using Microsoft.EntityFrameworkCore;
using SchoolManager.Models;

public class SchoolManagerContext(DbContextOptions<SchoolManagerContext> options) : DbContext(options)
{
    public DbSet<SchoolManager.Models.Student> Student { get; set; } = default!;
    public DbSet<Courses> Course { get; set; }
}
