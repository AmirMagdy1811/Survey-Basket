using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SurveyBasket.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class seedroleclaims : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[,]
                {
                    { 1, "permission", "polls:read", "6373A676-92E4-4A74-9DCB-93BE35813A40" },
                    { 2, "permission", "polls:add", "6373A676-92E4-4A74-9DCB-93BE35813A40" },
                    { 3, "permission", "polls:update", "6373A676-92E4-4A74-9DCB-93BE35813A40" },
                    { 4, "permission", "polls:delete", "6373A676-92E4-4A74-9DCB-93BE35813A40"},
                    { 5, "permission", "questions:read", "6373A676-92E4-4A74-9DCB-93BE35813A40" },
                    { 6, "permission", "questions:add", "6373A676-92E4-4A74-9DCB-93BE35813A40" },
                    { 7, "permission", "questions:update", "6373A676-92E4-4A74-9DCB-93BE35813A40" },
                    { 8, "permission", "users:read", "6373A676-92E4-4A74-9DCB-93BE35813A40" },
                    { 9, "permission", "users:add", "6373A676-92E4-4A74-9DCB-93BE35813A40" },
                    { 10, "permission", "users:update", "6373A676-92E4-4A74-9DCB-93BE35813A40" },
                    { 11, "permission", "roles:read", "6373A676-92E4-4A74-9DCB-93BE35813A40" },
                    { 12, "permission", "roles:add", "6373A676-92E4-4A74-9DCB-93BE35813A40"},
                    { 13, "permission", "roles:update", "6373A676-92E4-4A74-9DCB-93BE35813A40" },
                    { 14, "permission", "results:read", "6373A676-92E4-4A74-9DCB-93BE35813A40" }
                });

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
