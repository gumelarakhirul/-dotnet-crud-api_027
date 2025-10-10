using dotnet_crud_api_027.Models.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace dotnet_crud_api_027.Models.Entities
{
    public class Kategori
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nama { get; set; }

        // Relasi one-to-many: satu kategori bisa punya banyak produk
        public ICollection<Produk> Produk { get; set; }
    }
}
