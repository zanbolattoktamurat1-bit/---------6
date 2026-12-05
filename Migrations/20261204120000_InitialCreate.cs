using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using тапсырма_6.Data;

#nullable disable

namespace тапсырма_6.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261204120000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Students",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                FirstName = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                LastName = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                Specialty = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                ProfileImagePath = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_Students", student => student.Id));

        migrationBuilder.CreateIndex(
            name: "IX_Students_Email",
            table: "Students",
            column: "Email",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Students");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.34");
        modelBuilder.Entity("тапсырма_6.Models.Student", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);
            entity.Property<string>("Email").IsRequired().HasMaxLength(120).HasColumnType("TEXT");
            entity.Property<string>("FirstName").IsRequired().HasMaxLength(60).HasColumnType("TEXT");
            entity.Property<string>("LastName").IsRequired().HasMaxLength(60).HasColumnType("TEXT");
            entity.Property<string>("PhoneNumber").IsRequired().HasMaxLength(30).HasColumnType("TEXT");
            entity.Property<string>("ProfileImagePath").HasMaxLength(200).HasColumnType("TEXT");
            entity.Property<string>("Specialty").IsRequired().HasMaxLength(100).HasColumnType("TEXT");
            entity.HasKey("Id");
            entity.HasIndex("Email").IsUnique();
            entity.ToTable("Students");
        });
    }
}
