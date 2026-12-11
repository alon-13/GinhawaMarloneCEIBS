using System.ComponentModel.DataAnnotations;
namespace InventoryMvcApp.Models;

public class BorrowRecord
{
    public int Id { get; set; }
    public int BorrowerId { get; set; }
    public Borrower? Borrower { get; set; }
    public int EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }
    [Range(1, 500)]
    public int Quantity { get; set; } = 1;
    [DataType(DataType.Date)]
    public DateTime BorrowDate { get; set; } = DateTime.Today;
    public bool IsReturned { get; set; }
}
