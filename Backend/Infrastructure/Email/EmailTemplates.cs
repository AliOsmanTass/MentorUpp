namespace Infrastructure.Email;

/// <summary>
/// Email şablonlarını üreten statik sınıf.
/// Single Responsibility: Sadece HTML body üretir, gönderim ile ilgilenmez.
/// Open/Closed: Yeni şablon eklemek için sadece yeni metot eklenir.
/// </summary>
public static class EmailTemplates
{
    private const string BaseStyle = @"
        <style>
            body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background-color: #f4f4f4; margin: 0; padding: 0; }
            .container { max-width: 600px; margin: 30px auto; background-color: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }
            .header { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: #ffffff; padding: 30px; text-align: center; }
            .header h1 { margin: 0; font-size: 24px; }
            .content { padding: 30px; color: #333333; line-height: 1.6; }
            .content h2 { color: #667eea; }
            .info-box { background-color: #f0f4ff; border-left: 4px solid #667eea; padding: 15px; margin: 15px 0; border-radius: 4px; }
            .footer { background-color: #f9f9f9; padding: 20px; text-align: center; font-size: 12px; color: #999999; }
            .btn { display: inline-block; padding: 12px 24px; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: #ffffff; text-decoration: none; border-radius: 5px; margin-top: 10px; }
        </style>";

    public static string WelcomeEmail(string userName)
    {
        return $@"
        <html>
        <head>{BaseStyle}</head>
        <body>
            <div class='container'>
                <div class='header'>
                    <h1>🎓 MentorUpp'a Hoş Geldiniz!</h1>
                </div>
                <div class='content'>
                    <h2>Merhaba {userName},</h2>
                    <p>MentorUpp platformuna kayıt olduğunuz için teşekkür ederiz!</p>
                    <div class='info-box'>
                        <strong>MentorUpp ile neler yapabilirsiniz?</strong>
                        <ul>
                            <li>Alanında uzman mentorlarla tanışın</li>
                            <li>Online randevu oluşturun</li>
                            <li>Kariyer yolculuğunuzda rehberlik alın</li>
                        </ul>
                    </div>
                    <p>Hemen mentorları keşfetmeye başlayın!</p>
                </div>
                <div class='footer'>
                    <p>© 2026 MentorUpp — Bitirme Tezi Projesi</p>
                </div>
            </div>
        </body>
        </html>";
    }

    public static string MentorApprovalEmail(string mentorName)
    {
        return $@"
        <html>
        <head>{BaseStyle}</head>
        <body>
            <div class='container'>
                <div class='header'>
                    <h1>✅ Mentor Başvurunuz Onaylandı!</h1>
                </div>
                <div class='content'>
                    <h2>Tebrikler {mentorName},</h2>
                    <p>Mentor başvurunuz admin tarafından <strong>onaylanmıştır</strong>.</p>
                    <div class='info-box'>
                        <strong>Sonraki adımlar:</strong>
                        <ul>
                            <li>Profilinizi güncelleyin</li>
                            <li>Müsait zaman dilimlerinizi (slot) ekleyin</li>
                            <li>Mentee'lerden randevu taleplerini beklemeye başlayın</li>
                        </ul>
                    </div>
                    <p>MentorUpp ailesi olarak size başarılar diliyoruz!</p>
                </div>
                <div class='footer'>
                    <p>© 2026 MentorUpp — Bitirme Tezi Projesi</p>
                </div>
            </div>
        </body>
        </html>";
    }

    public static string AppointmentCreatedEmail(string menteeName, DateTime startTime)
    {
        return $@"
        <html>
        <head>{BaseStyle}</head>
        <body>
            <div class='container'>
                <div class='header'>
                    <h1>📅 Yeni Randevu Talebi</h1>
                </div>
                <div class='content'>
                    <h2>Yeni bir randevu talebiniz var!</h2>
                    <div class='info-box'>
                        <p><strong>Mentee:</strong> {menteeName}</p>
                        <p><strong>Tarih:</strong> {startTime:dd MMMM yyyy}</p>
                        <p><strong>Saat:</strong> {startTime:HH:mm}</p>
                    </div>
                    <p>Randevuyu onaylamak veya iptal etmek için platforma giriş yapın.</p>
                </div>
                <div class='footer'>
                    <p>© 2026 MentorUpp — Bitirme Tezi Projesi</p>
                </div>
            </div>
        </body>
        </html>";
    }

    public static string AppointmentApprovedForMentorEmail(string menteeName, DateTime startTime)
    {
        return $@"
        <html>
        <head>{BaseStyle}</head>
        <body>
            <div class='container'>
                <div class='header'>
                    <h1>📅 Randevu onaylandı</h1>
                </div>
                <div class='content'>
                    <h2>Randevu talebini onayladınız</h2>
                    <div class='info-box'>
                        <p><strong>Mentee:</strong> {menteeName}</p>
                        <p><strong>Tarih:</strong> {startTime:dd MMMM yyyy}</p>
                        <p><strong>Saat:</strong> {startTime:HH:mm}</p>
                    </div>
                    <p>Randevu saatinde hazır olun. İyi görüşmeler!</p>
                </div>
                <div class='footer'>
                    <p>© 2026 MentorUpp — Bitirme Tezi Projesi</p>
                </div>
            </div>
        </body>
        </html>";
    }

    public static string AppointmentApprovedEmail(string mentorName, DateTime startTime)
    {
        return $@"
        <html>
        <head>{BaseStyle}</head>
        <body>
            <div class='container'>
                <div class='header'>
                    <h1>🎉 Randevunuz Onaylandı!</h1>
                </div>
                <div class='content'>
                    <h2>Randevunuz onaylandı!</h2>
                    <div class='info-box'>
                        <p><strong>Mentor:</strong> {mentorName}</p>
                        <p><strong>Tarih:</strong> {startTime:dd MMMM yyyy}</p>
                        <p><strong>Saat:</strong> {startTime:HH:mm}</p>
                    </div>
                    <p>Randevu saatinde hazır olun. İyi görüşmeler!</p>
                </div>
                <div class='footer'>
                    <p>© 2026 MentorUpp — Bitirme Tezi Projesi</p>
                </div>
            </div>
        </body>
        </html>";
    }

    public static string AppointmentReminderForMentorEmail(string menteeName, DateTime startTime)
    {
        return $@"
        <html>
        <head>{BaseStyle}</head>
        <body>
            <div class='container'>
                <div class='header'>
                    <h1>⏰ Randevu hatırlatması</h1>
                </div>
                <div class='content'>
                    <h2>Yarın randevunuz var</h2>
                    <div class='info-box'>
                        <p><strong>Mentee:</strong> {menteeName}</p>
                        <p><strong>Tarih:</strong> {startTime:dd MMMM yyyy}</p>
                        <p><strong>Saat:</strong> {startTime:HH:mm}</p>
                    </div>
                    <p>Platform üzerinden randevu detaylarını kontrol edebilirsiniz.</p>
                </div>
                <div class='footer'>
                    <p>© 2026 MentorUpp — Bitirme Tezi Projesi</p>
                </div>
            </div>
        </body>
        </html>";
    }

    public static string AppointmentReminderForMenteeEmail(string mentorName, DateTime startTime)
    {
        return $@"
        <html>
        <head>{BaseStyle}</head>
        <body>
            <div class='container'>
                <div class='header'>
                    <h1>⏰ Randevu hatırlatması</h1>
                </div>
                <div class='content'>
                    <h2>Yarın randevunuz var</h2>
                    <div class='info-box'>
                        <p><strong>Mentor:</strong> {mentorName}</p>
                        <p><strong>Tarih:</strong> {startTime:dd MMMM yyyy}</p>
                        <p><strong>Saat:</strong> {startTime:HH:mm}</p>
                    </div>
                    <p>Platform üzerinden randevu detaylarını kontrol edebilirsiniz.</p>
                </div>
                <div class='footer'>
                    <p>© 2026 MentorUpp — Bitirme Tezi Projesi</p>
                </div>
            </div>
        </body>
        </html>";
    }

    public static string AppointmentCancelledEmail(string cancelledBy, DateTime startTime)
    {
        return $@"
        <html>
        <head>{BaseStyle}</head>
        <body>
            <div class='container'>
                <div class='header'>
                    <h1>❌ Randevu İptal Edildi</h1>
                </div>
                <div class='content'>
                    <h2>Bir randevunuz iptal edildi.</h2>
                    <div class='info-box'>
                        <p><strong>İptal eden:</strong> {cancelledBy}</p>
                        <p><strong>Tarih:</strong> {startTime:dd MMMM yyyy}</p>
                        <p><strong>Saat:</strong> {startTime:HH:mm}</p>
                    </div>
                    <p>Yeni bir randevu oluşturmak için platforma giriş yapabilirsiniz.</p>
                </div>
                <div class='footer'>
                    <p>© 2026 MentorUpp — Bitirme Tezi Projesi</p>
                </div>
            </div>
        </body>
        </html>";
    }
}
