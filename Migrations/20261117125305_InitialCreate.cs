using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace SistemInformasiRestoran.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Kategori",
                columns: table => new
                {
                    IdKategori = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    NamaKategori = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategori", x => x.IdKategori);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Meja",
                columns: table => new
                {
                    IdMeja = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    NomorMeja = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    StatusMeja = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    JumlahKursi = table.Column<int>(type: "int", nullable: false),
                    MulaiDigunakan = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meja", x => x.IdMeja);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    IdUser = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    NamaUser = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    Role = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.IdUser);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Menu",
                columns: table => new
                {
                    IdMenu = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdKategori = table.Column<int>(type: "int", nullable: false),
                    NamaMenu = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Harga = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Stok = table.Column<int>(type: "int", nullable: false),
                    StatusTersedia = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Gambar = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Menu", x => x.IdMenu);
                    table.ForeignKey(
                        name: "FK_Menu_Kategori_IdKategori",
                        column: x => x.IdKategori,
                        principalTable: "Kategori",
                        principalColumn: "IdKategori",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Pesanan",
                columns: table => new
                {
                    IdPesanan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdMeja = table.Column<int>(type: "int", nullable: false),
                    IdUser = table.Column<int>(type: "int", nullable: false),
                    TanggalPesanan = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    StatusPesanan = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(12,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pesanan", x => x.IdPesanan);
                    table.ForeignKey(
                        name: "FK_Pesanan_Meja_IdMeja",
                        column: x => x.IdMeja,
                        principalTable: "Meja",
                        principalColumn: "IdMeja",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Pesanan_User_IdUser",
                        column: x => x.IdUser,
                        principalTable: "User",
                        principalColumn: "IdUser",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ReservasiStok",
                columns: table => new
                {
                    IdReservasi = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdMeja = table.Column<int>(type: "int", nullable: false),
                    IdMenu = table.Column<int>(type: "int", nullable: false),
                    SessionId = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Jumlah = table.Column<int>(type: "int", nullable: false),
                    WaktuReservasi = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    WaktuKedaluwarsa = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservasiStok", x => x.IdReservasi);
                    table.ForeignKey(
                        name: "FK_ReservasiStok_Meja_IdMeja",
                        column: x => x.IdMeja,
                        principalTable: "Meja",
                        principalColumn: "IdMeja",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReservasiStok_Menu_IdMenu",
                        column: x => x.IdMenu,
                        principalTable: "Menu",
                        principalColumn: "IdMenu",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "DetailPesanan",
                columns: table => new
                {
                    IdDetailPesanan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdPesanan = table.Column<int>(type: "int", nullable: false),
                    IdMenu = table.Column<int>(type: "int", nullable: false),
                    Jumlah = table.Column<int>(type: "int", nullable: false),
                    HargaSatuan = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(12,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetailPesanan", x => x.IdDetailPesanan);
                    table.ForeignKey(
                        name: "FK_DetailPesanan_Menu_IdMenu",
                        column: x => x.IdMenu,
                        principalTable: "Menu",
                        principalColumn: "IdMenu",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DetailPesanan_Pesanan_IdPesanan",
                        column: x => x.IdPesanan,
                        principalTable: "Pesanan",
                        principalColumn: "IdPesanan",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Pembayaran",
                columns: table => new
                {
                    IdPembayaran = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    IdPesanan = table.Column<int>(type: "int", nullable: false),
                    TanggalPembayaran = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    MetodePembayaran = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    TotalBayar = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    UangDiterima = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Kembalian = table.Column<decimal>(type: "decimal(12,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pembayaran", x => x.IdPembayaran);
                    table.ForeignKey(
                        name: "FK_Pembayaran_Pesanan_IdPesanan",
                        column: x => x.IdPesanan,
                        principalTable: "Pesanan",
                        principalColumn: "IdPesanan",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_DetailPesanan_IdMenu",
                table: "DetailPesanan",
                column: "IdMenu");

            migrationBuilder.CreateIndex(
                name: "IX_DetailPesanan_IdPesanan",
                table: "DetailPesanan",
                column: "IdPesanan");

            migrationBuilder.CreateIndex(
                name: "IX_Menu_IdKategori",
                table: "Menu",
                column: "IdKategori");

            migrationBuilder.CreateIndex(
                name: "IX_Pembayaran_IdPesanan",
                table: "Pembayaran",
                column: "IdPesanan");

            migrationBuilder.CreateIndex(
                name: "IX_Pesanan_IdMeja",
                table: "Pesanan",
                column: "IdMeja");

            migrationBuilder.CreateIndex(
                name: "IX_Pesanan_IdUser",
                table: "Pesanan",
                column: "IdUser");

            migrationBuilder.CreateIndex(
                name: "IX_ReservasiStok_IdMeja",
                table: "ReservasiStok",
                column: "IdMeja");

            migrationBuilder.CreateIndex(
                name: "IX_ReservasiStok_IdMenu",
                table: "ReservasiStok",
                column: "IdMenu");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetailPesanan");

            migrationBuilder.DropTable(
                name: "Pembayaran");

            migrationBuilder.DropTable(
                name: "ReservasiStok");

            migrationBuilder.DropTable(
                name: "Pesanan");

            migrationBuilder.DropTable(
                name: "Menu");

            migrationBuilder.DropTable(
                name: "Meja");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "Kategori");
        }
    }
}
