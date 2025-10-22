using System.ComponentModel.DataAnnotations;

namespace GestionArticles.Models
{
    public class Article
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est obligatoire")]
        [StringLength(500, ErrorMessage = "La description ne peut pas dépasser 500 caractères")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prix est obligatoire")]
        [Range(0.01, 999999.99, ErrorMessage = "Le prix doit être entre 0.01 et 999999.99")]
        public decimal Prix { get; set; }

        [Required(ErrorMessage = "La quantité est obligatoire")]
        [Range(0, 999999, ErrorMessage = "La quantité doit être entre 0 et 999999")]
        public int Quantite { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.Now;
    }
}