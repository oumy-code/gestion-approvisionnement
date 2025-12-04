using Microsoft.AspNetCore.Mvc;
using Models;
using Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Controllers
{
    public class ApprovisionnementController : Controller
    {
        private readonly IApprovisionnementService _service;
        private const int PageSize = 5; // 5 éléments par page

        public ApprovisionnementController(IApprovisionnementService service)
        {
            _service = service;
        }

        // GET: Approvisionnement/Lister
        public async Task<IActionResult> Lister(DateTime? dateDebut, DateTime? dateFin, int page = 1)
        {
            var approvisionnements = await _service.ListerApprovisionnementsAsync();

            // Filtrage par date
            if (dateDebut.HasValue)
                approvisionnements = approvisionnements.Where(a => a.DateApprovisionnement >= dateDebut.Value).ToList();
            if (dateFin.HasValue)
                approvisionnements = approvisionnements.Where(a => a.DateApprovisionnement <= dateFin.Value).ToList();

            // Pagination
            int totalItems = approvisionnements.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            var model = approvisionnements
                .OrderByDescending(a => a.DateApprovisionnement)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.DateDebut = dateDebut?.ToString("yyyy-MM-dd");
            ViewBag.DateFin = dateFin?.ToString("yyyy-MM-dd");

            // Filtres par fournisseur et article (désactivés pour l'instant)
            ViewBag.Fournisseurs = await _service.ListerFournisseursAsync();
            ViewBag.Articles = await _service.ListerArticlesAsync();

            return View(model);
        }

        // GET: Approvisionnement/Creer
        public async Task<IActionResult> Creer()
        {
            ViewBag.Fournisseurs = await _service.ListerFournisseursAsync();
            ViewBag.Articles = await _service.ListerArticlesAsync();
            return View();
        }

        // POST: Approvisionnement/Creer
        [HttpPost]
        public async Task<IActionResult> Creer(int fournisseurId, string reference, string observation, int[] articleIds, int[] quantites)
        {
            if (articleIds == null || quantites == null || articleIds.Length != quantites.Length)
            {
                ModelState.AddModelError("", "Le nombre d'articles et de quantités doit correspondre.");
                ViewBag.Fournisseurs = await _service.ListerFournisseursAsync();
                ViewBag.Articles = await _service.ListerArticlesAsync();
                return View();
            }

            // Récupération des articles depuis la base
            var articlesEnBase = await _service.ListerArticlesAsync();

            var appro = new Approvisionnement
            {
                FournisseurId = fournisseurId,
                Reference = reference,
                Observation = observation,
                Statut = StatutApprovisionnement.Recu,
                DateApprovisionnement = DateTime.Now,
                Articles = articleIds.Select((id, index) =>
                {
                    var article = articlesEnBase.FirstOrDefault(a => a.Id == id);
                    return new ApprovisionnementArticle
                    {
                        ArticleId = id,
                        Quantite = quantites[index],
                        PrixUnitaire = article?.PrixUnitaire ?? 0
                    };
                }).ToList()
            };

            await _service.AjouterApprovisionnementAsync(appro);
            return RedirectToAction("Lister");
        }
    }
}
