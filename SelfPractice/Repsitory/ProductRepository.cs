using AutoMapper;
using SelfPractice.DataAccessLayer;
using SelfPractice.Modals;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace SelfPractice.Repsitory
{
    public class ProductRepository : IProductRepository
    {
        private readonly SelfDbContext selfDbContext;
        private readonly IMapper mapper;

        public ProductRepository(SelfDbContext selfDbContext, IMapper mapper)
        {
            this.selfDbContext = selfDbContext;
            this.mapper = mapper;
        }

        public async Task<bool> AddProduct(ProductDBModals model)
        {
            // Corrected mapping to map ProductDBModals to ProductDBModals instead of ProductUIModel
            var existingProduct = selfDbContext.ProductDB.FirstOrDefault(p => p.Id == model.Id);
            if (existingProduct == null)
            {
                if (model.ProductImage != null)
                {
                    string uniqueFileName = model.Photo.FileName;

                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        model.Photo.CopyTo(fileStream);
                    }

                    model.ProductImage = "uploads/" + uniqueFileName;
                }

                selfDbContext.ProductDB.Add(model);
                await selfDbContext.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteProductById(int id)
        {
            var productEntity = await selfDbContext.ProductDB.FindAsync(id);
            if (productEntity != null)
            {
                selfDbContext.ProductDB.Remove(productEntity);
                var result = await selfDbContext.SaveChangesAsync();
                return result > 0;
            }
            return false;
        }

        public async Task<List<ProductDBModals>> GetAllProduct()
        {
            var productEntities = await selfDbContext.ProductDB.ToListAsync();
            return mapper.Map<List<ProductDBModals>>(productEntities);
        }

        public async Task<ProductDBModals> GetProductByID(int id)
        {
            var productEntity = await selfDbContext.ProductDB.FindAsync(id);
            return mapper.Map<ProductDBModals>(productEntity);
        }

        public async Task<bool> UpdateProduct(int id, ProductDBModals productDBModals)
        {
            var productEntity = await selfDbContext.ProductDB.FindAsync(id);
            if (productEntity != null)
            {
                mapper.Map(productDBModals, productEntity);
                var result = await selfDbContext.SaveChangesAsync();
                return result > 0;
            }
            return false;
        }
    }
}

