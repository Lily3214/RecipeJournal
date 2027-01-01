using Microsoft.JSInterop;
using RecipeJournal.Interfaces;
using RecipeJournal.Models;

namespace RecipeJournal.Repositories;

public class RecipeRepository
    : IndexedDbRepository<Recipe>,
      IRecipeRepository
{
    public RecipeRepository(IJSRuntime js)
        : base(js, "recipes")
    {
    }

    public async Task<List<Recipe>> GetByCategoryIdAsync(
        Guid categoryId)
    {
        return await GetByIndexAsync(
            "categoryId",
            categoryId);
    }
}
