using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class TaskItemDbContext:DbContext
    {
        public TaskItemDbContext() {}
        public TaskItemDbContext(DbContextOptions<TaskItemDbContext> options) : base(options) { }

        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.ApplyConfiguration(new Configuration.TaskConfiguration());
        }

        }
 }
