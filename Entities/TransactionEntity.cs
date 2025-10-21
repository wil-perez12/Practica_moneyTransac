namespace Practica_moneyTransac.Entities;

public class TransactionEntity
{
    public int TransactionId { get; set; }
    public int ServiceId { get; set; }
    public int UserId { get; set; }
    public string? Comment { get; set; }
    public DateOnly Date { get; set; }
    public decimal TotalAmount { get; set; }

    public UserEntity? User { get; set; }
    public ServiceEntity? Service { get; set; }
}
