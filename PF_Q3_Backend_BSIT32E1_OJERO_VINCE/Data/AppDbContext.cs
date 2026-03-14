using Microsoft.EntityFrameworkCore;
using PF_Q3_Backend.Models;
using System.Collections.Generic;

namespace PF_Q3_Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<TodoItem> TodoItems { get; set; }
    }
}