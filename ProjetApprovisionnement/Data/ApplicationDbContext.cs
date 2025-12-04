using Microsoft.EntityFrameworkCore;
using Models;
using System;

namespace Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Fournisseur> Fournisseurs { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<Approvisionnement> Approvisionnements { get; set; }
        public DbSet<ApprovisionnementArticle> ApprovisionnementArticles { get; set; }

        // Constructeur vide pour EF
        public ApplicationDbContext() { }

        // Constructeur avec options pour DI
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Valeurs par défaut pour fournisseurs
            modelBuilder.Entity<Fournisseur>().HasData(
                new Fournisseur { Id = 1, Nom = "Fournisseur A", Telephone = "77 123 45 67", Adresse = "Dakar", Email = "contact@fournisseura.com" },
                new Fournisseur { Id = 2, Nom = "Fournisseur B", Telephone = "77 987 65 43", Adresse = "Thiès", Email = "contact@fournisseurb.com" }
            );

            // Valeurs par défaut pour articles
            modelBuilder.Entity<Article>().HasData(
                new Article { Id = 1, Designation = "Article X", PrixUnitaire = 100, Categorie = "Catégorie 1" },
                new Article { Id = 2, Designation = "Article Y", PrixUnitaire = 200, Categorie = "Catégorie 2" }
            );
        }

        // Connexion MySQL intégrée
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql(
                    "server=localhost;database=GestionApprovisionnementDb;user=root;password=;",
                    new MySqlServerVersion(new Version(8, 0, 36))
                );
            }
        }
    }
}
