
namespace ECommerce.Admin.Models.Comment;

public class CommentListViewModel
{
    public List<CommentListItemViewModel> Comments { get; set; } = new();
}

public class CommentListItemViewModel
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int UserId { get; set; }

    public string UserEmail { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;

    public int StarCount { get; set; }

    public bool IsConfirmed { get; set; }

    public DateTime CreatedAt { get; set; }
}

