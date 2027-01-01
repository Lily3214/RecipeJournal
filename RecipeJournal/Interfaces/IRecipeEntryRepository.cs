using RecipeJournal.Models;

namespace RecipeJournal.Interfaces;

public interface IRecipeEntryRepository
{
    Task<List<RecipeEntry>> GetAllAsync();

    Task<List<RecipeEntry>> GetByRecipeIdAsync(Guid recipeId);

    Task<RecipeEntry?> GetByIdAsync(Guid id);

    Task AddAsync(RecipeEntry entry);

    Task UpdateAsync(RecipeEntry entry);

    Task DeleteAsync(Guid id);
}
