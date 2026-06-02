using AutoMapper;
using GeekShopping.ProductAPI.Data.DTOs;
using GeekShopping.ProductAPI.Models;
using GeekShopping.ProductAPI.Models.Context;
using GeekShopping.ProductAPI.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace GeekShopping.ProductAPI.Repository;

public class ProductRepository : IProductRepository
{
    private readonly IMapper _mapper;
    private readonly MySQLContext _context;

    public ProductRepository(IMapper mapper, MySQLContext context)
    {
        _mapper = mapper;
        _context = context;
    }

    public async Task<IEnumerable<ProductDTO>> FindAll()
    {
        return _mapper.Map<IEnumerable<ProductDTO>>(await _context.Products.ToListAsync());
    }

    public async Task<ProductDTO> FindById(int id)
    {
        return _mapper.Map<ProductDTO>(await _context.Products.FirstOrDefaultAsync(t => t.Id == id));
    }

    public async Task<ProductDTO> Create(ProductDTO dto)
    {
        var product = _mapper.Map<Product>(dto);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return _mapper.Map<ProductDTO>(product);
    }

    public async Task<ProductDTO> Update(ProductDTO dto)
    {
        var product = _mapper.Map<Product>(dto);
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
        return _mapper.Map<ProductDTO>(product);
    }
    public async Task<bool> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product is null)
            return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return true;
    }

}
