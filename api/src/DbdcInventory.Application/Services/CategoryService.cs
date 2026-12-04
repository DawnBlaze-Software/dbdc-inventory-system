using DbdcInventory.Application.DTOs.Categories;
using DbdcInventory.Application.Interfaces.Repositories;
using DbdcInventory.Application.Interfaces.Services;
using DbdcInventory.Domain.Entities;
using DbdcInventory.Domain.Exceptions;

namespace DbdcInventory.Application.Services;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    public async Task<IEnumerable<CategoryResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var categories = await categoryRepository.GetAllAsync(ct);
        return categories.Select(MapToResponse);
    }

    public async Task<CategoryResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, ct);
        return category is null ? null : MapToResponse(category);
    }

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken ct = default)
    {
        if (await categoryRepository.NameExistsAsync(request.Name, cancellationToken: ct))
            throw new DomainException($"Category '{request.Name}' already exists.");

        var category = new Category(request.Name, request.Description);
        await categoryRepository.AddAsync(category, ct);
        return MapToResponse(category);
    }

    public async Task<CategoryResponse> UpdateAsync(Guid id, CreateCategoryRequest request, CancellationToken ct = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, ct)
            ?? throw new DomainException($"Category '{id}' not found.");

        if (await categoryRepository.NameExistsAsync(request.Name, id, ct))
            throw new DomainException($"Category '{request.Name}' already exists.");

        category.Update(request.Name, request.Description);
        await categoryRepository.UpdateAsync(category, ct);
        return MapToResponse(category);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var category = await categoryRepository.GetByIdAsync(id, ct)
            ?? throw new DomainException($"Category '{id}' not found.");

        category.SoftDelete();
        await categoryRepository.UpdateAsync(category, ct);
    }

    private static CategoryResponse MapToResponse(Category c) =>
        new(c.Id, c.Name, c.Description, c.CreatedAt);
}
