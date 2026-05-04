using ContactService.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactService.Infrastructure.Data;

public class ContactServiceDbContext : DbContext
{
    public ContactServiceDbContext(DbContextOptions<ContactServiceDbContext> options)
        : base(options)
    {
    }

    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<JobRequisitionContact> JobRequisitionContacts => Set<JobRequisitionContact>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Contact>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.UserId)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.Email)
                .HasMaxLength(256);

            entity.Property(e => e.LinkedInUrl)
                .HasMaxLength(2048);

            entity.Property(e => e.AgencyName)
                .HasMaxLength(256);

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.Property(e => e.UpdatedAt)
                .IsRequired();

            entity.Property(e => e.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => new { e.UserId, e.IsDeleted });

            entity.HasQueryFilter(e => !e.IsDeleted);

            entity.ToTable("contacts");
        });

        modelBuilder.Entity<JobRequisitionContact>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.JobRequisitionId)
                .IsRequired();

            entity.Property(e => e.ContactId)
                .IsRequired();

            entity.Property(e => e.RoleType)
                .HasConversion<string>()
                .HasMaxLength(64)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasOne(e => e.Contact)
                .WithMany(c => c.JobRequisitionContacts)
                .HasForeignKey(e => e.ContactId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.JobRequisitionId);
            entity.HasIndex(e => e.ContactId);
            entity.HasIndex(e => new { e.JobRequisitionId, e.ContactId, e.RoleType })
                .IsUnique();

            entity.ToTable("job_requisition_contacts");
        });
    }
}
