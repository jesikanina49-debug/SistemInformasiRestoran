
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemInformasiRestoran.Data;
using SistemInformasiRestoran.Models;

namespace SistemInformasiRestoran.Controllers
{
    [Authorize(Roles = "Manager")]
    public class PengaturanDiskonController : Controller
    {
        private readonly RestoDbContext _context;

        public PengaturanDiskonController(RestoDbContext context)
        {
            _context = context;
        }

        // Menampilkan daftar pengaturan diskon
        public async Task<IActionResult> Index()
        {
            var daftarDiskon = await _context.PengaturanDiskon
                .AsNoTracking()
                .OrderBy(d => d.MinimalBelanja)
                .ToListAsync();

            return View(daftarDiskon);
        }

        // Menampilkan halaman edit diskon
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var diskon = await _context.PengaturanDiskon
                .FirstOrDefaultAsync(d =>
                    d.IdPengaturanDiskon == id);

            if (diskon == null)
            {
                return NotFound();
            }

            return View(diskon);
        }

        // Menyimpan perubahan diskon
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            PengaturanDiskon model)
        {
            if (id != model.IdPengaturanDiskon)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var diskon = await _context.PengaturanDiskon
                .FirstOrDefaultAsync(d =>
                    d.IdPengaturanDiskon == id);

            if (diskon == null)
            {
                return NotFound();
            }

            diskon.NamaDiskon = model.NamaDiskon;
            diskon.MinimalBelanja = model.MinimalBelanja;
            diskon.PersentaseDiskon = model.PersentaseDiskon;
            diskon.StatusAktif = model.StatusAktif;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Pengaturan diskon berhasil diperbarui.";

            return RedirectToAction(nameof(Index));
        }
    }
}
