using AutoMapper;
using Store.G01.Domain.Contracts;
using Store.G01.Domain.Entities.Products;
using Store.G01.Services.Abstractions.Products;
using Store.G01.Shared.Dtos.Products;

namespace Store.G01.Services.Products;

public class ProductService(IUnitOfWork _unitOfWork, IMapper _mapper) : IProductService
{
    public async Task<IEnumerable<ProductResponse>> GetAllProductAsync()
    {
        var products = await _unitOfWork.GetRepository<int, Product>().GetAllAsync();
        var resutl = _mapper.Map<IEnumerable<ProductResponse>>(products);
        return resutl;
    }

    public async Task<ProductResponse> GetProductByIdAsync(int id)
    {
        var product = await _unitOfWork.GetRepository<int, Product>().GetAsync(id);
        return _mapper.Map<ProductResponse>(product);
    }

    public async Task<IEnumerable<BrandTypeResponse>> GetAllBrandsAsync()
    {
        var brands = await _unitOfWork.GetRepository<int, ProductBrand>().GetAllAsync();
        var result = _mapper.Map<IEnumerable<BrandTypeResponse>>(brands);
        return result;   
    }

    public async Task<IEnumerable<BrandTypeResponse>> GetAllTypesAsync()
    {
        var types = await _unitOfWork.GetRepository<int, ProductType>().GetAllAsync();
        var result = _mapper.Map<IEnumerable<BrandTypeResponse>>(types);
        return result;
    }
}