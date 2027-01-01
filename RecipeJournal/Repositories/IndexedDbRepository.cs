using Microsoft.JSInterop;

namespace RecipeJournal.Repositories;

public abstract class IndexedDbRepository<T>
    where T : class
{
    private readonly IJSRuntime _js;
    private readonly string _storeName;

    protected IndexedDbRepository(
        IJSRuntime js,
        string storeName)
    {
        _js = js;
        _storeName = storeName;
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _js.InvokeAsync<List<T>>(
            "recipeDb.getAll",
            _storeName);
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _js.InvokeAsync<T?>(
            "recipeDb.getById",
            _storeName,
            id.ToString("D"));
    }

    public async Task AddAsync(T item)
    {
        await _js.InvokeVoidAsync(
            "recipeDb.add",
            _storeName,
            item);
    }

    public async Task UpdateAsync(T item)
    {
        await _js.InvokeVoidAsync(
            "recipeDb.update",
            _storeName,
            item);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _js.InvokeVoidAsync(
            "recipeDb.delete",
            _storeName,
            id.ToString("D"));
    }

    protected async Task<List<T>> GetByIndexAsync(
        string indexName,
        Guid id)
    {
        return await _js.InvokeAsync<List<T>>(
            "recipeDb.getByIndex",
            _storeName,
            indexName,
            id.ToString("D"));
    }
}
