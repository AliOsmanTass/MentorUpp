using Domain.DTOs;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MentorRepository : IMentorRepository
{
    private readonly AppDbContext _context;

    public MentorRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Mentor?> GetByIdAsync(Guid id)
        => await _context.Mentors
            .Include(m => m.User)
            .Include(m => m.MentorCategories)
                .ThenInclude(mc => mc.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

    public async Task<Mentor?> GetByUserIdAsync(Guid userId)
        => await _context.Mentors
            .Include(m => m.User)
            .FirstOrDefaultAsync(m => m.UserId == userId);

    public async Task<IEnumerable<Mentor>> GetAllAsync()
        => await _context.Mentors
            .Include(m => m.User)
            .Include(m => m.MentorCategories)
                .ThenInclude(mc => mc.Category)
            .ToListAsync();

    public async Task<IEnumerable<Mentor>> GetApprovedMentorsAsync()
        => await _context.Mentors
            .Include(m => m.User)
            .Include(m => m.MentorCategories)
                .ThenInclude(mc => mc.Category)
            .Where(m => m.Approved)
            .ToListAsync();

    public async Task<PagedResult<Mentor>> SearchAsync(MentorSearchDto search)
    {
        var query = _context.Mentors
            .AsNoTracking()
            .Include(m => m.User)
            .Include(m => m.MentorCategories)
                .ThenInclude(mc => mc.Category)
            .Include(m => m.Reviews)
            .Include(m => m.Slots)
            .Where(m => m.Approved)
            .AsQueryable();

        if (search.CategoryIds != null && search.CategoryIds.Count > 0)
        {
            query = query.Where(m => m.MentorCategories.Any(mc => search.CategoryIds.Contains(mc.CategoryId)));
        }

        if (search.ExperienceLevel.HasValue)
        {
            query = query.Where(m => m.ExperienceLevel == search.ExperienceLevel.Value);
        }

        if (search.MinPrice.HasValue)
        {
            query = query.Where(m => m.Price >= search.MinPrice.Value);
        }

        if (search.MaxPrice.HasValue)
        {
            query = query.Where(m => m.Price <= search.MaxPrice.Value);
        }

        if (search.MinRating.HasValue)
        {
            query = query.Where(m => m.Rating >= search.MinRating.Value);
        }

        if (search.MaxRating.HasValue)
        {
            query = query.Where(m => m.Rating <= search.MaxRating.Value);
        }

        if (search.OnlyAvailableSlots)
        {
            var startFrom = search.SlotStartFrom ?? DateTime.UtcNow;
            query = query.Where(m => m.Slots.Any(s =>
                s.Status == SlotStatus.Available &&
                s.StartTime >= startFrom &&
                (!search.SlotEndTo.HasValue || s.EndTime <= search.SlotEndTo.Value)));
        }

        var sortBy = search.SortBy?.Trim().ToLowerInvariant();
        var sortDirection = search.SortDirection?.Trim().ToLowerInvariant() ?? "asc";

        query = sortBy switch
        {
            "rating" => sortDirection == "desc"
                ? query.OrderByDescending(m => m.Rating).ThenBy(m => m.User.Name)
                : query.OrderBy(m => m.Rating).ThenBy(m => m.User.Name),
            "price" => sortDirection == "desc"
                ? query.OrderByDescending(m => m.Price).ThenBy(m => m.User.Name)
                : query.OrderBy(m => m.Price).ThenBy(m => m.User.Name),
            "name" => sortDirection == "desc"
                ? query.OrderByDescending(m => m.User.Name)
                : query.OrderBy(m => m.User.Name),
            _ => query.OrderBy(m => m.User.Name)
        };

        var page = search.Page <= 0 ? 1 : search.Page;
        var pageSize = search.PageSize <= 0 ? 10 : search.PageSize;
        if (pageSize > 100)
        {
            pageSize = 100;
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Mentor>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task AddAsync(Mentor mentor)
    {
        await _context.Mentors.AddAsync(mentor);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Mentor mentor)
    {
        _context.Mentors.Update(mentor);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var mentor = await _context.Mentors.FindAsync(id);
        if (mentor != null)
        {
            _context.Mentors.Remove(mentor);
            await _context.SaveChangesAsync();
        }
    }
}
