using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace XXXYYYZZZ.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedIdentityData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAtUtc", "Description", "ModifiedAtUtc", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Utc), "Kann Benutzer verwalten, Rollen vergeben und Systemeinstellungen pflegen.", null, "Admin" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Utc), "Kann fachliche Daten verwalten und Berichte einsehen.", null, "Manager" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Utc), "Kann eigene Daten sehen und normale Fachfunktionen verwenden.", null, "User" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAtUtc", "DisplayName", "Email", "IsActive", "ModifiedAtUtc", "PasswordHash", "Status", "UserName" },
                values: new object[] { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Utc), "Stefan Meyer", "stefan@meyer-luenen.de", true, null, "PBKDF2$SHA256$100000$s0p3xJY9m4l2nQ6b8vW1cA==$Vpc0hQibjwldNuFFVtqc7N05+kAAl2HaPCZQAOXYB+c=", 1, "stefan@meyer-luenen.de" });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "Id", "CreatedAtUtc", "ModifiedAtUtc", "RoleId", "UserId" },
                values: new object[] { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2026, 3, 27, 0, 0, 0, 0, DateTimeKind.Utc), null, new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"));
        }
    }
}
