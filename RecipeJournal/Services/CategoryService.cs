using RecipeJournal.Interfaces;
using RecipeJournal.Models;

namespace RecipeJournal.Services;

public class CategoryService
{
    private readonly ICategoryRepository _repository;
    private readonly IRecipeRepository _recipeRepository;

    public CategoryService(
        ICategoryRepository repository,
        IRecipeRepository recipeRepository)
    {
        _repository = repository;
        _recipeRepository = recipeRepository;
    }

    public async Task<List<Category>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();

        return categories
            .OrderBy(c => c.Name)
            .ToList();
    }

    public async Task<Category?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task AddAsync(Category category)
    {
        Validate(category);

        await _repository.AddAsync(category);
    }

    public async Task UpdateAsync(Category category)
    {
        Validate(category);

        if (await _repository.GetByIdAsync(category.Id) == null)
        {
            throw new InvalidOperationException(
                "Category not found.");
        }

        await _repository.UpdateAsync(category);
    }

    public async Task DeleteAsync(Guid id)
    {
        var recipes =
            await _recipeRepository.GetByCategoryIdAsync(id);

        if (recipes.Any())
        {
            throw new InvalidOperationException(
                "Delete the recipes in this category first.");
        }

        await _repository.DeleteAsync(id);
    }

    private static void Validate(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
        {
            throw new ArgumentException(
                "Category name is required.");
        }

        category.Name = category.Name.Trim();
    }
}
