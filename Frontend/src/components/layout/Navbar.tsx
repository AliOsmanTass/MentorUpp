/**
 * Navbar — Üst navigasyon çubuğu.
 * Kullanıcı rolüne göre farklı linkler gösterir.
 * Giriş yapılmamışsa sadece login/register linkleri görünür.
 */

import { Link, useNavigate } from 'react-router-dom'
import { useAuthStore } from '../../store/authStore'

export default function Navbar() {
  const navigate = useNavigate()
  const user = useAuthStore((s) => s.user)
  const logout = useAuthStore((s) => s.logout)

  const handleLogout = () => {
    logout()
    navigate('/login')
  }

  return (
    <nav className="bg-white border-b border-gray-200 px-6 py-4">
      <div className="max-w-6xl mx-auto flex items-center justify-between">

        {/* Logo */}
        <Link to="/" className="text-xl font-bold text-indigo-600">
          MentorUpp
        </Link>

        {/* Linkler */}
        <div className="flex items-center gap-6 text-sm">
          <Link to="/mentors" className="text-gray-600 hover:text-indigo-600 transition-colors">
            Mentorlar
          </Link>

          {/* Mentee linkleri */}
          {user?.role === 'Mentee' && (
            <>
              <Link to="/dashboard" className="text-gray-600 hover:text-indigo-600 transition-colors">
                Dashboard
              </Link>
              <Link to="/my-bookings" className="text-gray-600 hover:text-indigo-600 transition-colors">
                Randevularım
              </Link>
            </>
          )}

          {/* Mentor linkleri */}
          {user?.role === 'Mentor' && (
            <>
              <Link to="/mentor/dashboard" className="text-gray-600 hover:text-indigo-600 transition-colors">
                Dashboard
              </Link>
              <Link to="/mentor/bookings" className="text-gray-600 hover:text-indigo-600 transition-colors">
                Gelen Talepler
              </Link>
              <Link to="/mentor/availability" className="text-gray-600 hover:text-indigo-600 transition-colors">
                Müsaitlik
              </Link>
            </>
          )}

          {/* Admin linkleri */}
          {user?.role === 'Admin' && (
            <>
              <Link to="/admin/mentors" className="text-gray-600 hover:text-indigo-600 transition-colors">
                Mentor Onayları
              </Link>
              <Link to="/admin/users" className="text-gray-600 hover:text-indigo-600 transition-colors">
                Kullanıcılar
              </Link>
              <Link to="/admin/categories" className="text-gray-600 hover:text-indigo-600 transition-colors">
                Kategoriler
              </Link>
            </>
          )}

          {/* Auth butonları */}
          {user ? (
            <div className="flex items-center gap-3">
              <span className="text-gray-500">{user.name}</span>
              <button
                onClick={handleLogout}
                className="text-red-500 hover:text-red-700 transition-colors"
              >
                Çıkış
              </button>
            </div>
          ) : (
            <div className="flex items-center gap-3">
              <Link to="/login" className="text-gray-600 hover:text-indigo-600 transition-colors">
                Giriş Yap
              </Link>
              <Link
                to="/register"
                className="bg-indigo-600 hover:bg-indigo-700 text-white px-4 py-2 rounded-lg transition-colors"
              >
                Kayıt Ol
              </Link>
            </div>
          )}
        </div>
      </div>
    </nav>
  )
}
