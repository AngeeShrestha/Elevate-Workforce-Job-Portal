using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortal.Migrations
{
    /// <inheritdoc />
    public partial class inheritcommon : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "JobDescription",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "JobDescription",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedBy",
                table: "JobDescription",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedDate",
                table: "JobDescription",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "JobDescription",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "JobDescription",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "JobDescription",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "JobDescription");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "JobDescription");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                table: "JobDescription");

            migrationBuilder.DropColumn(
                name: "DeletedDate",
                table: "JobDescription");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "JobDescription");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "JobDescription");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "JobDescription");
        }
    }
}
