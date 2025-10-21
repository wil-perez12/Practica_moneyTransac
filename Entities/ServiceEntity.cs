namespace Practica_moneyTransac.Entities;

public class ServiceEntity
{
    public int ServiceId { get; set; }
    public int UserId { get; set; }
    public string? NameService { get; set; }
    public string? Type { get; set; }

    public UserEntity? User { get; set; }
}
