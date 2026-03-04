using Domain.Entities;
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
