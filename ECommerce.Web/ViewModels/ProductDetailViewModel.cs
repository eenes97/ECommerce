using ECommerce.Web.ViewModels.Products;

namespace ECommerce.Web.ViewModels;

public class ProductDetailViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string? Details { get; set; }

    public byte StockAmount { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public bool Enabled { get; set; }

    // Ürüne ait görseller
    public List<string> ImageUrls { get; set; } = new();

    // Ana ürün görseli
    public string MainImageUrl =>
        ImageUrls.FirstOrDefault()
        ?? "/ogani/img/product/details/product-details-1.jpg";

    // Ürüne ait onaylanmış yorumlar
    public List<ProductCommentViewModel> Comments { get; set; } = new();

    // Toplam onaylanmış yorum sayısı
    public int CommentCount => Comments.Count;

    // Yeni yorum oluşturma formu
    public ECommerce.Web.ViewModels.Products.ProductCommentViewModel NewComment { get; set; } = new();
}