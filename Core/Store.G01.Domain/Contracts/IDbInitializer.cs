namespace Store.G01.Domain.Contracts;

public interface IDbInitializer
{
    Task InitializeAsync();
}