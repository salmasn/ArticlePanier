using GestionArticles.Models;
using GestionArticles.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionArticles.Data.Repository
{
    // ✅ AJOUT DE L'INTERFACE
    public interface IOrderRepository
    {
        Task<List<Order>> ObtenirToutesAsync();
        Task<Order?> ObtenirParIdAsync(int id);
        Task<bool> AjouterAsync(Order order);
        Task<bool> ModifierStatutAsync(int id, string nouveauStatut);
        Task<bool> SupprimerAsync(int id);
        Task<List<Order>> ObtenirParStatutAsync(string statut);
    }

    // Repository pour gérer les commandes avec Entity Framework Core
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Récupère toutes les commandes avec leurs articles
        public async Task<List<Order>> ObtenirToutesAsync()
        {
            try
            {
                return await _context.Orders
                    .Include(o => o.OrderItems) // Charge les articles de chaque commande
                    .OrderByDescending(o => o.DateCommande)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération des commandes: {ex.Message}");
                return new List<Order>();
            }
        }

        // Récupère une commande spécifique par son ID
        public async Task<Order?> ObtenirParIdAsync(int id)
        {
            try
            {
                return await _context.Orders
                    .Include(o => o.OrderItems) // Charge les articles de la commande
                    .FirstOrDefaultAsync(o => o.Id == id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération de la commande: {ex.Message}");
                return null;
            }
        }

        // Ajoute une nouvelle commande avec ses articles
        public async Task<bool> AjouterAsync(Order order)
        {
            try
            {
                // ✅ S'assurer que la date est définie
                if (order.DateCommande == default)
                {
                    order.DateCommande = DateTime.Now;
                }

                // ✅ Validation des données
                if (string.IsNullOrEmpty(order.NumeroCommande))
                {
                    Console.WriteLine("❌ NumeroCommande est vide");
                    return false;
                }

                if (order.OrderItems == null || !order.OrderItems.Any())
                {
                    Console.WriteLine("❌ Aucun OrderItem dans la commande");
                    return false;
                }

                Console.WriteLine($"📝 Ajout de la commande {order.NumeroCommande}");
                Console.WriteLine($"   - Nombre d'items: {order.OrderItems.Count}");
                Console.WriteLine($"   - Montant: {order.MontantTotal:N2}");

                _context.Orders.Add(order);

                int nbChangements = await _context.SaveChangesAsync();

                Console.WriteLine($"✅ {nbChangements} enregistrement(s) sauvegardé(s)");

                return nbChangements > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur lors de l'ajout de la commande: {ex.Message}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"   Inner: {ex.InnerException.Message}");
                }

                Console.WriteLine($"   StackTrace: {ex.StackTrace}");

                return false;
            }
        }

        // Modifie le statut d'une commande
        public async Task<bool> ModifierStatutAsync(int id, string nouveauStatut)
        {
            try
            {
                var order = await _context.Orders.FindAsync(id);
                if (order == null)
                    return false;

                order.Statut = nouveauStatut;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la modification du statut: {ex.Message}");
                return false;
            }
        }

        // Supprime une commande (les OrderItems sont supprimés automatiquement avec CASCADE)
        public async Task<bool> SupprimerAsync(int id)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems) // Charge les articles pour la suppression en cascade
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                    return false;

                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la suppression de la commande: {ex.Message}");
                return false;
            }
        }

        // Récupère les commandes par statut
        public async Task<List<Order>> ObtenirParStatutAsync(string statut)
        {
            try
            {
                return await _context.Orders
                    .Include(o => o.OrderItems)
                    .Where(o => o.Statut == statut)
                    .OrderByDescending(o => o.DateCommande)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération des commandes par statut: {ex.Message}");
                return new List<Order>();
            }
        }
    }
}