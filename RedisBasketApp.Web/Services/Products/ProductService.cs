using Microsoft.EntityFrameworkCore;
using RedisBasketApp.Web.Context;
using RedisBasketApp.Web.DTOs.Products;
using RedisBasketApp.Web.Entities;

namespace RedisBasketApp.Web.Services.Products
{
    public class ProductService(AppDbContext _context) : IProductService
    {
        public async Task CreateAsync(CreateProductDto productDto)
        {
            var product = new Product
            {
                Name = productDto.Name,
                Description = productDto.Description,
                ImageUrl = productDto.ImageUrl,
                Price = productDto.Price
            };

            await _context.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            var product = await _context.Products.FindAsync(id);
            _context.Remove(product);
            await _context.SaveChangesAsync();
        }

        public async Task<List<ResultProductDto>> GetAllAsync()
        {
            var products = await _context.Products.ToListAsync();
            return products.Select(p => new ResultProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                ImageUrl = p.ImageUrl,
                Price = p.Price
            }).ToList();
        }

        public async Task<UpdateProductDto> GetByIdAsync(string id)
        {
            var product = await _context.Products.FindAsync(id);
            return new UpdateProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                Price = product.Price
            };
        }

        public async Task UpdateAsync(UpdateProductDto productDto)
        {
            var product = await _context.Products.FindAsync(productDto.Id);
            product.Name = productDto.Name;
            product.Description = productDto.Description;
            product.ImageUrl = productDto.ImageUrl;
            product.Price = productDto.Price;

            _context.Update(product);
            await _context.SaveChangesAsync();
        }
        
    }
}
