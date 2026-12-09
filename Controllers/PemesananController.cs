
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemInformasiRestoran.Data;
using SistemInformasiRestoran.Models;
using SistemInformasiRestoran.Models.ViewModels;
using SistemInformasiRestoran.Services;

namespace SistemInformasiRestoran.Controllers
{
    [Authorize]
    public class PemesananController : Controller
    {
        private readonly RestoDbContext _context;
        private readonly ReservasiStokService _reservasiStokService;

        public PemesananController(
            RestoDbContext context,
            ReservasiStokService reservasiStokService)
        {
            _context = context;
            _reservasiStokService = reservasiStokService;
        }

        // Membuat catatan Audit Trail.
        private AuditTrail BuatAudit(
            string aktivitas,
            int idPesanan,
            string keterangan,
            int idUser)
        {
            return new AuditTrail
            {
                IdUser = idUser,
                NamaUser = User.Identity?.Name ?? "SYSTEM",
                Aktivitas = aktivitas,
                NamaTabel = "pesanan",
                IdData = idPesanan,
                Keterangan = keterangan,
                TanggalAktivitas = DateTime.Now
            };
        }

        // Menampilkan daftar meja, menu, dan keranjang.
        public async Task<IActionResult> Index(int? idMeja)
        {
            var viewModel = new PemesananViewModel
            {
                DaftarMeja = await _context.Meja
                    .Where(m => !m.IsDeleted)
                    .OrderBy(m => m.NomorMeja)
                    .ToListAsync(),

                DaftarMenu = await _context.Menu
                    .Include(m => m.Kategori)
                    .Where(m =>
                        !m.IsDeleted &&
                        m.Kategori != null &&
                        !m.Kategori.IsDeleted &&
                        m.StatusTersedia &&
                        m.Stok > 0)
                    .OrderBy(m => m.NamaMenu)
                    .ToListAsync()
            };

            if (idMeja.HasValue)
            {
                viewModel.MejaDipilih = await _context.Meja
                    .FirstOrDefaultAsync(m =>
                        m.IdMeja == idMeja.Value &&
                        !m.IsDeleted);

                if (viewModel.MejaDipilih == null)
                {
                    TempData["ErrorMessage"] = "Meja tidak ditemukan.";
                    return RedirectToAction(nameof(Index));
                }

                viewModel.Keranjang = AmbilKeranjang(idMeja.Value);

                var rincian = await HitungRincianDiskonAsync(
                    idMeja.Value,
                    viewModel.Keranjang
                );

                viewModel.SubtotalPesanan = rincian.Subtotal;
                viewModel.PersentaseDiskonJumat =
                    rincian.PersentaseDiskonJumat;
            }

            return View(viewModel);
        }

