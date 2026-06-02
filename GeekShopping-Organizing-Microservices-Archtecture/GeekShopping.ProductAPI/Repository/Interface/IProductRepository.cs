using GeekShopping.ProductAPI.Data.DTOs;

namespace GeekShopping.ProductAPI.Repository.Interface;

public interface IProductRepository
{
    Task<IEnumerable<ProductDTO>> FindAll();
    Task<ProductDTO> FindById(int id);
    Task<ProductDTO> Create(ProductDTO dto);
    Task<ProductDTO> Update(ProductDTO dto);
    Task<bool> Delete(int id);
}
