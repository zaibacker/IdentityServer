using Microsoft.EntityFrameworkCore.Migrations;

namespace TMSIdentityServer.DataAccess.Migrations
{
    public partial class AddingPokePayUserId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PokePayUserId",
                table: "AspNetUsers",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PokePayUserId",
                table: "AspNetUsers");
        }
    }
}
