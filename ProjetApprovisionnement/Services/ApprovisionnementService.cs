using Data;
using Microsoft.EntityFrameworkCore;
using Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class ApprovisionnementService : IApprovisionnementService
    {
        private readonly ApplicationDbContext _context;

        public ApprovisionnementService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Fournisseur>> ListerFournisseursAsync()
        {
            return await _context.Fournisseurs.ToListAsync();
        }

        public async Task<List<Article>> ListerArticlesAsync()
        {
            return await _context.Articles.ToListAsync();
        }

        public async Task AjouterApprovisionnementAsync(Approvisionnement approvisionnement)
        {
            _context.Approvisionnements.Add(approvisionnement);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Approvisionnement>> ListerApprovisionnementsAsync()
        {
            return await _context.Approvisionnements
                .Include(a => a.Fournisseur)
                .Include(a => a.Articles)
                    .ThenInclude(aa => aa.Article)
                .ToListAsync();
        }
    }
}
