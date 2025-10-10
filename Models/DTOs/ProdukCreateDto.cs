using System.ComponentModel.DataAnnotations;

namespace dotnet_crud_api_027.Models.DTOs
{
    public class ProdukCreateDto
    {
        [Required(ErrorMessage = "Nama produk harus diisi.")]
        public string Nama { get; set; }

        [Range(0.01, 1000000, ErrorMessage = "Harga harus di antara 0.01 dan 1.000.000.")]
        public decimal Harga { get; set; }

        [Required(ErrorMessage = "ID Kategori wajib diisi.")]
        public int KategoriId { get; set; }
    }
}
