
using SistemInformasiRestoran.Models;

namespace SistemInformasiRestoran.Models.ViewModels
{
    public class PemesananViewModel
    {
        public List<Meja> DaftarMeja { get; set; } = new();

        public List<Menu> DaftarMenu { get; set; } = new();

        public Meja? MejaDipilih { get; set; }

        public List<ItemKeranjangViewModel> Keranjang { get; set; } = new();

        // Total menu yang ada di keranjang sementara.
        public decimal Total
        {
            get { return Keranjang.Sum(item => item.Subtotal); }
        }

        // Subtotal seluruh pesanan pada meja,
        // termasuk pesanan yang sudah tersimpan.
        public decimal SubtotalPesanan { get; set; }

        // Persentase diskon berdasarkan total belanja.
        public decimal PersentaseDiskonBelanja
        {
            get
            {
                if (SubtotalPesanan >= 1000000)
                    return 0.02m;

                if (SubtotalPesanan >= 750000)
                    return 0.01m;

                if (SubtotalPesanan >= 500000)
                    return 0.0075m;

                if (SubtotalPesanan >= 300000)
                    return 0.005m;

                return 0m;
            }
        }

        // Persentase promo khusus hari Jumat.
        // Nilainya akan diatur oleh Controller.
        public decimal PersentaseDiskonJumat { get; set; }

        // Nominal diskon berdasarkan total belanja.
        public decimal NominalDiskonBelanja
        {
            get
            {
                return Math.Round(
                    SubtotalPesanan * PersentaseDiskonBelanja,
                    0,
                    MidpointRounding.AwayFromZero);
            }
        }

        // Nominal diskon Jumat.
        public decimal NominalDiskonJumat
        {
            get
            {
                return Math.Round(
                    SubtotalPesanan * PersentaseDiskonJumat,
                    0,
                    MidpointRounding.AwayFromZero);
            }
        }

        // Total seluruh potongan diskon.
        public decimal TotalDiskon
        {
            get
            {
                return NominalDiskonBelanja + NominalDiskonJumat;
            }
        }

        // Total akhir setelah diskon.
        public decimal TotalSetelahDiskon
        {
            get
            {
                return Math.Max(0, SubtotalPesanan - TotalDiskon);
            }
        }
    }

    public class ItemKeranjangViewModel
    {
        public int IdMenu { get; set; }

        public string NamaMenu { get; set; } = string.Empty;

        public string? Gambar { get; set; }

        public decimal Harga { get; set; }

        public int Jumlah { get; set; }

        public decimal Subtotal
        {
            get { return Harga * Jumlah; }
        }
    }
}
