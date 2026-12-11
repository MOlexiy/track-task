using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrackTask.Domain.Entities;
using TrackTask.Domain.Enums;

namespace TrackTask.Infrastructure.Persistence.Configurations;

public sealed class ProjectMemberConfiguration : IEntityTypeConfiguration<ProjectMember>
{
    public void Configure(EntityTypeBuilder<ProjectMember> builder)
    {
        builder.ToTable("project_members");

        builder.HasKey(pm => new { pm.ProjectId, pm.UserId });

        builder.Property(pm => pm.ProjectId)
            .HasColumnName("project_id");

        builder.Property(pm => pm.UserId)
            .HasColumnName("user_id");

        builder.Property(pm => pm.Role)
            .HasColumnName("role")
            .HasConversion<string>()
            .HasMaxLength(32)
            .HasDefaultValue(ProjectRole.Engineer)
            .IsRequired();

        builder.Property(pm => pm.JoinedAt)
            .HasColumnName("joined_at")
            .IsRequired();

        builder.HasOne(pm => pm.Project)
            .WithMany(p => p.Members)
            .HasForeignKey(pm => pm.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pm => pm.User)
            .WithMany(u => u.ProjectMemberships)
            .HasForeignKey(pm => pm.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(pm => pm.UserId)
            .HasDatabaseName("ix_project_members_user_id");
    }
}
