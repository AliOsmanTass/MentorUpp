/**
 * Navbar — Üst navigasyon çubuğu.
 * Kullanıcı rolüne göre farklı linkler gösterir.
 * Aktif link vurgulanır, kullanıcı avatar dropdown ile çıkış yapılabilir.
 */

import { useState, useRef, useEffect } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { useAuthStore } from '../../store/authStore'

export default function Navbar() {
  const location              = useLocation()
  const navigate              = useNavigate()
  const user                  = useAuthStore((s) => s.user)
  const logout                = useAuthStore((s) => s.logout)
  const [dropdownOpen, setDropdownOpen] = useState(false)
  const [mobileOpen,   setMobileOpen]   = useState(false)
  const dropdownRef = useRef<HTMLDivElement>(null)

  // Dropdown dışına tıklanınca kapat
  useEffect(() => {
    function handleClick(e: MouseEvent) {
      if (dropdownRef.current && !dropdownRef.current.contains(e.target as Node)) {
        setDropdownOpen(false)
      }
    }
    document.addEventListener('mousedown', handleClick)
    return () => document.removeEventListener('mousedown', handleClick)
  }, [])

  // Sayfa değişince mobil menüyü kapat
  useEffect(() => { setMobileOpen(false) }, [location.pathname])

  const handleLogout = () => {
    logout()
    navigate('/login')
  }

  const isActive = (path: string) =>
    location.pathname === path || location.pathname.startsWith(path + '/')

  const initials = user?.name
    .split(' ')
    .map((w) => w[0])
    .slice(0, 2)
    .join('')
    .toUpperCase() ?? ''

  return (
    <nav className="sticky top-0 z-50 bg-white/80 backdrop-blur-md border-b border-gray-200/80 shadow-sm">
      <div className="max-w-6xl mx-auto px-6">
        <div className="flex items-center justify-between h-16">

          {/* Logo */}
          <Link to="/" className="flex items-center gap-2 shrink-0">
            <div className="w-8 h-8 bg-gradient-to-br from-indigo-600 to-purple-600 rounded-lg flex items-center justify-center">
              <svg className="w-4 h-4 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 6.253v13m0-13C10.832 5.477 9.246 5 7.5 5S4.168 5.477 3 6.253v13C4.168 18.477 5.754 18 7.5 18s3.332.477 4.5 1.253m0-13C13.168 5.477 14.754 5 16.5 5c1.747 0 3.332.477 4.5 1.253v13C19.832 18.477 18.247 18 16.5 18c-1.746 0-3.332.477-4.5 1.253" />
              </svg>
            </div>
            <span className="text-lg font-bold bg-gradient-to-r from-indigo-600 to-purple-600 bg-clip-text text-transparent">
              MentorUpp
            </span>
          </Link>

          {/* Desktop linkler */}
          <div className="hidden md:flex items-center gap-1">
            <NavLink to="/mentors" active={isActive('/mentors')}>Mentorlar</NavLink>

            {user?.role === 'Mentee' && (
              <>
                <NavLink to="/dashboard"   active={isActive('/dashboard')}>Dashboard</NavLink>
                <NavLink to="/my-bookings" active={isActive('/my-bookings')}>Randevularım</NavLink>
              </>
            )}

            {user?.role === 'Mentor' && (
              <>
                <NavLink to="/mentor/dashboard"    active={isActive('/mentor/dashboard')}>Dashboard</NavLink>
                <NavLink to="/mentor/bookings"     active={isActive('/mentor/bookings')}>Talepler</NavLink>
                <NavLink to="/mentor/availability" active={isActive('/mentor/availability')}>Müsaitlik</NavLink>
              </>
            )}

            {user?.role === 'Admin' && (
              <>
                <NavLink to="/admin/mentors"    active={isActive('/admin/mentors')}>Mentor Onayları</NavLink>
                <NavLink to="/admin/users"      active={isActive('/admin/users')}>Kullanıcılar</NavLink>
                <NavLink to="/admin/categories" active={isActive('/admin/categories')}>Kategoriler</NavLink>
              </>
            )}
          </div>

          {/* Sağ: auth alanı */}
          <div className="hidden md:flex items-center gap-3">
            {user ? (
              <div className="relative" ref={dropdownRef}>
                <button
                  onClick={() => setDropdownOpen((p) => !p)}
                  className="flex items-center gap-2.5 pl-2 pr-3 py-1.5 rounded-xl hover:bg-gray-100 transition-colors"
                >
                  {/* Avatar */}
                  <div className="w-8 h-8 rounded-full bg-gradient-to-br from-indigo-400 to-purple-500 flex items-center justify-center text-white text-xs font-bold shrink-0">
                    {initials}
                  </div>
                  <span className="text-sm font-medium text-gray-700 max-w-[120px] truncate">
                    {user.name}
                  </span>
                  <svg
                    className={`w-4 h-4 text-gray-400 transition-transform ${dropdownOpen ? 'rotate-180' : ''}`}
                    fill="none" stroke="currentColor" viewBox="0 0 24 24"
                  >
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M19 9l-7 7-7-7" />
                  </svg>
                </button>

                {/* Dropdown */}
                {dropdownOpen && (
                  <div className="absolute right-0 mt-2 w-52 bg-white rounded-2xl shadow-lg border border-gray-100 py-2 z-50">
                    <div className="px-4 py-2 border-b border-gray-50 mb-1">
                      <p className="text-sm font-semibold text-gray-800 truncate">{user.name}</p>
                      <p className="text-xs text-gray-400 truncate">{user.email}</p>
                    </div>
                    <Link
                      to="/profile"
                      onClick={() => setDropdownOpen(false)}
                      className="flex items-center gap-2.5 px-4 py-2 text-sm text-gray-600 hover:bg-gray-50 hover:text-indigo-600 transition-colors"
                    >
                      <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                      </svg>
                      Profilim
                    </Link>
                    <button
                      onClick={handleLogout}
                      className="w-full flex items-center gap-2.5 px-4 py-2 text-sm text-red-500 hover:bg-red-50 transition-colors"
                    >
                      <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1" />
                      </svg>
                      Çıkış Yap
                    </button>
                  </div>
                )}
              </div>
            ) : (
              <>
                <Link
                  to="/login"
                  className="text-sm font-medium text-gray-600 hover:text-indigo-600 px-3 py-2 rounded-lg hover:bg-gray-50 transition-colors"
                >
                  Giriş Yap
                </Link>
                <Link
                  to="/register"
                  className="text-sm font-semibold bg-gradient-to-r from-indigo-600 to-purple-600 hover:from-indigo-700 hover:to-purple-700 text-white px-4 py-2 rounded-xl shadow-sm hover:shadow-md transition-all"
                >
                  Kayıt Ol
                </Link>
              </>
            )}
          </div>

          {/* Mobil hamburger */}
          <button
            className="md:hidden p-2 rounded-lg text-gray-500 hover:bg-gray-100 transition-colors"
            onClick={() => setMobileOpen((p) => !p)}
          >
            {mobileOpen ? (
              <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
              </svg>
            ) : (
              <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M4 6h16M4 12h16M4 18h16" />
              </svg>
            )}
          </button>
        </div>
      </div>

      {/* Mobil menü */}
      {mobileOpen && (
        <div className="md:hidden border-t border-gray-100 bg-white px-6 py-4 space-y-1">
          <MobileNavLink to="/mentors" active={isActive('/mentors')}>Mentorlar</MobileNavLink>

          {user?.role === 'Mentee' && (
            <>
              <MobileNavLink to="/dashboard"   active={isActive('/dashboard')}>Dashboard</MobileNavLink>
              <MobileNavLink to="/my-bookings" active={isActive('/my-bookings')}>Randevularım</MobileNavLink>
            </>
          )}

          {user?.role === 'Mentor' && (
            <>
              <MobileNavLink to="/mentor/dashboard"    active={isActive('/mentor/dashboard')}>Dashboard</MobileNavLink>
              <MobileNavLink to="/mentor/bookings"     active={isActive('/mentor/bookings')}>Talepler</MobileNavLink>
              <MobileNavLink to="/mentor/availability" active={isActive('/mentor/availability')}>Müsaitlik</MobileNavLink>
            </>
          )}

          {user?.role === 'Admin' && (
            <>
              <MobileNavLink to="/admin/mentors"    active={isActive('/admin/mentors')}>Mentor Onayları</MobileNavLink>
              <MobileNavLink to="/admin/users"      active={isActive('/admin/users')}>Kullanıcılar</MobileNavLink>
              <MobileNavLink to="/admin/categories" active={isActive('/admin/categories')}>Kategoriler</MobileNavLink>
            </>
          )}

          <div className="pt-3 border-t border-gray-100 mt-2">
            {user ? (
              <div className="space-y-1">
                <div className="flex items-center gap-3 px-3 py-2">
                  <div className="w-8 h-8 rounded-full bg-gradient-to-br from-indigo-400 to-purple-500 flex items-center justify-center text-white text-xs font-bold">
                    {initials}
                  </div>
                  <div>
                    <p className="text-sm font-semibold text-gray-800">{user.name}</p>
                    <p className="text-xs text-gray-400">{user.email}</p>
                  </div>
                </div>
                <button
                  onClick={handleLogout}
                  className="w-full text-left px-3 py-2 text-sm text-red-500 hover:bg-red-50 rounded-lg transition-colors"
                >
                  Çıkış Yap
                </button>
              </div>
            ) : (
              <div className="flex gap-3">
                <Link to="/login"    className="flex-1 text-center text-sm font-medium border border-gray-200 py-2 rounded-xl text-gray-700 hover:bg-gray-50 transition-colors">Giriş Yap</Link>
                <Link to="/register" className="flex-1 text-center text-sm font-semibold bg-gradient-to-r from-indigo-600 to-purple-600 text-white py-2 rounded-xl">Kayıt Ol</Link>
              </div>
            )}
          </div>
        </div>
      )}
    </nav>
  )
}

// ─── Yardımcı bileşenler ──────────────────────────────────────────────

function NavLink({ to, active, children }: { to: string; active: boolean; children: React.ReactNode }) {
  return (
    <Link
      to={to}
      className={`relative px-3 py-2 rounded-lg text-sm font-medium transition-colors ${
        active
          ? 'text-indigo-600 bg-indigo-50'
          : 'text-gray-600 hover:text-indigo-600 hover:bg-gray-50'
      }`}
    >
      {children}
      {active && (
        <span className="absolute bottom-0 left-1/2 -translate-x-1/2 w-4 h-0.5 bg-indigo-600 rounded-full" />
      )}
    </Link>
  )
}

function MobileNavLink({ to, active, children }: { to: string; active: boolean; children: React.ReactNode }) {
  return (
    <Link
      to={to}
      className={`block px-3 py-2.5 rounded-xl text-sm font-medium transition-colors ${
        active
          ? 'text-indigo-600 bg-indigo-50'
          : 'text-gray-600 hover:bg-gray-50'
      }`}
    >
      {children}
    </Link>
  )
}
