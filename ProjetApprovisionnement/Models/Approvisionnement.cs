using System;
using System.Collections.Generic;
namespace Models{
public class Approvisionnement
{
    public int Id { get; set; }
    public DateTime DateApprovisionnement { get; set; }
    public int FournisseurId { get; set; }
    public Fournisseur Fournisseur { get; set; }

    public string Reference { get; set; }
    public string Observation { get; set; }
    public StatutApprovisionnement Statut { get; set; } = StatutApprovisionnement.EnAttente;

    public List<ApprovisionnementArticle> Articles { get; set; }
}
}
