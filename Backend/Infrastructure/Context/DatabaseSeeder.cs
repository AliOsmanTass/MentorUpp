using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Context;

/// <summary>
/// Uygulama ilk başladığında veritabanı boşsa sabit test verileri ekler.
/// Tüm ID'ler sabit (statik) olduğundan her çalıştırmada tutarlıdır.
/// </summary>
public static class DatabaseSeeder
{
    // ── Sabit ID'ler ─────────────────────────────────────────────────────

    #region Category IDs
    private static readonly Guid CatSoftwareDev      = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private static readonly Guid CatDataScience       = Guid.Parse("10000000-0000-0000-0000-000000000002");
    private static readonly Guid CatWebDev            = Guid.Parse("10000000-0000-0000-0000-000000000003");
    private static readonly Guid CatMobileDev         = Guid.Parse("10000000-0000-0000-0000-000000000004");
    private static readonly Guid CatDevOps            = Guid.Parse("10000000-0000-0000-0000-000000000005");
    private static readonly Guid CatCybersecurity     = Guid.Parse("10000000-0000-0000-0000-000000000006");
    private static readonly Guid CatUiUx              = Guid.Parse("10000000-0000-0000-0000-000000000007");
    private static readonly Guid CatProductMgmt       = Guid.Parse("10000000-0000-0000-0000-000000000008");
    private static readonly Guid CatEntrepreneurship  = Guid.Parse("10000000-0000-0000-0000-000000000009");
    private static readonly Guid CatCareerCoaching    = Guid.Parse("10000000-0000-0000-0000-000000000010");
    private static readonly Guid CatAiEngineering     = Guid.Parse("10000000-0000-0000-0000-000000000011");
    private static readonly Guid CatBlockchain        = Guid.Parse("10000000-0000-0000-0000-000000000012");
    private static readonly Guid CatGameDev           = Guid.Parse("10000000-0000-0000-0000-000000000013");
    private static readonly Guid CatDatabaseAdmin     = Guid.Parse("10000000-0000-0000-0000-000000000014");
    private static readonly Guid CatCloudArch         = Guid.Parse("10000000-0000-0000-0000-000000000015");
    private static readonly Guid CatAgile             = Guid.Parse("10000000-0000-0000-0000-000000000016");
    private static readonly Guid CatSystemDesign      = Guid.Parse("10000000-0000-0000-0000-000000000017");
    private static readonly Guid CatEmbedded          = Guid.Parse("10000000-0000-0000-0000-000000000018");
    private static readonly Guid CatFintech           = Guid.Parse("10000000-0000-0000-0000-000000000019");
    private static readonly Guid CatOpenSource        = Guid.Parse("10000000-0000-0000-0000-000000000020");
    #endregion

    #region Mentor User IDs
    private static readonly Guid UserMentor1  = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid UserMentor2  = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid UserMentor3  = Guid.Parse("20000000-0000-0000-0000-000000000003");
    private static readonly Guid UserMentor4  = Guid.Parse("20000000-0000-0000-0000-000000000004");
    private static readonly Guid UserMentor5  = Guid.Parse("20000000-0000-0000-0000-000000000005");
    private static readonly Guid UserMentor6  = Guid.Parse("20000000-0000-0000-0000-000000000006");
    private static readonly Guid UserMentor7  = Guid.Parse("20000000-0000-0000-0000-000000000007");
    private static readonly Guid UserMentor8  = Guid.Parse("20000000-0000-0000-0000-000000000008");
    private static readonly Guid UserMentor9  = Guid.Parse("20000000-0000-0000-0000-000000000009");
    private static readonly Guid UserMentor10 = Guid.Parse("20000000-0000-0000-0000-000000000010");
    #endregion

    #region Mentor Profile IDs
    private static readonly Guid MentorProfile1  = Guid.Parse("30000000-0000-0000-0000-000000000001");
    private static readonly Guid MentorProfile2  = Guid.Parse("30000000-0000-0000-0000-000000000002");
    private static readonly Guid MentorProfile3  = Guid.Parse("30000000-0000-0000-0000-000000000003");
    private static readonly Guid MentorProfile4  = Guid.Parse("30000000-0000-0000-0000-000000000004");
    private static readonly Guid MentorProfile5  = Guid.Parse("30000000-0000-0000-0000-000000000005");
    private static readonly Guid MentorProfile6  = Guid.Parse("30000000-0000-0000-0000-000000000006");
    private static readonly Guid MentorProfile7  = Guid.Parse("30000000-0000-0000-0000-000000000007");
    private static readonly Guid MentorProfile8  = Guid.Parse("30000000-0000-0000-0000-000000000008");
    private static readonly Guid MentorProfile9  = Guid.Parse("30000000-0000-0000-0000-000000000009");
    private static readonly Guid MentorProfile10 = Guid.Parse("30000000-0000-0000-0000-000000000010");
    #endregion

