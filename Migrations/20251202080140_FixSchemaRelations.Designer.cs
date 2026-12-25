using System;
using InventoryProduction.DbContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace InventoryProduction.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20251202080140_FixSchemaRelations")]
    partial class FixSchemaRelations
    {

        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "9.0.11")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("InventoryProduction.Models.Component", b =>
                {
                    b.Property<int>("ComponentID")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ComponentID"));

                    b.Property<string>("ComponentName")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("ComponentID");

                    b.ToTable("Components");
                });

            modelBuilder.Entity("InventoryProduction.Models.ComponentMPN", b =>
                {
                    b.Property<int>("MPNID")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("MPNID"));

                    b.Property<int>("ComponentID")
                        .HasColumnType("int");

                    b.Property<string>("MPN")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("ManufacturerCode")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Supplier")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("MPNID");

                    b.HasIndex("ComponentID", "ManufacturerCode")
                        .IsUnique();

                    b.ToTable("ComponentMPNs");
                });

            modelBuilder.Entity("InventoryProduction.Models.ComponentMPNLocation", b =>
                {
                    b.Property<int>("ComponentMPNLocationID")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ComponentMPNLocationID"));

                    b.Property<int>("MPNID")
                        .HasColumnType("int");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int>("RackID")
                        .HasColumnType("int");

                    b.HasKey("ComponentMPNLocationID");

                    b.HasIndex("RackID");

                    b.HasIndex("MPNID", "RackID")
                        .IsUnique();

                    b.ToTable("ComponentMPNLocation", (string)null);
                });

            modelBuilder.Entity("InventoryProduction.Models.Project", b =>
                {
                    b.Property<int>("ProjectID")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ProjectID"));

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");

                    b.Property<string>("ProjectModel")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.HasKey("ProjectID");

                    b.ToTable("Projects");
                });

            modelBuilder.Entity("InventoryProduction.Models.ProjectComponent", b =>
                {
                    b.Property<int>("ProjectComponentID")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ProjectComponentID"));

                    b.Property<int>("ComponentID")
                        .HasColumnType("int");

                    b.Property<int>("MinimumQty")
                        .HasColumnType("int");

                    b.Property<int>("ProjectID")
                        .HasColumnType("int");

                    b.HasKey("ProjectComponentID");

                    b.HasIndex("ComponentID");

                    b.HasIndex("ProjectID", "ComponentID")
                        .IsUnique();

                    b.ToTable("ProjectComponent", (string)null);
                });

            modelBuilder.Entity("InventoryProduction.Models.Rack", b =>
                {
                    b.Property<int>("RackID")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("RackID"));

                    b.Property<string>("Line")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("RackNumber")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("SlotNumber")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("RackID");

                    b.ToTable("Racks");
                });

            modelBuilder.Entity("InventoryProduction.Models.Transaction", b =>
                {
                    b.Property<int>("TransactionID")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("TransactionID"));

                    b.Property<int?>("ComponentID")
                        .HasColumnType("int");

                    b.Property<int>("MPNID")
                        .HasColumnType("int");

                    b.Property<int?>("ProjectID")
                        .HasColumnType("int");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int>("RackID")
                        .HasColumnType("int");

                    b.Property<DateTime>("TransactionDate")
                        .HasColumnType("datetime2");

                    b.Property<string>("TransactionType")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("nvarchar(10)");

                    b.Property<int>("UserID")
                        .HasColumnType("int");

                    b.HasKey("TransactionID");

                    b.HasIndex("ComponentID");

                    b.HasIndex("MPNID");

                    b.HasIndex("ProjectID");

                    b.HasIndex("RackID");

                    b.HasIndex("UserID");

                    b.ToTable("Transactions");
                });

            modelBuilder.Entity("InventoryProduction.Models.User", b =>
                {
                    b.Property<int>("UserID")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("UserID"));

                    b.Property<string>("EmployeeBadgeNumber")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("FullName")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");

                    b.Property<bool>("IsAdmin")
                        .HasColumnType("bit");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(255)
                        .HasColumnType("nvarchar(255)");

                    b.HasKey("UserID");

                    b.HasIndex("EmployeeBadgeNumber")
                        .IsUnique();

                    b.ToTable("Users");
                });

            modelBuilder.Entity("InventoryProduction.Models.ComponentMPN", b =>
                {
                    b.HasOne("InventoryProduction.Models.Component", "Component")
                        .WithMany("ComponentMPNs")
                        .HasForeignKey("ComponentID")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Component");
                });

            modelBuilder.Entity("InventoryProduction.Models.ComponentMPNLocation", b =>
                {
                    b.HasOne("InventoryProduction.Models.ComponentMPN", "ComponentMPN")
                        .WithMany("Locations")
                        .HasForeignKey("MPNID")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("InventoryProduction.Models.Rack", "Rack")
                        .WithMany("ComponentMPNLocations")
                        .HasForeignKey("RackID")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ComponentMPN");

                    b.Navigation("Rack");
                });

            modelBuilder.Entity("InventoryProduction.Models.ProjectComponent", b =>
                {
                    b.HasOne("InventoryProduction.Models.Component", "Component")
                        .WithMany("ProjectComponents")
                        .HasForeignKey("ComponentID")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("InventoryProduction.Models.Project", "Project")
                        .WithMany("ProjectComponents")
                        .HasForeignKey("ProjectID")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Component");

                    b.Navigation("Project");
                });

            modelBuilder.Entity("InventoryProduction.Models.Transaction", b =>
                {
                    b.HasOne("InventoryProduction.Models.Component", null)
                        .WithMany("Transactions")
                        .HasForeignKey("ComponentID");

                    b.HasOne("InventoryProduction.Models.ComponentMPN", "ComponentMPN")
                        .WithMany()
                        .HasForeignKey("MPNID")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("InventoryProduction.Models.Project", "Project")
                        .WithMany("Transactions")
                        .HasForeignKey("ProjectID");

                    b.HasOne("InventoryProduction.Models.Rack", "Rack")
                        .WithMany()
                        .HasForeignKey("RackID")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.HasOne("InventoryProduction.Models.User", "User")
                        .WithMany("Transactions")
                        .HasForeignKey("UserID")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("ComponentMPN");

                    b.Navigation("Project");

                    b.Navigation("Rack");

                    b.Navigation("User");
                });

            modelBuilder.Entity("InventoryProduction.Models.Component", b =>
                {
                    b.Navigation("ComponentMPNs");

                    b.Navigation("ProjectComponents");

                    b.Navigation("Transactions");
                });

            modelBuilder.Entity("InventoryProduction.Models.ComponentMPN", b =>
                {
                    b.Navigation("Locations");
                });

            modelBuilder.Entity("InventoryProduction.Models.Project", b =>
                {
                    b.Navigation("ProjectComponents");

                    b.Navigation("Transactions");
                });

            modelBuilder.Entity("InventoryProduction.Models.Rack", b =>
                {
                    b.Navigation("ComponentMPNLocations");
                });

            modelBuilder.Entity("InventoryProduction.Models.User", b =>
                {
                    b.Navigation("Transactions");
                });
#pragma warning restore 612, 618
        }
    }
}
