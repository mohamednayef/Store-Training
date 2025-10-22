using Store.G01.Services.Abstractions.Products;

namespace Store.G01.Services.Abstractions;

public interface IServiceManager
{
    IProductService ProductService { get; }
}