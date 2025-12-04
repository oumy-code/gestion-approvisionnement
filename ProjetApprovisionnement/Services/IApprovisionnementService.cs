using Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Services
{
    public interface IApprovisionnementService
    {
        Task<List<Fournisseur>> ListerFournisseursAsync();
        Task<List<Article>> ListerArticlesAsync();
        Task AjouterApprovisionnementAsync(Approvisionnement approvisionnement);
        Task<List<Approvisionnement>> ListerApprovisionnementsAsync();
    }
}
