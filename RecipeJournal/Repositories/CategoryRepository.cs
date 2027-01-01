using Microsoft.JSInterop;
using RecipeJournal.Interfaces;
using RecipeJournal.Models;

namespace RecipeJournal.Repositories;

public class CategoryRepository
    : IndexedDbRepository<Category>,
      ICategoryRepository
{
    public CategoryRepository(IJSRuntime js)
        : base(js, "categories")
    {
    }
}
