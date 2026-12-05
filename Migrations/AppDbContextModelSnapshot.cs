using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using тапсырма_6.Data;

#nullable disable

namespace тапсырма_6.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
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
