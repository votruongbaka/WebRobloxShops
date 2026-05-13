using System.ComponentModel.DataAnnotations;

public class CartItem
{
    [Key]
    public string ProductId { get; set; }
    public string ProductName { get; set; }
    public int Price { get; set; }
    public string Image { get; set; }
    public int Quantity { get; set; }
    public string UserEmail { get; set; }
}