    #region Mentee User IDs
    private static readonly Guid UserMentee1  = Guid.Parse("40000000-0000-0000-0000-000000000001");
    private static readonly Guid UserMentee2  = Guid.Parse("40000000-0000-0000-0000-000000000002");
    private static readonly Guid UserMentee3  = Guid.Parse("40000000-0000-0000-0000-000000000003");
    private static readonly Guid UserMentee4  = Guid.Parse("40000000-0000-0000-0000-000000000004");
    private static readonly Guid UserMentee5  = Guid.Parse("40000000-0000-0000-0000-000000000005");
    private static readonly Guid UserMentee6  = Guid.Parse("40000000-0000-0000-0000-000000000006");
    private static readonly Guid UserMentee7  = Guid.Parse("40000000-0000-0000-0000-000000000007");
    private static readonly Guid UserMentee8  = Guid.Parse("40000000-0000-0000-0000-000000000008");
    private static readonly Guid UserMentee9  = Guid.Parse("40000000-0000-0000-0000-000000000009");
    private static readonly Guid UserMentee10 = Guid.Parse("40000000-0000-0000-0000-000000000010");
    #endregion

    // BCrypt hash of "123456" — tüm test kullanıcıları için aynı şifre
    private const string TestPasswordHash =
        "$2a$11$Dl7fLTvCUrafvqDvwnoKZOmCNuptjxon81d6we/3mRLBEnoMhtxPu";

    // ── Ana giriş noktası ─────────────────────────────────────────────

    public static async Task SeedAsync(AppDbContext context)
    {
        await SeedCategoriesAsync(context);
        await SeedUsersAndMentorsAsync(context);
        await SeedMenteesAsync(context);
        await SeedBookingsAsync(context);
    }

    // ── Kategoriler ───────────────────────────────────────────────────

    public static async Task SeedCategoriesAsync(AppDbContext context)
    {
        if (await context.Categories.AnyAsync())
            return;

        var categories = new List<Category>
        {
            new() { Id = CatSoftwareDev,     Name = "Software Development"         },
            new() { Id = CatDataScience,      Name = "Data Science & Machine Learning" },
            new() { Id = CatWebDev,           Name = "Web Development"              },
            new() { Id = CatMobileDev,        Name = "Mobile Development"           },
            new() { Id = CatDevOps,           Name = "DevOps & Cloud"               },
            new() { Id = CatCybersecurity,    Name = "Cybersecurity"                },
            new() { Id = CatUiUx,             Name = "UI/UX Design"                 },
            new() { Id = CatProductMgmt,      Name = "Product Management"           },
            new() { Id = CatEntrepreneurship, Name = "Entrepreneurship"             },
            new() { Id = CatCareerCoaching,   Name = "Career Coaching"              },
            new() { Id = CatAiEngineering,    Name = "AI Engineering"               },
            new() { Id = CatBlockchain,       Name = "Blockchain & Web3"            },
            new() { Id = CatGameDev,          Name = "Game Development"             },
            new() { Id = CatDatabaseAdmin,    Name = "Database Administration"      },
            new() { Id = CatCloudArch,        Name = "Cloud Architecture"           },
            new() { Id = CatAgile,            Name = "Agile & Scrum"                },
            new() { Id = CatSystemDesign,     Name = "System Design"                },
            new() { Id = CatEmbedded,         Name = "Embedded Systems"             },
            new() { Id = CatFintech,          Name = "Fintech"                      },
            new() { Id = CatOpenSource,       Name = "Open Source Contribution"     },
        };

        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();
    }

    // ── Mentor kullanıcıları + profilleri ─────────────────────────────

