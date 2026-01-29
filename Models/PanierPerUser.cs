namespace IdentityTP.Models;

public class PanierParUser
{
    public Guid Id { get; set; }

    public string UserID { get; set; } = "";   // FK to AspNetUsers.Id

    public Guid ProduitId { get; set; }        // FK to Produit.Id
    public Produit? Produit { get; set; }      // Navigation
}