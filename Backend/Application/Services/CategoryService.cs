using AutoMapper;
using Domain.DTOs;
using Domain.Entities;
using Domain.Repositories;
using Domain.Services;

namespace Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<CategoryResponseDto>>(categories);
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(Guid id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        return category == null ? null : _mapper.Map<CategoryResponseDto>(category);
    }

    public async Task<CategoryResponseDto> CreateAsync(CategoryDto dto)
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = dto.Name.Trim()
        };

        await _categoryRepository.AddAsync(category);
        return _mapper.Map<CategoryResponseDto>(category);
    }

    public async Task DeleteAsync(Guid id)
    {
        var exists = await _categoryRepository.ExistsAsync(id);
        if (!exists)
            throw new Exception("Kategori bulunamadı.");

        await _categoryRepository.DeleteAsync(id);
    }
}
