using CodeLearn.API.Models.Domain;

namespace CodeLearn.API.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<Category> CreateAsync(Category category);
    }
}
