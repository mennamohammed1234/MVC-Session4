using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication2.Migrations
{
    /// <inheritdoc />
    public partial class modefiyEmailConctrain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "formEmail1",
                table: "Trainer");

            migrationBuilder.DropCheckConstraint(
                name: "formEmail",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "formEmail1",
                table: "Trainer",
                sql: "Email like '_%@_%._%' ");

            migrationBuilder.AddCheckConstraint(
                name: "formEmail",
                table: "Members",
                sql: "Email like '_%@_%._%' ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "formEmail1",
                table: "Trainer");

            migrationBuilder.DropCheckConstraint(
                name: "formEmail",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "formEmail1",
                table: "Trainer",
                sql: "Email like '_%@_._%' ");

            migrationBuilder.AddCheckConstraint(
                name: "formEmail",
                table: "Members",
                sql: "Email like '_%@_._%' ");
        }
    }
}