        // Menambahkan menu ke keranjang menggunakan AJAX.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tambah(
            int idMeja,
            int idMenu,
            int jumlah = 1)
        {
            bool ajax = IsAjaxRequest();

            if (jumlah < 1)
            {
                return GagalAtauRedirect(
                    "Jumlah pesanan minimal 1.", idMeja);
            }

            var meja = await _context.Meja
                .FirstOrDefaultAsync(m =>
                    m.IdMeja == idMeja &&
                    !m.IsDeleted);

            if (meja == null ||
                (meja.StatusMeja != "Tersedia" &&
                 meja.StatusMeja != "Digunakan"))
            {
                return GagalAtauRedirect(
                    "Meja tidak dapat digunakan.", idMeja);
            }

            var menu = await _context.Menu
                .Include(m => m.Kategori)
                .FirstOrDefaultAsync(m =>
                    m.IdMenu == idMenu &&
                    !m.IsDeleted);

            if (menu == null ||
                !menu.StatusTersedia ||
                menu.Kategori == null ||
                menu.Kategori.IsDeleted)
            {
                return GagalAtauRedirect(
                    "Menu tidak tersedia atau sudah dinonaktifkan.",
                    idMeja);
            }

            var keranjang = AmbilKeranjang(idMeja);

            var item = keranjang.FirstOrDefault(
                x => x.IdMenu == idMenu);

            int jumlahLama = item?.Jumlah ?? 0;
            int jumlahBaru = jumlahLama + jumlah;

            var hasilReservasi =
                await _reservasiStokService.AturJumlahAsync(
                    idMeja,
                    idMenu,
                    HttpContext.Session.Id,
                    jumlahBaru
                );

            if (!hasilReservasi.Berhasil)
            {
                return GagalAtauRedirect(
                    hasilReservasi.Pesan, idMeja);
            }

            if (item == null)
            {
                item = new ItemKeranjangViewModel
                {
                    IdMenu = menu.IdMenu,
                    NamaMenu = menu.NamaMenu,
                    Gambar = menu.Gambar,
                    Harga = menu.Harga,
                    Jumlah = jumlahBaru
                };

                keranjang.Add(item);
            }
            else
            {
                item.Jumlah = jumlahBaru;
                item.Harga = menu.Harga;
                item.NamaMenu = menu.NamaMenu;
                item.Gambar = menu.Gambar;
            }

            SimpanKeranjang(idMeja, keranjang);

            if (ajax)
            {
                var stokTerbaru = await _context.Menu
                    .AsNoTracking()
                    .Where(m => m.IdMenu == idMenu)
                    .Select(m => m.Stok)
                    .FirstOrDefaultAsync();

                var rincian = await HitungRincianDiskonAsync(
                    idMeja,
                    keranjang
                );

                return Json(new
                {
                    success = true,
                    message = $"{menu.NamaMenu} berhasil ditambahkan.",
                    idMenu,
                    namaMenu = menu.NamaMenu,
                    jumlah = jumlahBaru,
                    subtotal = item.Harga * item.Jumlah,
                    total = HitungTotal(keranjang),
                    stok = stokTerbaru,

                    subtotalPesanan = rincian.Subtotal,
                    persentaseDiskonBelanja =
                        rincian.PersentaseDiskonBelanja,
                    nominalDiskonBelanja =
                        rincian.NominalDiskonBelanja,
                    persentaseDiskonJumat =
                        rincian.PersentaseDiskonJumat,
                    nominalDiskonJumat =
                        rincian.NominalDiskonJumat,
                    totalDiskon = rincian.TotalDiskon,
                    totalSetelahDiskon = rincian.TotalSetelahDiskon
                });
            }

            TempData["SuccessMessage"] =
                $"{menu.NamaMenu} berhasil ditambahkan. Stok sudah direservasi.";

            return RedirectToAction(nameof(Index), new { idMeja });
        }

