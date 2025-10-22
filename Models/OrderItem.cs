using System.ComponentModel.DataAnnotations;

namespace GestionArticles.Models
{
    // Modèle représentant un article dans une commande
    public class OrderItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "L'ID de commande est obligatoire")]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "L'ID de l'article est obligatoire")]
        public int ArticleId { get; set; }

        [Required(ErrorMessage = "Le nom de l'article est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
        public string NomArticle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prix unitaire est obligatoire")]
        [Range(0.01, 999999.99, ErrorMessage = "Le prix unitaire doit être entre 0.01 et 999999.99")]
        public decimal PrixUnitaire { get; set; }

        [Required(ErrorMessage = "La quantité est obligatoire")]
        [Range(1, 999999, ErrorMessage = "La quantité doit être entre 1 et 999999")]
        public int Quantite { get; set; }

        // Propriété calculée : sous-total de cet article (prix × quantité)
        public decimal SousTotal => PrixUnitaire * Quantite;

        // Relation inverse vers la commande (optionnel)
        public Order? Order { get; set; }
    }
}