
namespace ECommerce.Web.ViewModels;

public class ProductCommentViewModel
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string Text { get; set; } = string.Empty;

    public byte StarCount { get; set; }

    public DateTime CreatedAt { get; set; }
}

