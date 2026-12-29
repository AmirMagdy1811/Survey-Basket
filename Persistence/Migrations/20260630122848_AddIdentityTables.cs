using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SurveyBasket.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentityTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "019f142e-078e-79ea-bec8-46633307b67a");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "019f142e-078e-79ea-bec8-4661a79cdfe0", "019f142e-078e-79ea-bec8-465f46446663" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "019f142e-078e-79ea-bec8-465f46446663");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 1,
                column: "RoleId",
                value: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 2,
                column: "RoleId",
                value: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 3,
                column: "RoleId",
                value: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 4,
                column: "RoleId",
                value: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 5,
                column: "RoleId",
                value: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 6,
                column: "RoleId",
                value: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 7,
                column: "RoleId",
                value: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 8,
                column: "RoleId",
                value: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 9,
                column: "RoleId",
                value: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 10,
                column: "RoleId",
                value: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 11,
                column: "RoleId",
                value: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 12,
                column: "RoleId",
                value: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 13,
                column: "RoleId",
                value: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 14,
                column: "RoleId",
                value: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "5480438B-2DD3-4F3F-8C65-E42265D506D9", "F77F7A0E-5689-4AB0-9244-9CE798DB7F55", true, false, "Member", "MEMBER" },
                    { "6373A676-92E4-4A74-9DCB-93BE35813A40", "0431D4B0-C1C5-4D64-B625-73D54B120635", false, false, "Admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "2FEC980A-9C17-46B2-B460-B9774C88F1B7", 0, "B7F829AB-4932-4FEE-A1C1-FCCCF22E42C9", "admin@Survey-Basket.com", true, "Survey Basket", "Admin", false, null, "ADMIN@SURVEY-BASKET.COM", "ADMIN@SURVEY-BASKET.COM", "AQAAAAIAAYagAAAAEJ0k6elpGAuXLR3TJ0U0m8IAQ3V2qwTnss+UeB7a4S1RnbA91KmhyYDIjESF+Ywctg==", null, false, "55BF92C9EF0249CDA210D85D1A851BC9", false, "admin@Survey-Basket.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "6373A676-92E4-4A74-9DCB-93BE35813A40", "2FEC980A-9C17-46B2-B460-B9774C88F1B7" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5480438B-2DD3-4F3F-8C65-E42265D506D9");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "6373A676-92E4-4A74-9DCB-93BE35813A40", "2FEC980A-9C17-46B2-B460-B9774C88F1B7" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6373A676-92E4-4A74-9DCB-93BE35813A40");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "2FEC980A-9C17-46B2-B460-B9774C88F1B7");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 1,
                column: "RoleId",
                value: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 2,
                column: "RoleId",
                value: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 3,
                column: "RoleId",
                value: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 4,
                column: "RoleId",
                value: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 5,
                column: "RoleId",
                value: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 6,
                column: "RoleId",
                value: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 7,
                column: "RoleId",
                value: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 8,
                column: "RoleId",
                value: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 9,
                column: "RoleId",
                value: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 10,
                column: "RoleId",
                value: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 11,
                column: "RoleId",
                value: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 12,
                column: "RoleId",
                value: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 13,
                column: "RoleId",
                value: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.UpdateData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 14,
                column: "RoleId",
                value: "019f142e-078e-79ea-bec8-4661a79cdfe0");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "019f142e-078e-79ea-bec8-4661a79cdfe0", "019f142e-078e-79ea-bec8-46620a7deb86", false, false, "Admin", "ADMIN" },
                    { "019f142e-078e-79ea-bec8-46633307b67a", "019f142e-078e-79ea-bec8-46641aac6ab9", true, false, "Member", "MEMBER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "019f142e-078e-79ea-bec8-465f46446663", 0, "019f142e-078e-79ea-bec8-4660e52e922c", "admin@Survey-Basket.com", true, "Survey Basket", "Admin", false, null, "ADMIN@SURVEY-BASKET.COM", "ADMIN@SURVEY-BASKET.COM", "AQAAAAIAAYagAAAAECVmji4rgTsYIJx6HN3kP3r0VgQj3dYuQ+zyI3PsXzkkWOV+I5CS4xv/ZjqBwmvHqg==", null, false, "1A4126111C55480E9E2C7204DCCA87FE", false, "admin@Survey-Basket.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "019f142e-078e-79ea-bec8-4661a79cdfe0", "019f142e-078e-79ea-bec8-465f46446663" });
        }
    }
}
