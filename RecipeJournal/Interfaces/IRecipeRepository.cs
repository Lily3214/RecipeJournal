using RecipeJournal.Models;

namespace RecipeJournal.Interfaces;

public interface IRecipeRepository
{
    Task<List<Recipe>> GetAllAsync();

    Task<List<Recipe>> GetByCategoryIdAsync(Guid categoryId);

    Task<Recipe?> GetByIdAsync(Guid id);

    Task AddAsync(Recipe recipe);

    Task UpdateAsync(Recipe recipe);

    Task DeleteAsync(Guid id);
}
