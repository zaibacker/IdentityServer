using Microsoft.EntityFrameworkCore.Migrations;

namespace TMSIdentityServer.DataAccess.Migrations
{
    public partial class UpdatingUserModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Gender",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "PostalCode",
                table: "AspNetUsers",
                nullable: true);

            migrationBuilder.Sql(@"CREATE PROCEDURE [dbo].[GetAllUsers]
                            AS
                            BEGIN
                                SELECT DISTINCT customer.Id
					                              ,customer.UserName
					                              ,customer.PhoneNumber
					                              ,customer.Email
                                                  ,customer.PostalCode
					                              ,customer.FirstName
                                                  ,customer.LastName
                                                  ,customer.IsEnable
					                             ,STUFF((SELECT ';' + Name 
							                              FROM [dbo].[AspNetRoles]
							                              left join(select RoleId, UserId
									                            from [dbo].AspNetUserRoles 
							                              ) as roleId on roleId.UserId = customer.Id
							                              WHERE Id = roleId
							                              FOR XML PATH('')), 1, 1, '') as UserRoles
					                              ,customer.RegistrationDate
			                                FROM [dbo].[AspNetUsers] as customer
						                            where customer.UserName not like 'Deleted%'

                            END");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PostalCode",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
