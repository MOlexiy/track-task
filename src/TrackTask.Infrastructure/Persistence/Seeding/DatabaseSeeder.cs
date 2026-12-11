using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TrackTask.Domain.Entities;
using TrackTask.Domain.Enums;

namespace TrackTask.Infrastructure.Persistence.Seeding;

/// <summary>
/// Applies pending EF Core migrations and populates deterministic engineering sample data
/// if the database is empty.
/// </summary>
public static class DatabaseSeeder
{
    public static async Task MigrateAndSeedAsync(
        AppDbContext dbContext,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Applying pending PostgreSQL migrations...");
        await dbContext.Database.MigrateAsync(cancellationToken);

        if (await dbContext.Users.AnyAsync(cancellationToken))
        {
            logger.LogInformation("Database already contains seed data; skipping seeding.");
            return;
        }

        logger.LogInformation("Seeding initial engineering projects, users, tasks, attachments, and comments...");

        var baseTime = new DateTimeOffset(2026, 3, 1, 9, 0, 0, TimeSpan.Zero);

        var olena = new User
        {
            Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
            Email = "olena.kovalenko@engtrack.io",
            FullName = "Olena Kovalenko",
            JobTitle = "Lead Structural Engineer",
            IsActive = true,
            CreatedAt = baseTime,
            UpdatedAt = baseTime
        };

        var dmytro = new User
        {
            Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
            Email = "dmytro.shevchenko@engtrack.io",
            FullName = "Dmytro Shevchenko",
            JobTitle = "Senior CAD / BIM Specialist",
            IsActive = true,
            CreatedAt = baseTime,
            UpdatedAt = baseTime
        };

        var iryna = new User
        {
            Id = Guid.Parse("10000000-0000-0000-0000-000000000003"),
            Email = "iryna.bondar@engtrack.io",
            FullName = "Iryna Bondar",
            JobTitle = "Electrical Systems Engineer",
            IsActive = true,
            CreatedAt = baseTime,
            UpdatedAt = baseTime
        };

        var taras = new User
        {
            Id = Guid.Parse("10000000-0000-0000-0000-000000000004"),
            Email = "taras.melnyk@engtrack.io",
            FullName = "Taras Melnyk",
            JobTitle = "QA & Compliance Reviewer",
            IsActive = true,
            CreatedAt = baseTime,
            UpdatedAt = baseTime
        };

        var bridgeProject = new Project
        {
            Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
            Code = "BRG-2026",
            Name = "Dnipro Cable-Stayed Bridge Retrofit",
            Description = "Structural reinforcement, cable anchorage inspection, and seismic monitoring instrumentation for the north span.",
            Status = ProjectStatus.Active,
            CreatedById = olena.Id,
            CreatedAt = baseTime,
            UpdatedAt = baseTime
        };

        var substationProject = new Project
        {
            Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
            Code = "SUB-2026",
            Name = "Substation 110kV Modernization",
            Description = "Replacement of 110kV GIS switchgear bays, protection relay panels, and SCADA telemetry cabinets.",
            Status = ProjectStatus.Active,
            CreatedById = iryna.Id,
            CreatedAt = baseTime.AddDays(2),
            UpdatedAt = baseTime.AddDays(2)
        };

        var memberships = new[]
        {
            new ProjectMember { ProjectId = bridgeProject.Id, UserId = olena.Id, Role = ProjectRole.Owner, JoinedAt = baseTime },
            new ProjectMember { ProjectId = bridgeProject.Id, UserId = dmytro.Id, Role = ProjectRole.Engineer, JoinedAt = baseTime },
            new ProjectMember { ProjectId = bridgeProject.Id, UserId = taras.Id, Role = ProjectRole.Viewer, JoinedAt = baseTime.AddDays(1) },

            new ProjectMember { ProjectId = substationProject.Id, UserId = iryna.Id, Role = ProjectRole.Owner, JoinedAt = baseTime.AddDays(2) },
            new ProjectMember { ProjectId = substationProject.Id, UserId = dmytro.Id, Role = ProjectRole.Engineer, JoinedAt = baseTime.AddDays(2) },
            new ProjectMember { ProjectId = substationProject.Id, UserId = olena.Id, Role = ProjectRole.Manager, JoinedAt = baseTime.AddDays(3) }
        };

        var task1 = new TaskItem
        {
            Id = Guid.Parse("30000000-0000-0000-0000-000000000001"),
            ProjectId = bridgeProject.Id,
            Title = "Verify main cable anchorage fatigue calculations",
            Description = "Run finite-element fatigue verification under Eurocode 3 load combinations LC-1 through LC-6.",
            Status = TaskItemStatus.InProgress,
            Priority = TaskPriority.High,
            AssigneeId = olena.Id,
            CreatedById = olena.Id,
            Deadline = baseTime.AddDays(14),
            CreatedAt = baseTime.AddDays(1),
            UpdatedAt = baseTime.AddDays(4)
        };

        var task2 = new TaskItem
        {
            Id = Guid.Parse("30000000-0000-0000-0000-000000000002"),
            ProjectId = bridgeProject.Id,
            Title = "Prepare north-span anchorage reinforcement drawing Rev.B",
            Description = "Incorporate 45mm gusset plate thickness update and weld detail W-12 into the CAD assembly.",
            Status = TaskItemStatus.InReview,
            Priority = TaskPriority.Critical,
            AssigneeId = dmytro.Id,
            CreatedById = olena.Id,
            Deadline = baseTime.AddDays(10),
            CreatedAt = baseTime.AddDays(2),
            UpdatedAt = baseTime.AddDays(5)
        };

        var task3 = new TaskItem
        {
            Id = Guid.Parse("30000000-0000-0000-0000-000000000003"),
            ProjectId = bridgeProject.Id,
            Title = "Compile ultrasonic weld inspection checklist",
            Description = "Prepare QA acceptance protocol for shop-welded anchorage stiffeners.",
            Status = TaskItemStatus.Done,
            Priority = TaskPriority.Medium,
            AssigneeId = taras.Id,
            CreatedById = olena.Id,
            Deadline = baseTime.AddDays(7),
            CreatedAt = baseTime.AddDays(1),
            UpdatedAt = baseTime.AddDays(6)
        };

        var task4 = new TaskItem
        {
            Id = Guid.Parse("30000000-0000-0000-0000-000000000004"),
            ProjectId = substationProject.Id,
            Title = "Finalize 110kV single-line diagram for Bay 3 & Bay 4",
            Description = "Update busbar coupler interlocks and current transformer ratios per utility grid code.",
            Status = TaskItemStatus.Todo,
            Priority = TaskPriority.High,
            AssigneeId = iryna.Id,
            CreatedById = iryna.Id,
            Deadline = baseTime.AddDays(21),
            CreatedAt = baseTime.AddDays(3),
            UpdatedAt = baseTime.AddDays(3)
        };

        var task5 = new TaskItem
        {
            Id = Guid.Parse("30000000-0000-0000-0000-000000000005"),
            ProjectId = substationProject.Id,
            Title = "Model cable trench routing in BIM",
            Description = "Check clearance between high-voltage XLPE conduits and control fiber ducts.",
            Status = TaskItemStatus.InProgress,
            Priority = TaskPriority.Medium,
            AssigneeId = dmytro.Id,
            CreatedById = iryna.Id,
            Deadline = baseTime.AddDays(18),
            CreatedAt = baseTime.AddDays(4),
            UpdatedAt = baseTime.AddDays(5)
        };

        var attachments = new[]
        {
            new TaskAttachment
            {
                Id = Guid.Parse("40000000-0000-0000-0000-000000000001"),
                TaskId = task2.Id,
                FileName = "north-span-anchorage-revB.dwg",
                ContentType = "application/acad",
                SizeBytes = 4_823_040,
                StorageKey = $"mock/{task2.Id}/40000000-0000-0000-0000-000000000001-north-span-anchorage-revB.dwg",
                Revision = "Rev.B",
                Description = "Updated anchorage gusset plate to 45mm S355J2 steel.",
                UploadedById = dmytro.Id,
                UploadedAt = baseTime.AddDays(4)
            },
            new TaskAttachment
            {
                Id = Guid.Parse("40000000-0000-0000-0000-000000000002"),
                TaskId = task1.Id,
                FileName = "eurocode3-fatigue-report-v1.pdf",
                ContentType = "application/pdf",
                SizeBytes = 1_942_110,
                StorageKey = $"mock/{task1.Id}/40000000-0000-0000-0000-000000000002-eurocode3-fatigue-report-v1.pdf",
                Revision = "Rev.A",
                Description = "Preliminary FEA stress contour summary.",
                UploadedById = olena.Id,
                UploadedAt = baseTime.AddDays(3)
            },
            new TaskAttachment
            {
                Id = Guid.Parse("40000000-0000-0000-0000-000000000003"),
                TaskId = task4.Id,
                FileName = "sub110-bay3-bay4-sld.pdf",
                ContentType = "application/pdf",
                SizeBytes = 865_420,
                StorageKey = $"mock/{task4.Id}/40000000-0000-0000-0000-000000000003-sub110-bay3-bay4-sld.pdf",
                Revision = "Rev.0",
                Description = "Draft single-line diagram for internal review.",
                UploadedById = iryna.Id,
                UploadedAt = baseTime.AddDays(3)
            }
        };

        var comments = new[]
        {
            new TaskComment
            {
                Id = Guid.Parse("50000000-0000-0000-0000-000000000001"),
                TaskId = task2.Id,
                AuthorId = dmytro.Id,
                Body = "Uploaded Rev.B drawing with updated 45mm gusset plate and weld detail W-12. Ready for structural check.",
                CreatedAt = baseTime.AddDays(4).AddHours(1),
                UpdatedAt = baseTime.AddDays(4).AddHours(1)
            },
            new TaskComment
            {
                Id = Guid.Parse("50000000-0000-0000-0000-000000000002"),
                TaskId = task2.Id,
                AuthorId = olena.Id,
                Body = "Checked load case LC-4 against the new plate thickness — utilization is 0.89. Please double-check bolt edge distance on sheet 3.",
                CreatedAt = baseTime.AddDays(5).AddHours(2),
                UpdatedAt = baseTime.AddDays(5).AddHours(2)
            },
            new TaskComment
            {
                Id = Guid.Parse("50000000-0000-0000-0000-000000000003"),
                TaskId = task1.Id,
                AuthorId = taras.Id,
                Body = "Confirmed material certificates for S355J2 batch #2026-14 match the FEA assumptions.",
                CreatedAt = baseTime.AddDays(4).AddHours(5),
                UpdatedAt = baseTime.AddDays(4).AddHours(5)
            }
        };

        await dbContext.Users.AddRangeAsync(new[] { olena, dmytro, iryna, taras }, cancellationToken);
        await dbContext.Projects.AddRangeAsync(new[] { bridgeProject, substationProject }, cancellationToken);
        await dbContext.ProjectMembers.AddRangeAsync(memberships, cancellationToken);
        await dbContext.Tasks.AddRangeAsync(new[] { task1, task2, task3, task4, task5 }, cancellationToken);
        await dbContext.TaskAttachments.AddRangeAsync(attachments, cancellationToken);
        await dbContext.TaskComments.AddRangeAsync(comments, cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Database seeding completed successfully.");
    }
}
