using AutoMapper;
using Store.G01.Domain.Contracts;
using Store.G01.Services.Abstractions;
using Store.G01.Services.Abstractions.Products;
using Store.G01.Services.Products;

namespace Store.G01.Services;

public class ServiceManager(IUnitOfWork _unitOfWork, IMapper _mapper) : IServiceManager
{
    public IProductService ProductService { get; } = new ProductService(_unitOfWork, _mapper);
}