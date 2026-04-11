using Blazor.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;
using System;

namespace Blazor.DAO
{
    public class CategoryRepository
    {
        private readonly AppDbContextContext _context;
        public CategoryRepository(AppDbContextContext context) => _context = context;

        public List<Category> GetAllCategories() => _context.Categories.ToList();

        public async Task<Category> CreateCategory(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return category;
        }
    }
}