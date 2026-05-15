using LopezLuisQuiz.Models;
using Microsoft.EntityFrameworkCore;

namespace LopezLuisQuiz.Control
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options): base(options) { }

        public DbSet<Cliente> Cliente { get; set; }
    }
}
