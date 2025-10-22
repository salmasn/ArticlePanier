using System.ComponentModel.DataAnnotations;

namespace GestionArticles.Models
{
    // Modèle représentant une commande passée par un utilisateur
    public class Order
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le numéro de commande est obligatoire")]
        [StringLength(50, ErrorMessage = "Le numéro de commande ne peut pas dépasser 50 caractères")]
        public string NumeroCommande { get; set; } = string.Empty;

        [Required(ErrorMessage = "La date de commande est obligatoire")]
        public DateTime DateCommande { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Le montant total est obligatoire")]
        [Range(0.01, 999999999.99, ErrorMessage = "Le montant total doit être supérieur à 0")]
        public decimal MontantTotal { get; set; }

        [Required(ErrorMessage = "Le statut est obligatoire")]
        [StringLength(50, ErrorMessage = "Le statut ne peut pas dépasser 50 caractères")]
        public string Statut { get; set; } = "En attente"; // En attente, Confirmée, Livrée, Annulée

        // Relation avec les articles de la commande
        public List<OrderItem> OrderItems { get; set; } = new();

        // Propriété calculée : nombre total d'articles dans la commande
        public int NombreArticles => OrderItems.Sum(oi => oi.Quantite);
    }
}