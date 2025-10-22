using GestionArticles.Models;              // Contient la classe Article et PanierItem
using System.Collections.ObjectModel;      // Permet d’utiliser ObservableCollection (collection observable par la vue)

namespace GestionArticles.ViewModels
{
    //ViewModel responsable de la gestion du panier (liste des articles ajoutés par l’utilisateur)
    public class PanierViewModel
    {
        // Liste observable des articles du panier
        // Quand la collection change, la vue est automatiquement mise à jour (utile pour lier à une interface)
        public ObservableCollection<PanierItem> Items { get; set; } = new();

        //Nombre total d’articles dans le panier (somme des quantités)
        // C’est une propriété calculée à la volée (pas stockée)
        public int NombreArticles => Items.Sum(i => i.Quantite);

        //Montant total du panier = somme des (prix × quantité)
        public decimal Total => Items.Sum(i => i.Total);

        //Charge le panier à partir d’une liste d’items (souvent chargée depuis un fichier JSON ou localStorage)
        public void ChargerDepuisJson(List<PanierItem> items)
        {
            //on remplie la liste obseravle du panier depuis panier actuel
            Items.Clear(); // Vide le panier actuel
            foreach (var item in items)
            {
                Items.Add(item); // Ajoute chaque élément reçu dans la collection observable
            }
        }

        //Retourne la liste du panier au format List (utilisée pour sauvegarde JSON par exemple)
        public List<PanierItem> ObtenirPourJson()
        {
            //on recupere la liste de panier
            return Items.ToList();
        }

        //Ajoute un article au panier (ou augmente sa quantité s’il est déjà présent)
        public void AjouterArticle(Article article, int quantite = 1)
        {
            // Vérifie si l’article est déjà présent dans le panier
            var itemExistant = Items.FirstOrDefault(i => i.ArticleId == article.Id);

            if (itemExistant != null)
            {
                // Si l’article existe déjà, on augmente la quantité
                itemExistant.Quantite += quantite;
            }
            else
            {
                // Sinon, on crée un nouvel élément de panier
                Items.Add(new PanierItem
                {
                    ArticleId = article.Id,
                    Nom = article.Nom,
                    Prix = article.Prix,
                    Quantite = quantite
                });
            }
        }

        //Modifie la quantité d’un article spécifique
        public void ModifierQuantite(int articleId, int nouvelleQuantite)
        {
            //on recherche les aricles dans la liste des articles de panier 
            var item = Items.FirstOrDefault(i => i.ArticleId == articleId);

            if (item != null)
            {
                //si nouvvel quantite est 0 on elimine article depuis liste de panier 
                if (nouvelleQuantite <= 0)
                {
                    // Si la quantité devient 0 ou négative → on supprime l’article du panier
                    Items.Remove(item);
                }
                else
                {
                    // Sinon, on met simplement à jour la quantité
                    item.Quantite = nouvelleQuantite;
                }
            }
        }

        //Supprime complètement un article du panier
        public void SupprimerArticle(int articleId)
        {
            var item = Items.FirstOrDefault(i => i.ArticleId == articleId);
            if (item != null)
            {
                Items.Remove(item);
            }
        }

        //Vide complètement le panier
        public void Vider()
        {
            Items.Clear();
        }
    }
}
