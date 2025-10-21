namespace Practica_moneyTransac.Entities;

public class UserEntity
{
    public int UserId { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }

    public ICollection<ServiceEntity>? Services { get; set; }
    public ICollection<TransactionEntity>? Transactions { get; set; }
}
