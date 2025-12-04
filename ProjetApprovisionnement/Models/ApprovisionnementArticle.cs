namespace Models{
public class ApprovisionnementArticle
{
    public int Id { get; set; }

    public int ApprovisionnementId { get; set; }
    public Approvisionnement Approvisionnement { get; set; }

    public int ArticleId { get; set; }
    public Article Article { get; set; }

    public int Quantite { get; set; }
    public decimal PrixUnitaire { get; set; }

    public decimal Montant => PrixUnitaire * Quantite;
}
}
