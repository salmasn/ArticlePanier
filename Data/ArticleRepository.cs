using GestionArticles.Models;
using GestionArticles.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionArticles.Data.Repository
{
    public interface IArticleRepository
    {
        Task<List<Article>> ObtenirTousAsync();
        Task<Article?> ObtenirParIdAsync(int id);
        Task<bool> AjouterAsync(Article article);
        Task<bool> ModifierAsync(Article article);
        Task<bool> SupprimerAsync(int id);
        Task<bool> MettreAJourQuantiteAsync(int id, int quantite);

    }

    public class ArticleRepository : IArticleRepository
    {
        private readonly ApplicationDbContext _context;

        public ArticleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Article>> ObtenirTousAsync()
        {
            try
            {
                return await _context.Articles
                    .OrderByDescending(a => a.DateCreation)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération des articles: {ex.Message}");
                return new List<Article>();
            }
        }

        public async Task<Article?> ObtenirParIdAsync(int id)
        {
            try
            {
                return await _context.Articles.FindAsync(id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la récupération de l'article: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> AjouterAsync(Article article)
        {
            try
            {
                article.DateCreation = DateTime.Now;
                _context.Articles.Add(article);
                //enregistre les changements faits sur le DbContext
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de l'ajout: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ModifierAsync(Article article)
        {
            try
            {
                var articleExistant = await _context.Articles.FindAsync(article.Id);
                if (articleExistant == null)
                    return false;

                articleExistant.Nom = article.Nom;
                articleExistant.Description = article.Description;
                articleExistant.Prix = article.Prix;
                articleExistant.Quantite = article.Quantite;
                //enregistre les changements faits sur le DbContext
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la modification: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SupprimerAsync(int id)
        {
            try
            {
                var article = await _context.Articles.FindAsync(id);
                if (article == null)
                    return false;

                _context.Articles.Remove(article);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la suppression: {ex.Message}");
                return false;
            }
        }
        
        // Dans ArticleRepository
        public async Task<bool> MettreAJourQuantiteAsync(int id, int quantite)
        {
            try
            {
                var article = await _context.Articles.FindAsync(id);
                if (article == null)
                    return false;

                article.Quantite = quantite;
                //enregistre les changements faits sur le DbContext la BD 
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la mise à jour de la quantité: {ex.Message}");
                return false;
            }
        }
    }

}