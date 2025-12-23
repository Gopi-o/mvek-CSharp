namespace GuestBook.Models;

public class IndexViewModel
{
    public IEnumerable<Review> Reviews { get; set; } = new List<Review>();
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
}