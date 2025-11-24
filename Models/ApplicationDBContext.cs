using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Famıly_Tree.Models;

namespace Family_Tree.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<FamilyMember> FamilyMembers { get; set; }
        public DbSet<PendingFamilyMember> PendingFamilyMembers { get; set; }
        public DbSet<DonationContent> DonationContents { get; set; }
        public DbSet<AboutContent> AboutContents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // تعريف العلاقة بين الأعضاء (Parent-Children)
            modelBuilder.Entity<FamilyMember>()
                .HasOne(fm => fm.Parent)
                .WithMany(fm => fm.Children)
                .HasForeignKey(fm => fm.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            // بيانات العائلة (Seeding)
            modelBuilder.Entity<FamilyMember>().HasData(
                new FamilyMember { Id = 1, Name = "عثمان", gender = "Male", IsDead = false },
                new FamilyMember { Id = 2, Name = "عبدالله", ParentId = 1, gender = "Male", IsDead = false },

                //adballh sons
                new FamilyMember { Id = 3, Name = "زامل", ParentId = 2, gender = "Male", IsDead = false },
                new FamilyMember { Id = 4, Name = "عبدالمحسن", ParentId = 2, gender = "Male", IsDead = false },
                new FamilyMember { Id = 5, Name = "عثمان", ParentId = 2, gender = "Male", IsDead = false },
                new FamilyMember { Id = 6, Name = "سعد", ParentId = 2, gender = "Male", IsDead = false },
               
                //zamel sons

                new FamilyMember { Id = 7, Name = "محمد", ParentId = 3, gender = "Male", IsDead = false },
                new FamilyMember { Id = 8, Name = "عبدالله", ParentId = 3, gender = "Male", IsDead = false },

                new FamilyMember { Id = 9, Name = "سليمان", ParentId = 3, gender = "Male", IsDead = false },
               

                new FamilyMember { Id = 22, Name = "عبدالعزيز", ParentId = 3, gender = "Male", IsDead = false },
               

                new FamilyMember { Id = 38, Name = "عبدالرحمن", ParentId = 3, gender = "Male", IsDead = false },

                //adbelmohsen sons
              
                new FamilyMember { Id = 61, Name = "أحمد", ParentId = 4, gender = "Male", IsDead = false },
               

                new FamilyMember { Id = 64, Name = "محمد", ParentId = 4, gender = "Male", IsDead = false },

                //osman sons
              
                new FamilyMember { Id = 67, Name = "عبدالله", ParentId = 5, gender = "Male", IsDead = false },
                new FamilyMember { Id = 68, Name = "ادريس", ParentId = 5, gender = "Male", IsDead = false },
                new FamilyMember { Id = 69, Name = "ناصر", ParentId = 5, gender = "Male", IsDead = false },

                
                //saad sons
                new FamilyMember { Id = 70, Name = "محمد", ParentId = 6, gender = "Male", IsDead = false },
                 
               new FamilyMember { Id = 71, Name = "ادريس", ParentId = 6, gender = "Male", IsDead = false },
               new FamilyMember { Id = 72, Name = "عبدالله", ParentId = 6, gender = "Male", IsDead = false }
        


            );
        }
    }
}
