using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Context;

public static class DatabaseSeeder
{
    public static async Task SeedCategoriesAsync(AppDbContext context)
    {
        if (await context.Categories.AnyAsync())
            return;

        var categories = new List<Category>
        {
            new() { Id = Guid.NewGuid(), Name = "Software Development" },
            new() { Id = Guid.NewGuid(), Name = "Data Science & Machine Learning" },
            new() { Id = Guid.NewGuid(), Name = "Web Development" },
            new() { Id = Guid.NewGuid(), Name = "Mobile Development" },
            new() { Id = Guid.NewGuid(), Name = "DevOps & Cloud" },
            new() { Id = Guid.NewGuid(), Name = "Cybersecurity" },
            new() { Id = Guid.NewGuid(), Name = "UI/UX Design" },
            new() { Id = Guid.NewGuid(), Name = "Product Management" },
            new() { Id = Guid.NewGuid(), Name = "Entrepreneurship" },
            new() { Id = Guid.NewGuid(), Name = "Career Coaching" },
        };

        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();
    }
}
