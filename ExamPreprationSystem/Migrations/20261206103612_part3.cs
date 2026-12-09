using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExamPreprationSystem.Migrations;

/// <inheritdoc />
public partial class _20261206103612_part3 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "QuestionSet",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Option1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Option2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Option3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Option4 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                RightOption = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_QuestionSet", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "QuestionSet");
    }
}
