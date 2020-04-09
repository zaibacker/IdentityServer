using Microsoft.EntityFrameworkCore.Migrations;

namespace TMSIdentityServer.DataAccess.Migrations.PostalAddressDb
{
    public partial class InitialPostalAddressMigration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PostalMailPrefecture",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrefectureCode = table.Column<int>(nullable: false),
                    PrefectureName = table.Column<string>(maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostalMailPrefecture", x => x.Id);
                    table.UniqueConstraint("AK_PostalMailPrefecture_PrefectureCode", x => x.PrefectureCode);
                });

            migrationBuilder.CreateTable(
                name: "PostalMailCity",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityCode = table.Column<int>(nullable: false),
                    CityName = table.Column<string>(maxLength: 100, nullable: false),
                    PrefectureCode = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostalMailCity", x => x.Id);
                    table.UniqueConstraint("AK_PostalMailCity_CityCode", x => x.CityCode);
                    table.ForeignKey(
                        name: "FK_PostalMailCity_PostalMailPrefecture_PrefectureCode",
                        column: x => x.PrefectureCode,
                        principalTable: "PostalMailPrefecture",
                        principalColumn: "PrefectureCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PostalMailTown",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PostalCode = table.Column<string>(nullable: false),
                    TownName = table.Column<string>(maxLength: 250, nullable: false),
                    Note = table.Column<string>(nullable: true),
                    CityCode = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostalMailTown", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PostalMailTown_PostalMailCity_CityCode",
                        column: x => x.CityCode,
                        principalTable: "PostalMailCity",
                        principalColumn: "CityCode",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PostalMailCity_PrefectureCode",
                table: "PostalMailCity",
                column: "PrefectureCode");

            migrationBuilder.CreateIndex(
                name: "IX_PostalMailCity_CityCode_CityName",
                table: "PostalMailCity",
                columns: new[] { "CityCode", "CityName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PostalMailPrefecture_PrefectureCode_PrefectureName",
                table: "PostalMailPrefecture",
                columns: new[] { "PrefectureCode", "PrefectureName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PostalMailTown_CityCode",
                table: "PostalMailTown",
                column: "CityCode");

            migrationBuilder.CreateIndex(
                name: "IX_PostalMailTown_PostalCode",
                table: "PostalMailTown",
                column: "PostalCode",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PostalMailTown");

            migrationBuilder.DropTable(
                name: "PostalMailCity");

            migrationBuilder.DropTable(
                name: "PostalMailPrefecture");
        }
    }
}
