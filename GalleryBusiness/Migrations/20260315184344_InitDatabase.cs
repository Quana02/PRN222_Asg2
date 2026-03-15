using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GalleryBusiness.Migrations
{
    /// <inheritdoc />
    public partial class InitDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 16, 1, 43, 41, 489, DateTimeKind.Local).AddTicks(8703));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 16, 1, 43, 41, 489, DateTimeKind.Local).AddTicks(8705));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Password" },
                values: new object[] { new DateTime(2026, 3, 16, 1, 43, 41, 362, DateTimeKind.Local).AddTicks(5245), "$2a$11$t/fu0ujCo1CmnQ7O1gCGROB./N8/bBNqVRLCNWx41E6cdQBNNEOPu" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Password" },
                values: new object[] { new DateTime(2026, 3, 16, 1, 43, 41, 489, DateTimeKind.Local).AddTicks(7992), "$2a$11$gUWDFhpFgy2aCw9vCFi/U.CBYwJkb7/4wB1RQuuGBsAjSponQzz6." });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 15, 20, 17, 36, 256, DateTimeKind.Local).AddTicks(5358));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 15, 20, 17, 36, 256, DateTimeKind.Local).AddTicks(5362));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Password" },
                values: new object[] { new DateTime(2026, 3, 15, 20, 17, 36, 143, DateTimeKind.Local).AddTicks(8082), "$2a$11$TWPvxAWvTc4SeBqKdzS.3OFZiZ2lRltWJvln4cSKQo9HuvDyBtg6y" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Password" },
                values: new object[] { new DateTime(2026, 3, 15, 20, 17, 36, 256, DateTimeKind.Local).AddTicks(4620), "$2a$11$4Cbe2/sDzN3JKWJvjb8uDuIxlGDzo4anPHbC/8ATPOUrBlbrLLqEO" });
        }
    }
}