        // Mengubah jumlah menu menggunakan AJAX.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UbahJumlah(
            int idMeja,
            int idMenu,
            int jumlah)
        {
            var keranjang = AmbilKeranjang(idMeja);

            var item = keranjang.FirstOrDefault(
                x => x.IdMenu == idMenu);

            if (item == null)
            {
                return GagalAtauRedirect(
                    "Menu tidak ditemukan di keranjang.", idMeja);
            }

            var menu = await _context.Menu
                .FirstOrDefaultAsync(m => m.IdMenu == idMenu);

            if (menu == null)
            {
                return GagalAtauRedirect(
                    "Data menu tidak ditemukan.", idMeja);
            }

            // Menghapus menu jika jumlah nol atau kurang.
            if (jumlah <= 0)
            {
                var hasilHapus =
                    await _reservasiStokService.AturJumlahAsync(
                        idMeja,
                        idMenu,
                        HttpContext.Session.Id,
                        0
                    );

                if (!hasilHapus.Berhasil)
                {
                    return GagalAtauRedirect(
                        hasilHapus.Pesan, idMeja);
                }

                keranjang.Remove(item);
                SimpanKeranjang(idMeja, keranjang);

                if (IsAjaxRequest())
                {
                    var stokTerbaru = await _context.Menu
                        .AsNoTracking()
                        .Where(m => m.IdMenu == idMenu)
                        .Select(m => m.Stok)
                        .FirstOrDefaultAsync();

                    var rincian = await HitungRincianDiskonAsync(
                        idMeja,
                        keranjang
                    );

                    return Json(new
                    {
                        success = true,
                        message = "Menu dihapus dan stok berhasil dikembalikan.",
                        idMenu,
                        removed = true,
                        stok = stokTerbaru,
                        total = HitungTotal(keranjang),

                        subtotalPesanan = rincian.Subtotal,
                        persentaseDiskonBelanja =
                            rincian.PersentaseDiskonBelanja,
                        nominalDiskonBelanja =
                            rincian.NominalDiskonBelanja,
                        persentaseDiskonJumat =
                            rincian.PersentaseDiskonJumat,
                        nominalDiskonJumat =
                            rincian.NominalDiskonJumat,
                        totalDiskon = rincian.TotalDiskon,
                        totalSetelahDiskon = rincian.TotalSetelahDiskon
                    });
                }

                TempData["InfoMessage"] =
                    "Menu dihapus dan stok berhasil dikembalikan.";

                return RedirectToAction(nameof(Index), new { idMeja });
            }

            if (menu.IsDeleted || !menu.StatusTersedia)
            {
                return GagalAtauRedirect(
                    "Menu sudah tidak tersedia untuk dipesan.", idMeja);
            }

            var hasilReservasi =
                await _reservasiStokService.AturJumlahAsync(
                    idMeja,
                    idMenu,
                    HttpContext.Session.Id,
                    jumlah
                );

            if (!hasilReservasi.Berhasil)
            {
                return GagalAtauRedirect(
                    hasilReservasi.Pesan, idMeja);
            }

            item.Jumlah = jumlah;
            item.Harga = menu.Harga;
            item.NamaMenu = menu.NamaMenu;
            item.Gambar = menu.Gambar;

            SimpanKeranjang(idMeja, keranjang);

            if (IsAjaxRequest())
            {
                var stokTerbaru = await _context.Menu
                    .AsNoTracking()
                    .Where(m => m.IdMenu == idMenu)
                    .Select(m => m.Stok)
                    .FirstOrDefaultAsync();

                var rincian = await HitungRincianDiskonAsync(
                    idMeja,
                    keranjang
                );

                return Json(new
                {
                    success = true,
                    message = "Jumlah pesanan berhasil diperbarui.",
                    idMenu,
                    jumlah = item.Jumlah,
                    subtotal = item.Harga * item.Jumlah,
                    total = HitungTotal(keranjang),
                    stok = stokTerbaru,
                    removed = false,

                    subtotalPesanan = rincian.Subtotal,
                    persentaseDiskonBelanja =
                        rincian.PersentaseDiskonBelanja,
                    nominalDiskonBelanja =
                        rincian.NominalDiskonBelanja,
                    persentaseDiskonJumat =
                        rincian.PersentaseDiskonJumat,
                    nominalDiskonJumat =
                        rincian.NominalDiskonJumat,
                    totalDiskon = rincian.TotalDiskon,
                    totalSetelahDiskon = rincian.TotalSetelahDiskon
                });
            }

            TempData["SuccessMessage"] =
                "Jumlah pesanan berhasil diperbarui dan stok disesuaikan.";

            return RedirectToAction(nameof(Index), new { idMeja });
        }

        // Menghapus menu dari keranjang.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hapus(
            int idMeja,
            int idMenu)
        {
            var keranjang = AmbilKeranjang(idMeja);

            var item = keranjang.FirstOrDefault(
                x => x.IdMenu == idMenu);

            if (item == null)
            {
                TempData["ErrorMessage"] =
                    "Menu tidak ditemukan di keranjang.";

                return RedirectToAction(nameof(Index), new { idMeja });
            }

            var hasilReservasi =
                await _reservasiStokService.AturJumlahAsync(
                    idMeja,
                    idMenu,
                    HttpContext.Session.Id,
                    0
                );

            if (!hasilReservasi.Berhasil)
            {
                TempData["ErrorMessage"] = hasilReservasi.Pesan;

                return RedirectToAction(nameof(Index), new { idMeja });
            }

            keranjang.Remove(item);
            SimpanKeranjang(idMeja, keranjang);

            TempData["InfoMessage"] =
                "Menu berhasil dihapus dan stok dikembalikan.";

            return RedirectToAction(nameof(Index), new { idMeja });
        }

        // Menyimpan pesanan dan menghitung seluruh diskon.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Simpan(int idMeja)
        {
            var keranjang = AmbilKeranjang(idMeja);

            if (keranjang.Count == 0)
            {
                TempData["ErrorMessage"] = "Keranjang masih kosong.";
                return RedirectToAction(nameof(Index), new { idMeja });
            }

            var claimIdUser =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(claimIdUser, out int idUser))
            {
                TempData["ErrorMessage"] =
                    "Identitas pengguna tidak valid. Silakan login kembali.";

                return RedirectToAction("Login", "Account");
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var meja = await _context.Meja
                    .FirstOrDefaultAsync(m =>
                        m.IdMeja == idMeja &&
                        !m.IsDeleted);

                if (meja == null)
                {
                    await transaction.RollbackAsync();
                    TempData["ErrorMessage"] = "Meja tidak ditemukan.";
                    return RedirectToAction(nameof(Index));
                }

                if (meja.StatusMeja != "Tersedia" &&
                    meja.StatusMeja != "Digunakan")
                {
                    await transaction.RollbackAsync();

                    TempData["ErrorMessage"] =
                        "Status meja tidak memungkinkan pemesanan.";

                    return RedirectToAction(nameof(Index), new { idMeja });
                }

                string sessionId = HttpContext.Session.Id;
                var sekarang = DateTime.Now;

                var daftarReservasi = await _context.ReservasiStok
                    .Where(r =>
                        r.IdMeja == idMeja &&
                        r.SessionId == sessionId)
                    .ToListAsync();

                foreach (var item in keranjang)
                {
                    var reservasi = daftarReservasi.FirstOrDefault(r =>
                        r.IdMenu == item.IdMenu);

                    if (reservasi == null ||
                        reservasi.Jumlah != item.Jumlah ||
                        reservasi.WaktuKedaluwarsa <= sekarang)
                    {
                        await transaction.RollbackAsync();

                        TempData["ErrorMessage"] =
                            $"Reservasi stok untuk {item.NamaMenu} sudah tidak berlaku. Silakan tambahkan kembali menu tersebut.";

                        return RedirectToAction(nameof(Index), new { idMeja });
                    }
                }

                var idMenuList = keranjang
                    .Select(x => x.IdMenu)
                    .ToList();

                var daftarMenu = await _context.Menu
                    .Include(m => m.Kategori)
                    .Where(m =>
                        idMenuList.Contains(m.IdMenu) &&
                        !m.IsDeleted &&
                        m.Kategori != null &&
                        !m.Kategori.IsDeleted)
                    .ToListAsync();

                foreach (var item in keranjang)
                {
                    var menu = daftarMenu.FirstOrDefault(
                        m => m.IdMenu == item.IdMenu);

                    if (menu == null || !menu.StatusTersedia)
                    {
                        await transaction.RollbackAsync();

                        TempData["ErrorMessage"] =
                            $"Menu {item.NamaMenu} sudah tidak tersedia.";

                        return RedirectToAction(nameof(Index), new { idMeja });
                    }
                }

                var pesananAktif = await _context.Pesanan
                    .FirstOrDefaultAsync(p =>
                        p.IdMeja == idMeja &&
                        p.StatusPesanan == "Diproses");

                bool pesananBaru = pesananAktif == null;

                Pesanan pesanan;

                if (pesananBaru)
                {
                    pesanan = new Pesanan
                    {
                        IdMeja = idMeja,
                        IdUser = idUser,
                        TanggalPesanan = DateTime.Now,
                        StatusPesanan = "Diproses",
                        Subtotal = 0,
                        PersentaseDiskonBelanja = 0,
                        NominalDiskonBelanja = 0,
                        PersentaseDiskonJumat = 0,
                        NominalDiskonJumat = 0,
                        Total = 0
                    };

                    _context.Pesanan.Add(pesanan);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    pesanan = pesananAktif!;
                }

                // Menggabungkan menu dengan detail pesanan yang sudah ada.
                foreach (var item in keranjang)
                {
                    var menu = daftarMenu.First(
                        m => m.IdMenu == item.IdMenu);

                    var detail = await _context.DetailPesanan
                        .FirstOrDefaultAsync(d =>
                            d.IdPesanan == pesanan.IdPesanan &&
                            d.IdMenu == menu.IdMenu);

                    if (detail == null)
                    {
                        detail = new DetailPesanan
                        {
                            IdPesanan = pesanan.IdPesanan,
                            IdMenu = menu.IdMenu,
                            Jumlah = item.Jumlah,
                            HargaSatuan = menu.Harga,
                            Subtotal = menu.Harga * item.Jumlah
                        };

                        _context.DetailPesanan.Add(detail);
                    }
                    else
                    {
                        detail.Jumlah += item.Jumlah;
                        detail.HargaSatuan = menu.Harga;
                        detail.Subtotal =
                            detail.HargaSatuan * detail.Jumlah;
                    }
                }

                await _context.SaveChangesAsync();

                // Menghitung subtotal dari seluruh detail pesanan.
                decimal subtotalPesanan =
                    await _context.DetailPesanan
                        .Where(d => d.IdPesanan == pesanan.IdPesanan)
                        .SumAsync(d => (decimal?)d.Subtotal) ?? 0;

                // Mengambil persentase diskon belanja dari database.
                decimal persentaseDiskonBelanja =
                    await TentukanDiskonBelanjaAsync(subtotalPesanan);

                decimal nominalDiskonBelanja =
                    HitungNominalDiskon(
                        subtotalPesanan,
                        persentaseDiskonBelanja
                    );

                // Mengambil promo Jumat dari database.
                decimal persentaseDiskonJumat =
                    await TentukanDiskonJumatAsync();

                decimal nominalDiskonJumat =
                    HitungNominalDiskon(
                        subtotalPesanan,
                        persentaseDiskonJumat
                    );

                // Total akhir setelah kedua diskon.
                decimal totalDiskon =
                    nominalDiskonBelanja + nominalDiskonJumat;

                decimal totalAkhir =
                    Math.Max(0, subtotalPesanan - totalDiskon);

                // Menyimpan rincian diskon ke database.
                pesanan.Subtotal = subtotalPesanan;
                pesanan.PersentaseDiskonBelanja =
                    persentaseDiskonBelanja;
                pesanan.NominalDiskonBelanja =
                    nominalDiskonBelanja;
                pesanan.PersentaseDiskonJumat =
                    persentaseDiskonJumat;
                pesanan.NominalDiskonJumat =
                    nominalDiskonJumat;
                pesanan.Total = totalAkhir;

                if (meja.StatusMeja == "Tersedia")
                {
                    meja.StatusMeja = "Digunakan";
                    meja.MulaiDigunakan = DateTime.Now;
                }

                _context.ReservasiStok.RemoveRange(daftarReservasi);

                string keterangan =
                    $"Subtotal Rp{subtotalPesanan:N0}; " +
                    $"Diskon belanja {persentaseDiskonBelanja * 100:N2}% " +
                    $"(Rp{nominalDiskonBelanja:N0}); " +
                    $"Diskon Jumat {persentaseDiskonJumat * 100:N2}% " +
                    $"(Rp{nominalDiskonJumat:N0}); " +
                    $"Total akhir Rp{totalAkhir:N0}.";

                _context.AuditTrail.Add(BuatAudit(
                    pesananBaru ? "Buat Pesanan" : "Tambah Menu Pesanan",
                    pesanan.IdPesanan,
                    $"Pesanan Meja {meja.NomorMeja}. {keterangan}",
                    idUser
                ));

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                HapusKeranjang(idMeja);

                TempData["SuccessMessage"] =
                    $"Pesanan Meja {meja.NomorMeja} berhasil disimpan. " +
                    $"Subtotal: Rp{subtotalPesanan:N0}. " +
                    $"Total diskon: Rp{totalDiskon:N0}. " +
                    $"Total akhir: Rp{totalAkhir:N0}.";

                return RedirectToAction(nameof(Index), new { idMeja });
            }
            catch
            {
                await transaction.RollbackAsync();

                TempData["ErrorMessage"] =
                    "Pesanan gagal disimpan. Silakan periksa kembali dan coba lagi.";

                return RedirectToAction(nameof(Index), new { idMeja });
            }
        }

        // Mengambil diskon belanja berdasarkan pengaturan database.
        private async Task<decimal> TentukanDiskonBelanjaAsync(
            decimal subtotal)
        {
            var pengaturan = await _context.PengaturanDiskon
                .AsNoTracking()
                .Where(d =>
                    d.JenisDiskon == "Belanja" &&
                    d.StatusAktif &&
                    d.MinimalBelanja <= subtotal)
                .OrderByDescending(d => d.MinimalBelanja)
                .FirstOrDefaultAsync();

            if (pengaturan == null)
                return 0m;

            return pengaturan.PersentaseDiskon / 100m;
        }

        // Mengambil promo Jumat dari pengaturan database.
        private async Task<decimal> TentukanDiskonJumatAsync()
        {
            if (DateTime.Now.DayOfWeek != DayOfWeek.Friday)
                return 0m;

            var pengaturan = await _context.PengaturanDiskon
                .AsNoTracking()
                .FirstOrDefaultAsync(d =>
                    d.JenisDiskon == "Jumat" &&
                    d.StatusAktif);

            if (pengaturan == null)
                return 0m;

            return pengaturan.PersentaseDiskon / 100m;
        }

        // Menghitung nominal diskon dengan pembulatan rupiah.
        private decimal HitungNominalDiskon(
            decimal subtotal,
            decimal persentase)
        {
            return Math.Round(
                subtotal * persentase,
                0,
                MidpointRounding.AwayFromZero
            );
        }

        // Menghitung subtotal tersimpan + keranjang sementara
        // sekaligus menghitung kedua promo.
        private async Task<RincianDiskon> HitungRincianDiskonAsync(
            int idMeja,
            List<ItemKeranjangViewModel> keranjang)
        {
            var pesananAktif = await _context.Pesanan
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.IdMeja == idMeja &&
                    p.StatusPesanan == "Diproses");

            decimal subtotalTersimpan = 0;

            if (pesananAktif != null)
            {
                subtotalTersimpan =
                    await _context.DetailPesanan
                        .Where(d =>
                            d.IdPesanan == pesananAktif.IdPesanan)
                        .SumAsync(d => (decimal?)d.Subtotal) ?? 0;
            }

            decimal subtotalKeranjang = HitungTotal(keranjang);

            decimal subtotalKeseluruhan =
                subtotalTersimpan + subtotalKeranjang;

            decimal diskonBelanja =
                await TentukanDiskonBelanjaAsync(subtotalKeseluruhan);

            decimal nominalDiskonBelanja =
                HitungNominalDiskon(
                    subtotalKeseluruhan,
                    diskonBelanja
                );

            decimal diskonJumat =
                await TentukanDiskonJumatAsync();

            decimal nominalDiskonJumat =
                HitungNominalDiskon(
                    subtotalKeseluruhan,
                    diskonJumat
                );

            decimal totalDiskon =
                nominalDiskonBelanja + nominalDiskonJumat;

            decimal totalAkhir =
                Math.Max(0, subtotalKeseluruhan - totalDiskon);

            return new RincianDiskon
            {
                Subtotal = subtotalKeseluruhan,
                PersentaseDiskonBelanja = diskonBelanja,
                NominalDiskonBelanja = nominalDiskonBelanja,
                PersentaseDiskonJumat = diskonJumat,
                NominalDiskonJumat = nominalDiskonJumat,
                TotalDiskon = totalDiskon,
                TotalSetelahDiskon = totalAkhir
            };
        }

        // Penampung hasil perhitungan diskon.
        private class RincianDiskon
        {
            public decimal Subtotal { get; set; }

            public decimal PersentaseDiskonBelanja { get; set; }

            public decimal NominalDiskonBelanja { get; set; }

            public decimal PersentaseDiskonJumat { get; set; }

            public decimal NominalDiskonJumat { get; set; }

            public decimal TotalDiskon { get; set; }

            public decimal TotalSetelahDiskon { get; set; }
        }

        // Memeriksa permintaan AJAX.
        private bool IsAjaxRequest()
        {
            return string.Equals(
                Request.Headers["X-Requested-With"],
                "XMLHttpRequest",
                StringComparison.OrdinalIgnoreCase
            );
        }

        // Respons gagal untuk AJAX atau form biasa.
        private IActionResult GagalAtauRedirect(
            string pesan,
            int idMeja)
        {
            if (IsAjaxRequest())
            {
                return Json(new
                {
                    success = false,
                    message = pesan
                });
            }

            TempData["ErrorMessage"] = pesan;

            return RedirectToAction(nameof(Index), new { idMeja });
        }

        // Menghitung total keranjang sementara.
        private decimal HitungTotal(
            List<ItemKeranjangViewModel> keranjang)
        {
            return keranjang.Sum(x => x.Harga * x.Jumlah);
        }

        // Mengambil keranjang dari Session.
        private List<ItemKeranjangViewModel> AmbilKeranjang(int idMeja)
        {
            string? json = HttpContext.Session.GetString(
                $"KeranjangMeja_{idMeja}");

            if (string.IsNullOrEmpty(json))
            {
                return new List<ItemKeranjangViewModel>();
            }

            return JsonSerializer.Deserialize<List<ItemKeranjangViewModel>>(json)
                ?? new List<ItemKeranjangViewModel>();
        }

        // Menyimpan keranjang ke Session.
        private void SimpanKeranjang(
            int idMeja,
            List<ItemKeranjangViewModel> keranjang)
        {
            string json = JsonSerializer.Serialize(keranjang);

            HttpContext.Session.SetString(
                $"KeranjangMeja_{idMeja}",
                json);
        }

        // Menghapus keranjang dari Session.
        private void HapusKeranjang(int idMeja)
        {
            HttpContext.Session.Remove($"KeranjangMeja_{idMeja}");
        }
    }
}
