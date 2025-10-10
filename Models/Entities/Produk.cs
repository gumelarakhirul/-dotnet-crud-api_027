using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dotnet_crud_api_027.Models.Entities
{
    public class Produk
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nama produk harus diisi.")]
        public string Nama { get; set; }

        [Range(0.01, 1000000)]
        public decimal Harga { get; set; }

        // Foreign Key
        [Required]
        [ForeignKey("Kategori")]
        public int KategoriId { get; set; }

        // Relasi ke tabel Kategori
        public Kategori Kategori { get; set; }

        public DateTime TanggalDibuat { get; set; } = DateTime.Now;
    }
}
