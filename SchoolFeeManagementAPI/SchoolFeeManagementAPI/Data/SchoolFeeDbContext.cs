using Microsoft.EntityFrameworkCore;
using SchoolFeeManagementAPI.Models;

namespace SchoolFeeManagementAPI.Data
{
    public class SchoolFeeDbContext : DbContext
    {
        public SchoolFeeDbContext(DbContextOptions<SchoolFeeDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<ClassSection> ClassSections { get; set; }
        public DbSet<FeeStructure> FeeStructures { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<BusServiceRequest> BusServiceRequests { get; set; }
        public DbSet<SupportTicket> SupportTickets { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // User configurations
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Role).HasConversion<int>();
                
                entity.HasOne(e => e.ClassSection)
                    .WithMany(e => e.Staff)
                    .HasForeignKey(e => e.ClassSectionId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Student configurations
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.StudentId).IsUnique();
                entity.Property(e => e.Status).HasConversion<int>();
                
                entity.HasOne(e => e.ClassSection)
                    .WithMany(e => e.Students)
                    .HasForeignKey(e => e.ClassSectionId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasOne(e => e.ParentUser)
                    .WithMany(e => e.Children)
                    .HasForeignKey(e => e.ParentUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ClassSection configurations
            modelBuilder.Entity<ClassSection>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.Class, e.Section }).IsUnique();
            });

            // FeeStructure configurations
            modelBuilder.Entity<FeeStructure>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TuitionFee).HasPrecision(18, 2);
                entity.Property(e => e.LibraryFee).HasPrecision(18, 2);
                entity.Property(e => e.BusFeeUnder5Km).HasPrecision(18, 2);
                entity.Property(e => e.BusFee5To10Km).HasPrecision(18, 2);
                entity.Property(e => e.BusFee10To20Km).HasPrecision(18, 2);
                entity.Property(e => e.BusFeeAbove20Km).HasPrecision(18, 2);
                
                entity.HasOne(e => e.ClassSection)
                    .WithMany(e => e.FeeStructures)
                    .HasForeignKey(e => e.ClassSectionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Payment configurations
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Status).HasConversion<int>();
                entity.Property(e => e.PaymentMethod).HasConversion<int>();
                entity.Property(e => e.TuitionFee).HasPrecision(18, 2);
                entity.Property(e => e.LibraryFee).HasPrecision(18, 2);
                entity.Property(e => e.BusFee).HasPrecision(18, 2);
                entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
                entity.Property(e => e.AmountPaid).HasPrecision(18, 2);
                entity.Property(e => e.Balance).HasPrecision(18, 2);
                entity.Property(e => e.LateFee).HasPrecision(18, 2);
                
                entity.HasOne(e => e.Student)
                    .WithMany(e => e.Payments)
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // BusServiceRequest configurations
            modelBuilder.Entity<BusServiceRequest>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.RequestType).HasConversion<int>();
                entity.Property(e => e.Status).HasConversion<int>();
                
                entity.HasOne(e => e.Student)
                    .WithMany(e => e.BusServiceRequests)
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.ProcessedByUser)
                    .WithMany()
                    .HasForeignKey(e => e.ProcessedByUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // SupportTicket configurations
            modelBuilder.Entity<SupportTicket>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Status).HasConversion<int>();
                entity.Property(e => e.Priority).HasConversion<int>();
                
                entity.HasOne(e => e.CreatedByUser)
                    .WithMany(e => e.SupportTickets)
                    .HasForeignKey(e => e.CreatedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasOne(e => e.Student)
                    .WithMany()
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.SetNull);
                
                entity.HasOne(e => e.AssignedToUser)
                    .WithMany()
                    .HasForeignKey(e => e.AssignedToUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Document configurations
            modelBuilder.Entity<Document>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DocumentType).HasConversion<int>();
                
                entity.HasOne(e => e.Student)
                    .WithMany(e => e.Documents)
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.SetNull);
                
                entity.HasOne(e => e.UploadedByUser)
                    .WithMany()
                    .HasForeignKey(e => e.UploadedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Notification configurations
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Type).HasConversion<int>();
                entity.Property(e => e.EmailStatus).HasConversion<int>();
                entity.Property(e => e.SmsStatus).HasConversion<int>();
                
                entity.HasOne(e => e.RecipientUser)
                    .WithMany()
                    .HasForeignKey(e => e.RecipientUserId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.Student)
                    .WithMany()
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Receipt configurations
            modelBuilder.Entity<Receipt>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.HasOne(e => e.Payment)
                    .WithMany()
                    .HasForeignKey(e => e.PaymentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // AuditLog configurations
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Action).HasConversion<int>();
                
                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}