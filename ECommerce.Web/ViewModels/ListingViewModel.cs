
namespace ECommerce.Web.ViewModels;

public class ListingViewModel
{
    public List<ProductListItemViewModel> Products { get; set; } = new();

    public int TotalProductCount => Products.Count;
}
