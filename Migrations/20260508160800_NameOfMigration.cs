using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CreatingCenterApp.Migrations
{
    /// <inheritdoc />
    public partial class NameOfMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Clubs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Name", "Schedule" },
                values: new object[] { "Рисование на шёлке, создание авторских шёлковых элементов одежды", "Батик", "Понедельник 18:00" });

            migrationBuilder.UpdateData(
                table: "Clubs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Name", "Schedule" },
                values: new object[] { "Создание свечей из соевого воска", "Свечеварение", "Среда 19:00" });

            migrationBuilder.UpdateData(
                table: "Clubs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Name", "Schedule" },
                values: new object[] { "Рисование на стекле, превращение однотонной посуды в индивидуальную и неповторимую", "Витраж", "Пятница 17:00" });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "Name", "Phone" },
                values: new object[] { "evdesha@email.ru", "Евдокия", "+79153969971" });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "Name", "Phone" },
                values: new object[] { "ksyuta@email.ru", "Ксения", "+79778855246" });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ClubId", "Email", "Name", "Phone" },
                values: new object[] { 3, "vanya@email.ru", "Иван", "+79036193506" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Clubs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Name", "Schedule" },
                values: new object[] { "Акварель, масло", "Рисование", "Пн 18:00" });

            migrationBuilder.UpdateData(
                table: "Clubs",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Name", "Schedule" },
                values: new object[] { "Современные направления", "Танцы", "Ср 19:00" });

            migrationBuilder.UpdateData(
                table: "Clubs",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Name", "Schedule" },
                values: new object[] { "Обучение с нуля", "Гитара", "Пт 17:00" });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "Name", "Phone" },
                values: new object[] { "anna@test.ru", "Анна", "+79001112233" });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "Name", "Phone" },
                values: new object[] { "ivan@test.ru", "Иван", "+79004445566" });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ClubId", "Email", "Name", "Phone" },
                values: new object[] { 1, "maria@test.ru", "Мария", "+79007778899" });
        }
    }
}
