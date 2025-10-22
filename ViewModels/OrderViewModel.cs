using GestionArticles.Models;
using GestionArticles.Data.Repository;
using System.Collections.ObjectModel;
using GestionArticles.Migrations;

namespace GestionArticles.ViewModels
{
    // ViewModel responsable de la gestion des commandes
    public class OrderViewModel
    {
        private readonly IOrderRepository _orderRepository; // ✅ Utilise l'interface

        // Liste observable de toutes les commandes
        public ObservableCollection<Order> Orders { get; set; } = new();

        // Commande actuellement sélectionnée pour affichage détaillé
        public Order? CommandeSelectionnee { get; set; }

        // ✅ Constructeur avec injection de l'interface
        public OrderViewModel(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        // Charge toutes les commandes depuis la base de données
        public async Task ChargerCommandesAsync()
        {
            var orders = await _orderRepository.ObtenirToutesAsync();

            Orders.Clear();
            foreach (var order in orders)
            {
                Orders.Add(order);
            }
        }

        // Charge une commande spécifique par son ID
        public async Task<Order?> ChargerCommandeParIdAsync(int id)
        {
            CommandeSelectionnee = await _orderRepository.ObtenirParIdAsync(id);
            return CommandeSelectionnee;
        }

        // Crée une nouvelle commande à partir des articles du panier
        public async Task<bool> CreerCommandeDepuisPanierAsync(List<PanierItem> panierItems)
        {
            try
            {
                // ✅ Validation stricte
                if (panierItems == null || !panierItems.Any())
                {
                    Console.WriteLine("❌ panierItems est null ou vide");
                    return false;
                }

                Console.WriteLine($"🔵 Création de commande avec {panierItems.Count} articles");

                // Génère un numéro de commande unique
                var numeroCommande = $"CMD-{DateTime.Now:yyyyMMddHHmmss}";
                Console.WriteLine($"📝 Numéro: {numeroCommande}");

                // Crée l'objet Order
                var order = new Order
                {
                    NumeroCommande = numeroCommande,
                    DateCommande = DateTime.Now,
                    MontantTotal = panierItems.Sum(p => p.Total),
                    Statut = "En attente",
                    OrderItems = new List<OrderItem>() // ✅ Initialisation explicite
                };

                Console.WriteLine($"💰 Montant total: {order.MontantTotal:N2}");

                //remplir OrderItems
                // Convertit les PanierItem en OrderItem
                foreach (var panierItem in panierItems)
                {
                    // ✅ Validation de chaque item
                    if (string.IsNullOrEmpty(panierItem.Nom))
                    {
                        Console.WriteLine($"⚠️ Item sans nom (ArticleId: {panierItem.ArticleId})");
                        continue;
                    }

                    if (panierItem.Prix <= 0 || panierItem.Quantite <= 0)
                    {
                        Console.WriteLine($"⚠️ Prix ou quantité invalide pour {panierItem.Nom}");
                        continue;
                    }

                    var orderItem = new OrderItem
                    {
                        ArticleId = panierItem.ArticleId,
                        NomArticle = panierItem.Nom,
                        PrixUnitaire = panierItem.Prix,
                        Quantite = panierItem.Quantite,
                        Order = order // ✅ Lien bidirectionnel ON ASSICIER ORDERiTEM a notre ordre courant
                    };

                    //Ajouter ordre item to ordre
                    order.OrderItems.Add(orderItem);

                    Console.WriteLine($"   ✓ {orderItem.NomArticle}: {orderItem.Quantite} × {orderItem.PrixUnitaire:N2}");
                }

                // ✅ Vérifier qu'on a bien des items après filtrage
                if (!order.OrderItems.Any())
                {
                    Console.WriteLine("❌ Aucun OrderItem valide après validation");
                    return false;
                }

                // Sauvegarde dans la base de données
                Console.WriteLine("💾 Appel du repository...");
                var resultat = await _orderRepository.AjouterAsync(order);

                if (resultat)
                {
                    Console.WriteLine("✅ Commande créée avec succès");
                    await ChargerCommandesAsync(); // Recharge la liste
                }
                else
                {
                    Console.WriteLine("❌ Le repository a retourné false");
                }

                return resultat;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ EXCEPTION dans CreerCommandeDepuisPanierAsync: {ex.Message}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"   Inner: {ex.InnerException.Message}");
                }

                Console.WriteLine($"   StackTrace: {ex.StackTrace}");

                return false;
            }
        }

        // Modifie le statut d'une commande
        public async Task<bool> ModifierStatutAsync(int orderId, string nouveauStatut)
        {
            var resultat = await _orderRepository.ModifierStatutAsync(orderId, nouveauStatut);

            if (resultat)
                await ChargerCommandesAsync(); // Recharge la liste

            return resultat;
        }

        // Supprime une commande
        public async Task<bool> SupprimerCommandeAsync(int orderId)
        {
            var resultat = await _orderRepository.SupprimerAsync(orderId);

            if (resultat)
                await ChargerCommandesAsync(); // Recharge la liste

            return resultat;
        }

        // Récupère les commandes par statut
        public async Task<List<Order>> ObtenirCommandesParStatutAsync(string statut)
        {
            return await _orderRepository.ObtenirParStatutAsync(statut);
        }

        // Calcule le nombre total de commandes
        public int NombreTotalCommandes => Orders.Count;

        // Calcule le chiffre d'affaires total
        public decimal ChiffreAffairesTotal => Orders.Sum(o => o.MontantTotal);

        // Compte les commandes par statut
        public int NombreCommandesEnAttente => Orders.Count(o => o.Statut == "En attente");
        public int NombreCommandesConfirmees => Orders.Count(o => o.Statut == "Confirmée");
        public int NombreCommandesLivrees => Orders.Count(o => o.Statut == "Livrée");
        public int NombreCommandesAnnulees => Orders.Count(o => o.Statut == "Annulée");
    }
}