using RecipeJournal.Interfaces;
using RecipeJournal.Models;

namespace RecipeJournal.Services;

public class RecipeService
{
    private readonly IRecipeRepository _repository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IRecipeEntryRepository _entryRepository;

    public RecipeService(
        IRecipeRepository repository,
        ICategoryRepository categoryRepository,
        IRecipeEntryRepository entryRepository)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
        _entryRepository = entryRepository;
    }

    public async Task<List<Recipe>> GetAllAsync()
    {
        var recipes = await _repository.GetAllAsync();

        return recipes
            .OrderBy(r => r.Name)
            .ToList();
    }

    public async Task<List<Recipe>> GetByCategoryIdAsync(
        Guid categoryId)
    {
        var recipes =
            await _repository.GetByCategoryIdAsync(categoryId);

        return recipes
            .OrderBy(r => r.Name)
            .ToList();
    }

    public async Task<Recipe?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task AddAsync(Recipe recipe)
    {
        await ValidateAsync(recipe);

        await _repository.AddAsync(recipe);
    }

    public async Task UpdateAsync(Recipe recipe)
    {
        await ValidateAsync(recipe);

        if (await _repository.GetByIdAsync(recipe.Id) == null)
        {
            throw new InvalidOperationException(
                "Recipe not found.");
        }

        await _repository.UpdateAsync(recipe);
    }

    public async Task DeleteAsync(Guid id)
    {
        var entries =
            await _entryRepository.GetByRecipeIdAsync(id);

        if (entries.Any())
        {
            throw new InvalidOperationException(
                "Delete the cooking entries for this recipe first.");
        }

        await _repository.DeleteAsync(id);
    }

    private async Task ValidateAsync(Recipe recipe)
    {
        if (string.IsNullOrWhiteSpace(recipe.Name))
        {
            throw new ArgumentException(
                "Recipe name is required.");
        }

        recipe.Name = recipe.Name.Trim();

        var category =
            await _categoryRepository.GetByIdAsync(recipe.CategoryId);

        if (category == null)
        {
            throw new ArgumentException(
                "Invalid category.");
        }
    }
}
