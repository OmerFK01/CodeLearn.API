using CodeLearn.API.Data;
using CodeLearn.API.Models.Domain;
using CodeLearn.API.Repositories.Interfaces;

namespace CodeLearn.API.Repositories.Implementation
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;
        public CategoryRepository(ApplicationDbContext dbContext)
        {
            this._context = dbContext;
        }

        public async Task<Category> CreateAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();

            return category;
        }
    }
}
