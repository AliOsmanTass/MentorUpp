using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly AppDbContext _context;

    public ReviewRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Review?> GetByIdAsync(Guid id)
        => await _context.Reviews
            .Include(r => r.Mentee)
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<IEnumerable<Review>> GetAllAsync()
        => await _context.Reviews
            .Include(r => r.Mentor).ThenInclude(m => m.User)
            .Include(r => r.Mentee)
            .ToListAsync();

    public async Task<IEnumerable<Review>> GetByMentorIdAsync(Guid mentorId)
        => await _context.Reviews
            .Include(r => r.Mentee)
            .Where(r => r.MentorId == mentorId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public async Task AddAsync(Review review)
    {
        await _context.Reviews.AddAsync(review);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Review review)
    {
        _context.Reviews.Update(review);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review != null)
        {
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
        }
    }
}
