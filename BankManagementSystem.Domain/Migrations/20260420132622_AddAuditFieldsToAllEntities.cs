using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankManagementSystem.Domain.Migrations
{
    /// <inheritdoc />
    public partial class _20260420132622_AddAuditFieldsToAllEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Bank",
                table: "Transactions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Bank",
                table: "Transactions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                schema: "Bank",
                table: "Transactions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Bank",
                table: "Transactions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Bank",
                table: "Transactions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Bank",
                table: "Managers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Bank",
                table: "Managers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                schema: "Bank",
                table: "Managers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Bank",
                table: "Managers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Bank",
                table: "Managers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Bank",
                table: "Customers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Bank",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                schema: "Bank",
                table: "Customers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Bank",
                table: "Customers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Bank",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Bank",
                table: "CustomerAccounts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Bank",
                table: "CustomerAccounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                schema: "Bank",
                table: "CustomerAccounts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Bank",
                table: "CustomerAccounts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Bank",
                table: "CustomerAccounts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Bank",
                table: "Branches",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Bank",
                table: "Branches",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                schema: "Bank",
                table: "Branches",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Bank",
                table: "Branches",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Bank",
                table: "Branches",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Bank",
                table: "Accounts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Bank",
                table: "Accounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                schema: "Bank",
                table: "Accounts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Bank",
                table: "Accounts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Bank",
                table: "Accounts",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Bank",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Bank",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                schema: "Bank",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Bank",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Bank",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Bank",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Bank",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                schema: "Bank",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Bank",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Bank",
                table: "Managers");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Bank",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Bank",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                schema: "Bank",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Bank",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Bank",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Bank",
                table: "CustomerAccounts");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Bank",
                table: "CustomerAccounts");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                schema: "Bank",
                table: "CustomerAccounts");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Bank",
                table: "CustomerAccounts");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Bank",
                table: "CustomerAccounts");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Bank",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Bank",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                schema: "Bank",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Bank",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Bank",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Bank",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Bank",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                schema: "Bank",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Bank",
                table: "Accounts");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Bank",
                table: "Accounts");
        }
    }
}
