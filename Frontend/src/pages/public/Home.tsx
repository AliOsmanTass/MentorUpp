import { Link } from 'react-router-dom'
import { useAuthStore } from '../../store/authStore'

export default function Home() {
  const user = useAuthStore((s) => s.user)

  return (
    <div className="min-h-screen bg-white">

      {/* ── Navbar ── */}
      <nav className="sticky top-0 z-50 bg-white/80 backdrop-blur-md border-b border-gray-100">
        <div className="max-w-6xl mx-auto px-6 h-16 flex items-center justify-between">
          <span className="text-lg font-bold bg-gradient-to-r from-indigo-600 to-purple-600 bg-clip-text text-transparent">
            MentorUpp
          </span>
          <div className="flex items-center gap-3">
            <Link to="/mentors" className="text-sm font-medium text-gray-600 hover:text-indigo-600 px-3 py-2 rounded-lg hover:bg-gray-50 transition-colors">
              Mentorlar
            </Link>
            {user ? (
              <Link
                to={user.role === 'Mentor' ? '/mentor/dashboard' : '/dashboard'}
                className="text-sm font-semibold bg-gradient-to-r from-indigo-600 to-purple-600 text-white px-4 py-2 rounded-xl shadow-sm hover:shadow-md transition-all"
              >
                Dashboard
              </Link>
            ) : (
              <>
                <Link to="/login" className="text-sm font-medium text-gray-600 hover:text-indigo-600 px-3 py-2 rounded-lg hover:bg-gray-50 transition-colors">
                  Giriş Yap
                </Link>
                <Link to="/register" className="text-sm font-semibold bg-gradient-to-r from-indigo-600 to-purple-600 text-white px-4 py-2 rounded-xl shadow-sm hover:shadow-md transition-all">
                  Kayıt Ol
                </Link>
              </>
            )}
          </div>
        </div>
      </nav>

      {/* ── Hero ── */}
      <section className="relative overflow-hidden bg-gradient-to-br from-indigo-50 via-white to-purple-50">
        <div className="absolute -top-40 -right-40 w-96 h-96 bg-indigo-100 rounded-full blur-3xl opacity-60" />
        <div className="absolute -bottom-40 -left-40 w-96 h-96 bg-purple-100 rounded-full blur-3xl opacity-60" />

        <div className="relative max-w-6xl mx-auto px-6 py-28 text-center">
          <span className="inline-flex items-center gap-2 bg-indigo-50 border border-indigo-100 text-indigo-600 text-xs font-semibold px-4 py-1.5 rounded-full mb-6">
            <span className="w-1.5 h-1.5 bg-indigo-500 rounded-full animate-pulse" />
            Türkiye'nin mentorluk platformu
          </span>

          <h1 className="text-5xl sm:text-6xl font-extrabold text-gray-900 leading-tight mb-6">
            Kariyerinde bir adım<br />
            <span className="bg-gradient-to-r from-indigo-600 to-purple-600 bg-clip-text text-transparent">
              öne geç.
            </span>
          </h1>

          <p className="text-lg text-gray-500 max-w-xl mx-auto mb-10 leading-relaxed">
            Alanında uzman mentorlarla birebir görüşmeler yap,
            hedeflerine daha hızlı ulaş.
          </p>

          <div className="flex flex-col sm:flex-row items-center justify-center gap-3">
            <Link
              to="/mentors"
              className="px-8 py-3.5 bg-gradient-to-r from-indigo-600 to-purple-600 hover:from-indigo-700 hover:to-purple-700 text-white font-semibold rounded-xl shadow-md hover:shadow-lg hover:-translate-y-0.5 transition-all"
            >
              Mentorları Keşfet
            </Link>
            {!user && (
              <Link
                to="/register"
                className="px-8 py-3.5 bg-white border border-gray-200 hover:border-indigo-300 text-gray-700 hover:text-indigo-600 font-semibold rounded-xl shadow-sm hover:shadow-md transition-all"
              >
                Ücretsiz Kaydol →
              </Link>
            )}
          </div>

          {/* Stats */}
          <div className="mt-16 grid grid-cols-3 gap-6 max-w-lg mx-auto">
            {[
              { value: '50+', label: 'Aktif Mentor' },
              { value: '500+', label: 'Tamamlanan Seans' },
              { value: '4.8★', label: 'Ortalama Puan' },
            ].map((s) => (
              <div key={s.label} className="text-center">
                <p className="text-2xl font-extrabold text-gray-900">{s.value}</p>
                <p className="text-xs text-gray-400 mt-0.5">{s.label}</p>
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* ── Nasıl çalışır ── */}
      <section className="py-24 max-w-6xl mx-auto px-6">
        <div className="text-center mb-14">
          <h2 className="text-3xl font-bold text-gray-900">Nasıl çalışır?</h2>
          <p className="text-gray-400 mt-2">Üç adımda mentorluk almaya başla</p>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
          {[
            {
              step: '01',
              icon: (
                <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
                </svg>
              ),
              title: 'Mentor Bul',
              desc: 'Kategori, deneyim ve fiyat filtrelerine göre sana en uygun mentoru keşfet.',
            },
            {
              step: '02',
              icon: (
                <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
                </svg>
              ),
              title: 'Randevu Al',
              desc: 'Uygun gün ve saati seç, süreyi belirle, notunu ekle — onay bekle.',
            },
            {
              step: '03',
              icon: (
                <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M13 10V3L4 14h7v7l9-11h-7z" />
                </svg>
              ),
              title: 'Gelişmeye Başla',
              desc: 'Seanstan sonra değerlendirme bırak, ilerlemeyi takip et.',
            },
          ].map((item) => (
            <div key={item.step} className="relative bg-white rounded-2xl border border-gray-100 shadow-sm p-8 hover:shadow-md transition-shadow">
              <span className="absolute top-6 right-6 text-4xl font-black text-gray-50">{item.step}</span>
              <div className="w-12 h-12 bg-indigo-50 rounded-xl flex items-center justify-center text-indigo-600 mb-5">
                {item.icon}
              </div>
              <h3 className="font-bold text-gray-900 text-lg mb-2">{item.title}</h3>
              <p className="text-sm text-gray-500 leading-relaxed">{item.desc}</p>
            </div>
          ))}
        </div>
      </section>

      {/* ── Kategoriler ── */}
      <section className="py-20 bg-gray-50">
        <div className="max-w-6xl mx-auto px-6">
          <div className="text-center mb-12">
            <h2 className="text-3xl font-bold text-gray-900">Popüler Kategoriler</h2>
            <p className="text-gray-400 mt-2">Her alanda uzman mentorlar seni bekliyor</p>
          </div>

          <div className="grid grid-cols-2 sm:grid-cols-3 md:grid-cols-4 gap-4">
            {[
              { name: 'Web Geliştirme', icon: '💻' },
              { name: 'Mobil Uygulama', icon: '📱' },
              { name: 'Veri Bilimi', icon: '📊' },
              { name: 'Yapay Zeka', icon: '🤖' },
              { name: 'Kariyer Koçluğu', icon: '🎯' },
              { name: 'Girişimcilik', icon: '🚀' },
              { name: 'Tasarım', icon: '🎨' },
              { name: 'Cloud & DevOps', icon: '☁️' },
            ].map((cat) => (
              <Link
                key={cat.name}
                to="/mentors"
                className="flex items-center gap-3 bg-white rounded-xl border border-gray-100 px-4 py-4 hover:border-indigo-200 hover:shadow-sm transition-all group"
              >
                <span className="text-2xl">{cat.icon}</span>
                <span className="text-sm font-medium text-gray-700 group-hover:text-indigo-600 transition-colors">{cat.name}</span>
              </Link>
            ))}
          </div>
        </div>
      </section>

      {/* ── CTA ── */}
      <section className="py-24 max-w-6xl mx-auto px-6">
        <div className="bg-gradient-to-r from-indigo-600 to-purple-600 rounded-3xl p-12 text-center relative overflow-hidden">
          <div className="absolute -top-20 -right-20 w-64 h-64 bg-white/10 rounded-full blur-3xl" />
          <div className="absolute -bottom-20 -left-20 w-64 h-64 bg-white/10 rounded-full blur-3xl" />
          <div className="relative">
            <h2 className="text-3xl font-bold text-white mb-4">Hemen başla</h2>
            <p className="text-indigo-100 mb-8 max-w-md mx-auto">
              Ücretsiz hesap oluştur, sana uygun mentoru bul ve ilk randevunu al.
            </p>
            <Link
              to={user ? '/mentors' : '/register'}
              className="inline-block px-8 py-3.5 bg-white text-indigo-600 font-bold rounded-xl hover:shadow-lg hover:-translate-y-0.5 transition-all"
            >
              {user ? 'Mentorları Keşfet' : 'Ücretsiz Kaydol'}
            </Link>
          </div>
        </div>
      </section>

      {/* ── Footer ── */}
      <footer className="border-t border-gray-100 py-8">
        <div className="max-w-6xl mx-auto px-6 flex flex-col sm:flex-row items-center justify-between gap-4">
          <span className="text-sm font-bold bg-gradient-to-r from-indigo-600 to-purple-600 bg-clip-text text-transparent">
            MentorUpp
          </span>
          <p className="text-xs text-gray-400">© 2026 MentorUpp. Tüm hakları saklıdır.</p>
        </div>
      </footer>

    </div>
  )
}