    private static async Task SeedUsersAndMentorsAsync(AppDbContext context)
    {
        if (await context.Users.AnyAsync(u => u.Role == UserRole.Mentor))
            return;

        // Kullanıcılar — şifre: Test1234!
        var mentorUsers = new List<User>
        {
            new() { Id = UserMentor1,  Name = "Ahmet Yılmaz",   Email = "mentor1@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentor },
            new() { Id = UserMentor2,  Name = "Zeynep Kaya",    Email = "mentor2@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentor },
            new() { Id = UserMentor3,  Name = "Mehmet Demir",   Email = "mentor3@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentor },
            new() { Id = UserMentor4,  Name = "Ayşe Çelik",     Email = "mentor4@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentor },
            new() { Id = UserMentor5,  Name = "Can Arslan",     Email = "mentor5@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentor },
            new() { Id = UserMentor6,  Name = "Elif Şahin",     Email = "mentor6@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentor },
            new() { Id = UserMentor7,  Name = "Burak Öztürk",   Email = "mentor7@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentor },
            new() { Id = UserMentor8,  Name = "Selin Aydın",    Email = "mentor8@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentor },
            new() { Id = UserMentor9,  Name = "Emre Koç",       Email = "mentor9@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentor },
            new() { Id = UserMentor10, Name = "Fatma Doğan",    Email = "mentor10@test.com", PasswordHash = TestPasswordHash, Role = UserRole.Mentor },
        };

        await context.Users.AddRangeAsync(mentorUsers);
        await context.SaveChangesAsync();

        // Mentor profilleri — tüm approved: true
        var mentorProfiles = new List<Mentor>
        {
            new()
            {
                Id = MentorProfile1, UserId = UserMentor1,
                Bio = "10 yıllık yazılım geliştirme deneyimiyle full-stack projeler üzerinde çalışıyorum. .NET ve React konularında mentorluk veriyorum.",
                Price = 250, ExperienceLevel = Level.Advanced, Rating = 4.8, Approved = true,
                CreatedAt = DateTime.UtcNow,
                MentorCategories = new List<MentorCategory>
                {
                    new() { Id = Guid.NewGuid(), CategoryId = CatSoftwareDev,  Level = Level.Advanced },
                    new() { Id = Guid.NewGuid(), CategoryId = CatWebDev,       Level = Level.Advanced },
                    new() { Id = Guid.NewGuid(), CategoryId = CatSystemDesign, Level = Level.Intermediate },
                }
            },
            new()
            {
                Id = MentorProfile2, UserId = UserMentor2,
                Bio = "Veri bilimi ve yapay zeka üzerine doktora yapmaktayım. Python, TensorFlow ve makine öğrenmesi projelerinde rehberlik ediyorum.",
                Price = 300, ExperienceLevel = Level.Advanced, Rating = 4.9, Approved = true,
                CreatedAt = DateTime.UtcNow,
                MentorCategories = new List<MentorCategory>
                {
                    new() { Id = Guid.NewGuid(), CategoryId = CatDataScience,   Level = Level.Advanced },
                    new() { Id = Guid.NewGuid(), CategoryId = CatAiEngineering, Level = Level.Advanced },
                }
            },
            new()
            {
                Id = MentorProfile3, UserId = UserMentor3,
                Bio = "5 yıllık iOS ve Android geliştirme tecrübem var. Swift, Kotlin ve React Native konularında yardımcı olabilirim.",
                Price = 200, ExperienceLevel = Level.Intermediate, Rating = 4.5, Approved = true,
                CreatedAt = DateTime.UtcNow,
                MentorCategories = new List<MentorCategory>
                {
                    new() { Id = Guid.NewGuid(), CategoryId = CatMobileDev, Level = Level.Advanced },
                    new() { Id = Guid.NewGuid(), CategoryId = CatWebDev,    Level = Level.Intermediate },
                }
            },
            new()
            {
                Id = MentorProfile4, UserId = UserMentor4,
                Bio = "AWS ve Azure sertifikalı cloud mimarı. CI/CD pipeline kurulumu ve Kubernetes yönetimi konularında uzmanım.",
                Price = 350, ExperienceLevel = Level.Advanced, Rating = 4.7, Approved = true,
                CreatedAt = DateTime.UtcNow,
                MentorCategories = new List<MentorCategory>
                {
                    new() { Id = Guid.NewGuid(), CategoryId = CatDevOps,    Level = Level.Advanced },
                    new() { Id = Guid.NewGuid(), CategoryId = CatCloudArch, Level = Level.Advanced },
                }
            },
            new()
            {
                Id = MentorProfile5, UserId = UserMentor5,
                Bio = "Siber güvenlik alanında penetrasyon testleri yapıyorum. Etik hacking ve güvenlik mimarisi üzerine rehberlik edebilirim.",
                Price = 400, ExperienceLevel = Level.Advanced, Rating = 4.6, Approved = true,
                CreatedAt = DateTime.UtcNow,
                MentorCategories = new List<MentorCategory>
                {
                    new() { Id = Guid.NewGuid(), CategoryId = CatCybersecurity, Level = Level.Advanced },
                    new() { Id = Guid.NewGuid(), CategoryId = CatSystemDesign,  Level = Level.Intermediate },
                }
            },
            new()
            {
                Id = MentorProfile6, UserId = UserMentor6,
                Bio = "Ürün yöneticisi olarak 7 yıldır SaaS şirketlerinde çalışıyorum. Roadmap oluşturma ve kullanıcı araştırması konularında mentor olabilirim.",
                Price = 280, ExperienceLevel = Level.Advanced, Rating = 4.4, Approved = true,
                CreatedAt = DateTime.UtcNow,
                MentorCategories = new List<MentorCategory>
                {
                    new() { Id = Guid.NewGuid(), CategoryId = CatProductMgmt, Level = Level.Advanced },
                    new() { Id = Guid.NewGuid(), CategoryId = CatAgile,       Level = Level.Advanced },
                    new() { Id = Guid.NewGuid(), CategoryId = CatUiUx,        Level = Level.Intermediate },
                }
            },
            new()
            {
                Id = MentorProfile7, UserId = UserMentor7,
                Bio = "Üç kez girişim kurdum, ikisini başarıyla sattım. Startup ekosistemi, yatırım alma ve büyüme stratejileri konularında koçluk yapıyorum.",
                Price = 450, ExperienceLevel = Level.Advanced, Rating = 4.9, Approved = true,
                CreatedAt = DateTime.UtcNow,
                MentorCategories = new List<MentorCategory>
                {
                    new() { Id = Guid.NewGuid(), CategoryId = CatEntrepreneurship, Level = Level.Advanced },
                    new() { Id = Guid.NewGuid(), CategoryId = CatProductMgmt,      Level = Level.Intermediate },
                    new() { Id = Guid.NewGuid(), CategoryId = CatFintech,          Level = Level.Intermediate },
                }
            },
            new()
            {
                Id = MentorProfile8, UserId = UserMentor8,
                Bio = "UI/UX tasarımcısı olarak fintech ve e-ticaret projelerinde çalıştım. Figma, kullanıcı testleri ve tasarım sistemleri konularında yardımcı olabilirim.",
                Price = 220, ExperienceLevel = Level.Intermediate, Rating = 4.3, Approved = true,
                CreatedAt = DateTime.UtcNow,
                MentorCategories = new List<MentorCategory>
                {
                    new() { Id = Guid.NewGuid(), CategoryId = CatUiUx,   Level = Level.Advanced },
                    new() { Id = Guid.NewGuid(), CategoryId = CatFintech, Level = Level.Beginner },
                }
            },
            new()
            {
                Id = MentorProfile9, UserId = UserMentor9,
                Bio = "Blockchain geliştirici olarak Ethereum ve Solana üzerinde DeFi projeleri geliştirdim. Solidity ve Web3.js konularında mentorluk yapıyorum.",
                Price = 380, ExperienceLevel = Level.Advanced, Rating = 4.7, Approved = true,
                CreatedAt = DateTime.UtcNow,
                MentorCategories = new List<MentorCategory>
                {
                    new() { Id = Guid.NewGuid(), CategoryId = CatBlockchain,    Level = Level.Advanced },
                    new() { Id = Guid.NewGuid(), CategoryId = CatSoftwareDev,   Level = Level.Intermediate },
                    new() { Id = Guid.NewGuid(), CategoryId = CatOpenSource,    Level = Level.Intermediate },
                }
            },
            new()
            {
                Id = MentorProfile10, UserId = UserMentor10,
                Bio = "Kariyer koçu ve yazılım mühendisi olarak mezunların sektöre geçişine yardımcı oluyorum. CV hazırlama, mülakat hazırlığı ve kariyer planlaması konularında destek veriyorum.",
                Price = 180, ExperienceLevel = Level.Beginner, Rating = 4.6, Approved = true,
                CreatedAt = DateTime.UtcNow,
                MentorCategories = new List<MentorCategory>
                {
                    new() { Id = Guid.NewGuid(), CategoryId = CatCareerCoaching, Level = Level.Advanced },
                    new() { Id = Guid.NewGuid(), CategoryId = CatSoftwareDev,    Level = Level.Beginner },
                }
            },
        };

        await context.Mentors.AddRangeAsync(mentorProfiles);
        await context.SaveChangesAsync();
    }

    // ── Bookings ──────────────────────────────────────────────────────

    private static async Task SeedBookingsAsync(AppDbContext context)
    {
        if (await context.Bookings.AnyAsync())
            return;

        var now = DateTime.UtcNow;

        var bookings = new List<Booking>
        {
            // Mentee1 — yaklaşan onaylı randevu
            new() {
                Id = Guid.NewGuid(), MentorId = MentorProfile1, MenteeId = UserMentee1,
                Status = BookingStatus.Approved,
                StartTime = now.AddDays(2).Date.AddHours(10),
                EndTime   = now.AddDays(2).Date.AddHours(11),
                Note = ".NET mimarisi hakkında konuşmak istiyorum.",
                CreatedAt = now.AddDays(-3),
            },
            // Mentee1 — yaklaşan bekleyen randevu
            new() {
                Id = Guid.NewGuid(), MentorId = MentorProfile3, MenteeId = UserMentee1,
                Status = BookingStatus.Pending,
                StartTime = now.AddDays(5).Date.AddHours(14),
                EndTime   = now.AddDays(5).Date.AddHours(15),
                Note = "React Native projemi değerlendirmek istiyorum.",
                CreatedAt = now.AddDays(-1),
            },
            // Mentee1 — geçmiş tamamlanmış randevu
            new() {
                Id = Guid.NewGuid(), MentorId = MentorProfile2, MenteeId = UserMentee1,
                Status = BookingStatus.Completed,
                StartTime = now.AddDays(-7).Date.AddHours(11),
                EndTime   = now.AddDays(-7).Date.AddHours(12),
                Note = "Makine öğrenmesi proje danışmanlığı.",
                CreatedAt = now.AddDays(-10),
            },
            // Mentee1 — geçmiş iptal edilmiş randevu
            new() {
                Id = Guid.NewGuid(), MentorId = MentorProfile5, MenteeId = UserMentee1,
                Status = BookingStatus.Rejected,
                StartTime = now.AddDays(-14).Date.AddHours(15),
                EndTime   = now.AddDays(-14).Date.AddHours(16),
                CreatedAt = now.AddDays(-15),
            },
            // Mentee2 — yaklaşan randevu
            new() {
                Id = Guid.NewGuid(), MentorId = MentorProfile4, MenteeId = UserMentee2,
                Status = BookingStatus.Approved,
                StartTime = now.AddDays(3).Date.AddHours(9),
                EndTime   = now.AddDays(3).Date.AddHours(10),
                Note = "AWS sertifikasyon süreci hakkında yol haritası istiyorum.",
                CreatedAt = now.AddDays(-2),
            },
            // Mentee2 — geçmiş randevu
            new() {
                Id = Guid.NewGuid(), MentorId = MentorProfile7, MenteeId = UserMentee2,
                Status = BookingStatus.Completed,
                StartTime = now.AddDays(-5).Date.AddHours(13),
                EndTime   = now.AddDays(-5).Date.AddHours(14),
                Note = "Startup fikri için geri bildirim aldım.",
                CreatedAt = now.AddDays(-8),
            },
        };

        await context.Bookings.AddRangeAsync(bookings);
        await context.SaveChangesAsync();
    }

    // ── Mentee kullanıcıları ──────────────────────────────────────────

    private static async Task SeedMenteesAsync(AppDbContext context)
    {
        if (await context.Users.AnyAsync(u => u.Role == UserRole.Mentee))
            return;

        var mentees = new List<User>
        {
            new() { Id = UserMentee1,  Name = "Ali Osman Taş",    Email = "mentee1@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentee },
            new() { Id = UserMentee2,  Name = "Deniz Yıldız",     Email = "mentee2@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentee },
            new() { Id = UserMentee3,  Name = "Mert Güler",       Email = "mentee3@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentee },
            new() { Id = UserMentee4,  Name = "Büşra Avcı",       Email = "mentee4@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentee },
            new() { Id = UserMentee5,  Name = "Cem Toprak",       Email = "mentee5@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentee },
            new() { Id = UserMentee6,  Name = "Nazlı Polat",      Email = "mentee6@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentee },
            new() { Id = UserMentee7,  Name = "Oğuz Han",         Email = "mentee7@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentee },
            new() { Id = UserMentee8,  Name = "İrem Yılmaz",      Email = "mentee8@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentee },
            new() { Id = UserMentee9,  Name = "Baran Kılıç",      Email = "mentee9@test.com",  PasswordHash = TestPasswordHash, Role = UserRole.Mentee },
            new() { Id = UserMentee10, Name = "Sude Özkan",       Email = "mentee10@test.com", PasswordHash = TestPasswordHash, Role = UserRole.Mentee },
        };

        await context.Users.AddRangeAsync(mentees);
        await context.SaveChangesAsync();
    }
}
