using Microsoft.EntityFrameworkCore.Migrations;

namespace RestaurantApp.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bluda",
                columns: table => new
                {
                    КодБлюда = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    НазваниеБлюда = table.Column<string>(nullable: true),
                    ПереченьПродуктов = table.Column<string>(nullable: true),
                    НормаРасхода = table.Column<string>(nullable: true),
                    Стоимость = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bluda", x => x.КодБлюда);
                });

            migrationBuilder.CreateTable(
                name: "SostavZakaza",
                columns: table => new
                {
                    КодСоставаЗаказа = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    КодБлюда = table.Column<int>(nullable: false),
                    Количество = table.Column<int>(nullable: false),
                    КодЗаказа = table.Column<int>(nullable: false),
                    Цена = table.Column<decimal>(nullable: false),
                    Сумма = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SostavZakaza", x => x.КодСоставаЗаказа);
                });

            migrationBuilder.CreateTable(
                name: "Sotrudniki",
                columns: table => new
                {
                    КодСотрудника = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Фамилия = table.Column<string>(nullable: true),
                    Имя = table.Column<string>(nullable: true),
                    Отчество = table.Column<string>(nullable: true),
                    ДатаРождения = table.Column<string>(nullable: true),
                    Адрес = table.Column<string>(nullable: true),
                    Телефон = table.Column<string>(nullable: true),
                    Должность = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sotrudniki", x => x.КодСотрудника);
                });

            migrationBuilder.CreateTable(
                name: "Zakazy",
                columns: table => new
                {
                    КодЗаказа = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ДатаЗаказа = table.Column<string>(nullable: true),
                    КодОфицианта = table.Column<int>(nullable: false),
                    КодСотрудника = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zakazy", x => x.КодЗаказа);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bluda");

            migrationBuilder.DropTable(
                name: "SostavZakaza");

            migrationBuilder.DropTable(
                name: "Sotrudniki");

            migrationBuilder.DropTable(
                name: "Zakazy");
        }
    }
}
