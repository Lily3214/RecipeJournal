using Microsoft.JSInterop;
using RecipeJournal.Interfaces;
using RecipeJournal.Models;

namespace RecipeJournal.Repositories;

public class RecipeEntryRepository
    : IndexedDbRepository<RecipeEntry>,
      IRecipeEntryRepository
{
    public RecipeEntryRepository(IJSRuntime js)
        : base(js, "recipeEntries")
    {
    }

    public async Task<List<RecipeEntry>> GetByRecipeIdAsync(
        Guid recipeId)
    {
        return await GetByIndexAsync(
            "recipeId",
            recipeId);
    }
}
