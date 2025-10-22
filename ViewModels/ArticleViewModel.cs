// Importation des namespaces nécessaires
using GestionArticles.Models;              // Contient la classe Article (le modèle de données)
using GestionArticles.Data.Repository;     // Contient le repository pour accéder à la base de données
using System.Collections.ObjectModel;      // Fournit la classe ObservableCollection (utile pour le data-binding dans Blazor)

namespace GestionArticles.ViewModels
{
    // 🧠 Le ViewModel fait le lien entre la Vue (interface) et le Modèle (données)
    public class ArticleViewModel
    {
        // Référence au repository pour communiquer avec la base de données
        private readonly IArticleRepository _articleRepository;

        // Liste observable d'articles — quand elle change, la vue se met à jour automatiquement
        //les artcles recu depuis db dans L'affichage on les mettre ici 
        public ObservableCollection<Article> Articles { get; set; } = new();

        // Article actuellement en cours d'ajout ou de modification (lié au formulaire)
        public Article ArticleEnEdition { get; set; } = new();

        // Indique si le formulaire d’ajout/édition doit être affiché dans la vue
        public bool AfficherFormulaire { get; set; } = false;

        // Indique si on est en mode édition (true) ou en mode ajout (false)
        public bool EstEnModeEdition { get; set; } = false;

        // 🔧 Constructeur : on injecte le repository (principe de l'injection de dépendances)
        public ArticleViewModel(IArticleRepository articleRepository)
        {
            _articleRepository = articleRepository;
        }

        // 🔁 Charge tous les articles depuis la base de données
        public async Task ChargerArticlesAsync()
        {
            var articles = await _articleRepository.ObtenirTousAsync(); // Appel au repository

            Articles.Clear(); // Vide la liste actuelle
            foreach (var article in articles)
            {
                Articles.Add(article); // Ajoute chaque article dans la collection observable
            }
        }

        // ➕ Prépare le formulaire pour l’ajout d’un nouvel article
        public void PreparerNouvelArticle()
        {
            //on cree un nouveau article qui va stocker les info d'aricle ajouter 
            ArticleEnEdition = new Article();  // On crée un nouvel article vide
            AfficherFormulaire = true;         // On affiche le formulaire
            EstEnModeEdition = false;          // On est en mode AJOUT
        }

        // ✏️ Prépare le formulaire pour la modification d’un article existant
        public void PreparerEditionArticle(Article article)
        {
            // On copie les propriétés de l’article sélectionné dans un nouvel objet
            ArticleEnEdition = new Article
            {
                Id = article.Id,
                Nom = article.Nom,
                Description = article.Description,
                Prix = article.Prix,
                Quantite = article.Quantite,
                DateCreation = article.DateCreation
            };

            AfficherFormulaire = true;   // On affiche le même formulaire
            EstEnModeEdition = true;     // On est en mode ÉDITION
        }

        // 💾 Ajoute un nouvel article dans la base de données
        public async Task<bool> AjouterArticleAsync(Article article)
        {
            var resultat = await _articleRepository.AjouterAsync(article); // Appel au repository
            if (resultat)
                await ChargerArticlesAsync(); // Recharge la liste si l’ajout a réussi pour qu'on puise l'ajouter apres 
            return resultat;
        }

        // 📝 Modifie un article existant dans la base de données
        public async Task<bool> ModifierArticleAsync(Article article)
        {
            var resultat = await _articleRepository.ModifierAsync(article); // Appel au repository
            if (resultat)
                await ChargerArticlesAsync(); // Recharge la liste
            return resultat;
        }

        // ❌ Supprime un article par son identifiant
        public async Task<bool> SupprimerArticleAsync(int id)
        {
            var resultat = await _articleRepository.SupprimerAsync(id); // Appel au repository
            if (resultat)
                await ChargerArticlesAsync(); // Recharge la liste
            return resultat;
        }

        // 🔙 Annule l’ajout ou la modification et referme le formulaire
        public void AnnulerEdition()
        {
            ArticleEnEdition = new Article();  // Vide le formulaire
            AfficherFormulaire = false;        // Cache le formulaire
            EstEnModeEdition = false;          // Sort du mode édition
        }

        // ⚙️ Met à jour uniquement la quantité d’un article (utile pour la gestion de stock)
        public async Task<bool> MettreAJourQuantiteAsync(int id, int quantite)
        {
            var resultat = await _articleRepository.MettreAJourQuantiteAsync(id, quantite); // Appel au repository
            if (resultat)
                await ChargerArticlesAsync(); // Recharge la liste
            return resultat;
        }
    }
}
