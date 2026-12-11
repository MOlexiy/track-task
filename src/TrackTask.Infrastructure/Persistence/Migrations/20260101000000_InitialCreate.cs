using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrackTask.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                full_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                job_title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "projects",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false, defaultValue: "Active"),
                created_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_projects", x => x.id);
                table.CheckConstraint("ck_projects_code_not_empty", "length(trim(code)) >= 2");
                table.ForeignKey(
                    name: "FK_projects_users_created_by_id",
                    column: x => x.created_by_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "project_members",
            columns: table => new
            {
                project_id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                role = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false, defaultValue: "Engineer"),
                joined_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_project_members", x => new { x.project_id, x.user_id });
                table.ForeignKey(
                    name: "FK_project_members_projects_project_id",
                    column: x => x.project_id,
                    principalTable: "projects",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_project_members_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "tasks",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                project_id = table.Column<Guid>(type: "uuid", nullable: false),
                title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false, defaultValue: "Todo"),
                priority = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false, defaultValue: "Medium"),
                assignee_id = table.Column<Guid>(type: "uuid", nullable: true),
                created_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                deadline = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_tasks", x => x.id);
                table.CheckConstraint("ck_tasks_title_not_empty", "length(trim(title)) >= 3");
                table.ForeignKey(
                    name: "FK_tasks_projects_project_id",
                    column: x => x.project_id,
                    principalTable: "projects",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_tasks_users_assignee_id",
                    column: x => x.assignee_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_tasks_users_created_by_id",
                    column: x => x.created_by_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "task_attachments",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                task_id = table.Column<Guid>(type: "uuid", nullable: false),
                file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                content_type = table.Column<string>(type: "character varying(127)", maxLength: 127, nullable: false),
                size_bytes = table.Column<long>(type: "bigint", nullable: false),
                storage_key = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                revision = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                uploaded_by_id = table.Column<Guid>(type: "uuid", nullable: false),
                uploaded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_task_attachments", x => x.id);
                table.CheckConstraint("ck_task_attachments_size_bytes_non_negative", "size_bytes >= 0");
                table.ForeignKey(
                    name: "FK_task_attachments_tasks_task_id",
                    column: x => x.task_id,
                    principalTable: "tasks",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_task_attachments_users_uploaded_by_id",
                    column: x => x.uploaded_by_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "task_comments",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                task_id = table.Column<Guid>(type: "uuid", nullable: false),
                author_id = table.Column<Guid>(type: "uuid", nullable: false),
                body = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_task_comments", x => x.id);
                table.CheckConstraint("ck_task_comments_body_not_empty", "length(trim(body)) >= 1");
                table.ForeignKey(
                    name: "FK_task_comments_tasks_task_id",
                    column: x => x.task_id,
                    principalTable: "tasks",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_task_comments_users_author_id",
                    column: x => x.author_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ux_users_email",
            table: "users",
            column: "email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_projects_created_by_id",
            table: "projects",
            column: "created_by_id");

        migrationBuilder.CreateIndex(
            name: "ix_projects_status",
            table: "projects",
            column: "status");

        migrationBuilder.CreateIndex(
            name: "ux_projects_code",
            table: "projects",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_project_members_user_id",
            table: "project_members",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_tasks_assignee_id",
            table: "tasks",
            column: "assignee_id");

        migrationBuilder.CreateIndex(
            name: "IX_tasks_created_by_id",
            table: "tasks",
            column: "created_by_id");

        migrationBuilder.CreateIndex(
            name: "ix_tasks_deadline",
            table: "tasks",
            column: "deadline");

        migrationBuilder.CreateIndex(
            name: "ix_tasks_project_id_status",
            table: "tasks",
            columns: new[] { "project_id", "status" });

        migrationBuilder.CreateIndex(
            name: "ix_task_attachments_task_id",
            table: "task_attachments",
            column: "task_id");

        migrationBuilder.CreateIndex(
            name: "IX_task_attachments_uploaded_by_id",
            table: "task_attachments",
            column: "uploaded_by_id");

        migrationBuilder.CreateIndex(
            name: "ux_task_attachments_storage_key",
            table: "task_attachments",
            column: "storage_key",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_task_comments_author_id",
            table: "task_comments",
            column: "author_id");

        migrationBuilder.CreateIndex(
            name: "ix_task_comments_task_id_created_at",
            table: "task_comments",
            columns: new[] { "task_id", "created_at" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "project_members");
        migrationBuilder.DropTable(name: "task_attachments");
        migrationBuilder.DropTable(name: "task_comments");
        migrationBuilder.DropTable(name: "tasks");
        migrationBuilder.DropTable(name: "projects");
        migrationBuilder.DropTable(name: "users");
    }
}
