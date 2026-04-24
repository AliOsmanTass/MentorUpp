using Anthropic.SDK;
using Anthropic.SDK.Constants;
using Anthropic.SDK.Messaging;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly string _apiKey;

    public ChatController(IConfiguration configuration)
    {
        _apiKey = configuration["Anthropic:ApiKey"] ?? throw new Exception("Anthropic API key bulunamadı.");
    }

    [HttpPost]
    public async Task<IActionResult> Chat([FromBody] ChatRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Message))
            return BadRequest(new { message = "Mesaj boş olamaz." });

        try
        {
            var client = new AnthropicClient(_apiKey);

            var systemPrompt = """
                Sen MentorUpp platformunun yapay zeka asistanısın. MentorUpp, mentee'lerin (öğrencilerin/kariyer geliştiricilerinin)
                alanında uzman mentorlarla birebir görüşmeler yapabildiği bir mentorluk platformudur.

                Platform hakkında bilmen gerekenler:
                - Kullanıcılar kayıt olup mentor arayabilir, randevu alabilir
                - Kategoriler: Web Geliştirme, Mobil Uygulama, Veri Bilimi, Yapay Zeka, Kariyer Koçluğu, Girişimcilik, Tasarım, Cloud & DevOps
                - Mentorlar deneyim seviyelerine göre Başlangıç, Orta, İleri olarak ayrılır
                - Randevu almak için: Mentorlar sayfasından mentor seç → Randevu Al → tarih ve saat seç
                - Tamamlanan randevular için değerlendirme bırakılabilir

                Görevin:
                - Kullanıcılara platform kullanımında yardımcı ol
                - Uygun mentor kategorisi öneri
                - Kariyer ve mentorluk konularında rehberlik et
                - Kısa, net ve samimi cevaplar ver
                - Türkçe yanıt ver
                """;

            var messages = new List<Message>
            {
                new() { Role = RoleType.User, Content = new List<ContentBase> { new TextContent { Text = dto.Message } } }
            };

            var request = new MessageParameters
            {
                Model     = AnthropicModels.Claude45Haiku,
                MaxTokens = 1024,
                System    = new List<SystemMessage> { new(systemPrompt) },
                Messages  = messages,
            };

            var response = await client.Messages.GetClaudeMessageAsync(request);
            var reply    = response.Content.OfType<TextContent>().FirstOrDefault()?.Text ?? "Bir hata oluştu.";

            return Ok(new { reply });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public class ChatRequestDto
{
    public string Message { get; set; } = string.Empty;
}
