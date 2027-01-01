using RecipeJournal.Interfaces;
using RecipeJournal.Models;

namespace RecipeJournal.Services;

public class RecipeEntryService
{
    private readonly IRecipeEntryRepository _repository;
    private readonly IRecipeRepository _recipeRepository;

    public RecipeEntryService(
        IRecipeEntryRepository repository,
        IRecipeRepository recipeRepository)
    {
        _repository = repository;
        _recipeRepository = recipeRepository;
    }

    public async Task<List<RecipeEntry>> GetAllAsync()
    {
        var entries = await _repository.GetAllAsync();

        return entries
            .OrderByDescending(e => e.Date)
            .ToList();
    }

    public async Task<List<RecipeEntry>> GetByRecipeIdAsync(
        Guid recipeId)
    {
        var entries =
            await _repository.GetByRecipeIdAsync(recipeId);

        return entries
            .OrderByDescending(e => e.Date)
            .ToList();
    }

    public async Task<RecipeEntry?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task AddAsync(RecipeEntry entry)
    {
        await ValidateAsync(entry);

        await _repository.AddAsync(entry);
    }

    public async Task UpdateAsync(RecipeEntry entry)
    {
        await ValidateAsync(entry);

        if (await _repository.GetByIdAsync(entry.Id) == null)
        {
            throw new InvalidOperationException(
                "Recipe entry not found.");
        }

        await _repository.UpdateAsync(entry);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }

    public RecipeEntry CopyEntry(RecipeEntry source)
    {
        return new RecipeEntry
        {
            Id = Guid.NewGuid(),
            RecipeId = source.RecipeId,
            Title = source.Title,
            Date = DateOnly.FromDateTime(DateTime.Now),
            Ingredients = source.Ingredients,
            Instructions = source.Instructions,
            Notes = string.Empty,
            Rating = null
        };
    }

    private async Task ValidateAsync(RecipeEntry entry)
    {
        if (string.IsNullOrWhiteSpace(entry.Title))
        {
            throw new ArgumentException(
                "Entry title is required.");
        }

        entry.Title = entry.Title.Trim();

        if (entry.Rating is < 1 or > 5)
        {
            throw new ArgumentException(
                "Rating must be between 1 and 5.");
        }

        var recipe =
            await _recipeRepository.GetByIdAsync(entry.RecipeId);

        if (recipe == null)
        {
            throw new ArgumentException(
                "Invalid recipe.");
        }
    }
}
