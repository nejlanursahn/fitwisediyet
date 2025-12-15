using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitWiseDiyetKlinik.Models
{
    [Table("Hasta")]
    public class Hasta
    {
        [Key]
        public int HastaId { get; set; }

        [Required]
        [StringLength(50)]
        public string Ad { get; set; }

        [Required]
        [StringLength(50)]
        public string Soyad { get; set; }

        [Required]
        [StringLength(11)]
        public string TcKimlikNo { get; set; }

        [Required]
        public DateTime DogumTarihi { get; set; }

        [Required]
        [StringLength(20)]
        public string Telefon { get; set; }

        [Required]
        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(500)]
        public string Adres { get; set; }

        [Required]
        [StringLength(10)]
        public string Cinsiyet { get; set; }

        public DateTime KayitTarihi { get; set; }

        public bool Aktif { get; set; }

        [StringLength(1000)]
        public string Notlar { get; set; }

      
        [NotMapped]
        public string TamAd => $"{Ad} {Soyad}";
    }
}
