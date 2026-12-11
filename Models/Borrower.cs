using System.ComponentModel.DataAnnotations;
namespace InventoryMvcApp.Models;

public class Borrower
{
    public int Id { get; set; }
    [Required] public string FullName { get; set; } = "";
    [Required] public string IdNumber { get; set; } = "";
    public List<BorrowRecord> BorrowRecords { get; set; } = new();
}
