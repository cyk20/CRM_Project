using CRM.Business.Interfaces;
using CRM.DataAccess.Repository;
using CRM.DTO.Product;
using CRM.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Business.Services
{
    public class ProductService: IProductService
    {
        private readonly IRepository<Product> _productRepository;

        public ProductService(IRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductReadDto> CreateAsync(ProductCreateDto dto)
        {
            var product = new Product
            {
                CategoryId = dto.CategoryId,
                ProductName = dto.ProductName,
                ProductDescription = dto.ProductDescription,
                UnitPrice = dto.UnitPrice,
                VatRate = dto.VatRate,
                IsActive = dto.IsActive,
            };

            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();

            return new ProductReadDto
            {
                Id = product.Id,
                CategoryId = dto.CategoryId,
                ProductName = dto.ProductName,
                ProductDescription = dto.ProductDescription,
                UnitPrice = dto.UnitPrice,
                VatRate = dto.VatRate,
                IsActive = dto.IsActive,
                CreatedDate = product.CreatedDate
            };
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
            {
                throw new KeyNotFoundException("Müşteri bulunamadı.");
            }

            _productRepository.Delete(product);
            await _productRepository.SaveChangesAsync();
        }

        public async Task<List<ProductReadDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();
            var result = new List<ProductReadDto>();

            foreach (var product in products)
            {
                result.Add(new ProductReadDto
                {
                    Id = product.Id,
                    CategoryId = product.CategoryId,
                    ProductName = product.ProductName,
                    ProductDescription = product.ProductDescription,
                    UnitPrice = product.UnitPrice,
                    VatRate = product.VatRate,
                    IsActive = product.IsActive,
                    CreatedDate = product.CreatedDate
                });
            }

            return result;
        }

        public async Task<ProductReadDto?> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product == null)
            {
                return null;
            }

            return new ProductReadDto
            {
                Id = product.Id,
                CategoryId = product.CategoryId,
                ProductName = product.ProductName,
                ProductDescription = product.ProductDescription,
                UnitPrice = product.UnitPrice,
                VatRate = product.VatRate,
                IsActive = product.IsActive,
                CreatedDate = product.CreatedDate
            };
        }

        public async Task UpdateAsync(ProductUpdateDto dto)
        {
            var product = await _productRepository.GetByIdAsync(dto.Id);

            if (product == null)
            {
                throw new KeyNotFoundException("Müşteri bulunamadı.");
            }

                product.Id = dto.Id;
                product.CategoryId = dto.CategoryId;
                product.ProductName = dto.ProductName;
                product.ProductDescription = dto.ProductDescription;
                product.UnitPrice = dto.UnitPrice;
                product.VatRate = dto.VatRate;
                product.IsActive = dto.IsActive;
                product.CreatedDate = dto.CreatedDate;

            _productRepository.Update(product);
            await _productRepository.SaveChangesAsync();
        }
    }
}
