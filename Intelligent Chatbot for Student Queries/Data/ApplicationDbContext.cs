using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Intelligent_Chatbot_for_Student_Queries.Data
{
    using Intelligent_Chatbot_for_Student_Queries.Models;
    using Microsoft.EntityFrameworkCore;
 

    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<ChatHistory> ChatHistories { get; set; }
        public DbSet<KnowledgeBase> KnowledgeBases { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>().HasData(
                new Role { RoleID = 1, RoleName = "Admin" },
                new Role { RoleID = 2, RoleName = "Student" },
                new Role { RoleID = 3, RoleName = "Employee" }
            );
        }
    }
}
