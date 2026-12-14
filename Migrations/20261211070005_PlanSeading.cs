using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagmentMVC02.Migrations;

/// <inheritdoc />
public partial class _20261211070005_PlanSeading : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Members",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Photo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Address_BuildingNumber = table.Column<int>(type: "int", nullable: false),
                Address_City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Address_Street = table.Column<string>(type: "nvarchar(max)", nullable: false),
                JoinDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Name = table.Column<string>(type: "varchar(50)", nullable: false),
                Email = table.Column<string>(type: "varchar(100)", nullable: false),
                Phone = table.Column<string>(type: "varchar(11)", nullable: false),
                DOB = table.Column<DateOnly>(type: "date", nullable: false),
                Gender = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Members", x => x.Id);
                table.CheckConstraint("Human_EmailFormate", "Email LIKE '_%@_%.com'");
                table.CheckConstraint("Human_PhoneFormate", "LEN(Phone) = 11 AND (Phone LIKE '011%' or Phone LIKE '010%' or Phone LIKE '012%' or Phone LIKE '015%' )");
            });

        migrationBuilder.CreateTable(
            name: "Plans",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DurationDays = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Plans", x => x.Id);
                table.CheckConstraint("CK_Plans_DurationDays", "[DurationDays] BETWEEN 1 AND 365");
            });

        migrationBuilder.CreateTable(
            name: "Trainers",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Special = table.Column<int>(type: "int", nullable: false),
                Address_BuildingNumber = table.Column<int>(type: "int", nullable: false),
                Address_City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Address_Street = table.Column<string>(type: "nvarchar(max)", nullable: false),
                HireDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Name = table.Column<string>(type: "varchar(50)", nullable: false),
                Email = table.Column<string>(type: "varchar(100)", nullable: false),
                Phone = table.Column<string>(type: "varchar(11)", nullable: false),
                DOB = table.Column<DateOnly>(type: "date", nullable: false),
                Gender = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Trainers", x => x.Id);
                table.CheckConstraint("Human_EmailFormate1", "Email LIKE '_%@_%.com'");
                table.CheckConstraint("Human_PhoneFormate1", "LEN(Phone) = 11 AND (Phone LIKE '011%' or Phone LIKE '010%' or Phone LIKE '012%' or Phone LIKE '015%' )");
            });

        migrationBuilder.CreateTable(
            name: "MemberShips",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MemberId = table.Column<int>(type: "int", nullable: false),
                PlanId = table.Column<int>(type: "int", nullable: false),
                StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MemberShips", x => x.Id);
                table.ForeignKey(
                    name: "FK_MemberShips_Members_MemberId",
                    column: x => x.MemberId,
                    principalTable: "Members",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_MemberShips_Plans_PlanId",
                    column: x => x.PlanId,
                    principalTable: "Plans",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Sessions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Capacity = table.Column<int>(type: "int", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                TrainerId = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Sessions", x => x.Id);
                table.CheckConstraint("Session_Capacity", "Capacity Between 1 And 25");
                table.CheckConstraint("Session_EndDateAfterStart", "EndDate > StartDate");
                table.ForeignKey(
                    name: "FK_Sessions_Trainers_TrainerId",
                    column: x => x.TrainerId,
                    principalTable: "Trainers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_MemberShips_MemberId",
            table: "MemberShips",
            column: "MemberId");

        migrationBuilder.CreateIndex(
            name: "IX_MemberShips_PlanId",
            table: "MemberShips",
            column: "PlanId");

        migrationBuilder.CreateIndex(
            name: "IX_Sessions_TrainerId",
            table: "Sessions",
            column: "TrainerId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "MemberShips");

        migrationBuilder.DropTable(
            name: "Sessions");

        migrationBuilder.DropTable(
            name: "Members");

        migrationBuilder.DropTable(
            name: "Plans");

        migrationBuilder.DropTable(
            name: "Trainers");
    }
}
