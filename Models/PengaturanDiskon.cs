
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemInformasiRestoran.Models
{
    [Table("pengaturandiskon")]
    public class PengaturanDiskon
    {
        [Key]
        public int IdPengaturanDiskon { get; set; }

        [Required]
        [StringLength(50)]
        public string JenisDiskon { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string NamaDiskon { get; set; } = "";

        [Column(TypeName = "decimal(12,2)")]
        public decimal MinimalBelanja { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal PersentaseDiskon { get; set; }

        public bool StatusAktif { get; set; } = true;
    }
}
