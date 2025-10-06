using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace memberworksAPI.Migrations
{
    /// <inheritdoc />
    public partial class RenameTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonPrograms_People_PersonId",
                table: "PersonPrograms");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonPrograms_Programs_ProgramId",
                table: "PersonPrograms");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonRoles_People_PersonId",
                table: "PersonRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonRoles_Roles_RoleId",
                table: "PersonRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Roles",
                table: "Roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Programs",
                table: "Programs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PersonRoles",
                table: "PersonRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PersonPrograms",
                table: "PersonPrograms");

            migrationBuilder.DropPrimaryKey(
                name: "PK_People",
                table: "People");

            migrationBuilder.RenameTable(
                name: "Roles",
                newName: "role");

            migrationBuilder.RenameTable(
                name: "Programs",
                newName: "program");

            migrationBuilder.RenameTable(
                name: "PersonRoles",
                newName: "person_role");

            migrationBuilder.RenameTable(
                name: "PersonPrograms",
                newName: "person_program");

            migrationBuilder.RenameTable(
                name: "People",
                newName: "person");

            migrationBuilder.RenameIndex(
                name: "IX_PersonRoles_RoleId",
                table: "person_role",
                newName: "IX_person_role_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_PersonRoles_PersonId_RoleId",
                table: "person_role",
                newName: "IX_person_role_PersonId_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_PersonPrograms_ProgramId",
                table: "person_program",
                newName: "IX_person_program_ProgramId");

            migrationBuilder.RenameIndex(
                name: "IX_PersonPrograms_PersonId_ProgramId",
                table: "person_program",
                newName: "IX_person_program_PersonId_ProgramId");

            migrationBuilder.RenameIndex(
                name: "IX_People_email",
                table: "person",
                newName: "IX_person_email");

            migrationBuilder.AddPrimaryKey(
                name: "PK_role",
                table: "role",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_program",
                table: "program",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_person_role",
                table: "person_role",
                columns: new[] { "PersonId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_person_program",
                table: "person_program",
                columns: new[] { "PersonId", "ProgramId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_person",
                table: "person",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_person_program_person_PersonId",
                table: "person_program",
                column: "PersonId",
                principalTable: "person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_person_program_program_ProgramId",
                table: "person_program",
                column: "ProgramId",
                principalTable: "program",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_person_role_person_PersonId",
                table: "person_role",
                column: "PersonId",
                principalTable: "person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_person_role_role_RoleId",
                table: "person_role",
                column: "RoleId",
                principalTable: "role",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_person_program_person_PersonId",
                table: "person_program");

            migrationBuilder.DropForeignKey(
                name: "FK_person_program_program_ProgramId",
                table: "person_program");

            migrationBuilder.DropForeignKey(
                name: "FK_person_role_person_PersonId",
                table: "person_role");

            migrationBuilder.DropForeignKey(
                name: "FK_person_role_role_RoleId",
                table: "person_role");

            migrationBuilder.DropPrimaryKey(
                name: "PK_role",
                table: "role");

            migrationBuilder.DropPrimaryKey(
                name: "PK_program",
                table: "program");

            migrationBuilder.DropPrimaryKey(
                name: "PK_person_role",
                table: "person_role");

            migrationBuilder.DropPrimaryKey(
                name: "PK_person_program",
                table: "person_program");

            migrationBuilder.DropPrimaryKey(
                name: "PK_person",
                table: "person");

            migrationBuilder.RenameTable(
                name: "role",
                newName: "Roles");

            migrationBuilder.RenameTable(
                name: "program",
                newName: "Programs");

            migrationBuilder.RenameTable(
                name: "person_role",
                newName: "PersonRoles");

            migrationBuilder.RenameTable(
                name: "person_program",
                newName: "PersonPrograms");

            migrationBuilder.RenameTable(
                name: "person",
                newName: "People");

            migrationBuilder.RenameIndex(
                name: "IX_person_role_RoleId",
                table: "PersonRoles",
                newName: "IX_PersonRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_person_role_PersonId_RoleId",
                table: "PersonRoles",
                newName: "IX_PersonRoles_PersonId_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_person_program_ProgramId",
                table: "PersonPrograms",
                newName: "IX_PersonPrograms_ProgramId");

            migrationBuilder.RenameIndex(
                name: "IX_person_program_PersonId_ProgramId",
                table: "PersonPrograms",
                newName: "IX_PersonPrograms_PersonId_ProgramId");

            migrationBuilder.RenameIndex(
                name: "IX_person_email",
                table: "People",
                newName: "IX_People_email");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Roles",
                table: "Roles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Programs",
                table: "Programs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PersonRoles",
                table: "PersonRoles",
                columns: new[] { "PersonId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_PersonPrograms",
                table: "PersonPrograms",
                columns: new[] { "PersonId", "ProgramId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_People",
                table: "People",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonPrograms_People_PersonId",
                table: "PersonPrograms",
                column: "PersonId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonPrograms_Programs_ProgramId",
                table: "PersonPrograms",
                column: "ProgramId",
                principalTable: "Programs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonRoles_People_PersonId",
                table: "PersonRoles",
                column: "PersonId",
                principalTable: "People",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonRoles_Roles_RoleId",
                table: "PersonRoles",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
