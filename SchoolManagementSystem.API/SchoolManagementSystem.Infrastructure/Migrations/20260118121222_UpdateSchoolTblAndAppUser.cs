using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSchoolTblAndAppUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Schools_AspNetUsers_CreatedById",
                table: "Schools");

            migrationBuilder.DropIndex(
                name: "IX_Schools_CreatedById",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Schools");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedDate",
                table: "Schools",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedById",
                table: "Schools",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "AprovedById",
                table: "Schools",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AprovedDate",
                table: "Schools",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "RefreshTokenExpireTime",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.CreateIndex(
                name: "IX_Schools_AprovedById",
                table: "Schools",
                column: "AprovedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Schools_AspNetUsers_AprovedById",
                table: "Schools",
                column: "AprovedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Schools_AspNetUsers_AprovedById",
                table: "Schools");

            migrationBuilder.DropIndex(
                name: "IX_Schools_AprovedById",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "AprovedById",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "AprovedDate",
                table: "Schools");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdatedDate",
                table: "Schools",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UpdatedById",
                table: "Schools",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "Schools",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<DateTime>(
                name: "RefreshTokenExpireTime",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Schools_CreatedById",
                table: "Schools",
                column: "CreatedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Schools_AspNetUsers_CreatedById",
                table: "Schools",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
