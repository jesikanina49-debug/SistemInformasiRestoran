
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemInformasiRestoran.Models
{
    [Table("Pesanan")]
    public class Pesanan
    {
        [Key]
        public int IdPesanan { get; set; }

        public int IdMeja { get; set; }

        public int IdUser { get; set; }

        public DateTime TanggalPesanan { get; set; } = DateTime.Now;

        [Required]
        [StringLength(30)]
        public string StatusPesanan { get; set; } = "Diproses";

        // Total pesanan sebelum diskon
        [Column(TypeName = "decimal(12,2)")]
        public decimal Subtotal { get; set; }

        // Diskon berdasarkan total belanja
        [Column(TypeName = "decimal(5,4)")]
        public decimal PersentaseDiskonBelanja { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal NominalDiskonBelanja { get; set; }

        // Diskon khusus setiap hari Jumat
        [Column(TypeName = "decimal(5,4)")]
        public decimal PersentaseDiskonJumat { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal NominalDiskonJumat { get; set; }

        // Total akhir setelah seluruh diskon
        [Column(TypeName = "decimal(12,2)")]
        public decimal Total { get; set; }

        [ForeignKey(nameof(IdMeja))]
        public Meja? Meja { get; set; }

        [ForeignKey(nameof(IdUser))]
        public Pengguna? Pengguna { get; set; }

        // Informasi pencatatan data
        public int? InputBy { get; set; }

        public DateTime InputDate { get; set; }

        public int? UpdateBy { get; set; }

        public DateTime? UpdateDate { get; set; }
    }
}
