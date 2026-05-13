namespace KuyumcuApp.Models
{
    public class Gold
    {
        
    public int Id { get; set; }

   
    public string? UrunAd { get; set; } 

    // Örn: 14, 18, 22, 24 Ayar
    public int Ayar { get; set; } 

    // Altının net ağırlığı
    public decimal Gram { get; set; } 

    // Stok adedi
    public int Adet { get; set; }

    // Ürün açıklaması
    public string? Image {get; set;}
    public string? Description { get; set; }

    }
}