/**
 * AppRouter — Tüm uygulama route tanımları.
 *
 * ProtectedRoute: Token yoksa /login'e yönlendirir.
 * RoleRoute: Kullanıcı rolü uygun değilse anasayfaya yönlendirir.
 *
 * Route grupları:
 *  - Public   : herkes erişebilir
 *  - Mentee   : giriş yapmış herhangi bir kullanıcı
 *  - Mentor   : sadece Mentor rolü
 *  - Admin    : sadece Admin rolü
 */

import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import { useAuthStore } from '../store/authStore'
import type { UserRole } from '../types'
import Layout from '../components/layout/Layout'

// ─── Public sayfalar ─────────────────────────────────────────────────
import Home from '../pages/public/Home'
import Login from '../pages/public/Login'
import Register from '../pages/public/Register'

// ─── Mentee sayfalar ─────────────────────────────────────────────────
import Dashboard from '../pages/mentee/Dashboard'
import MentorDashboard from '../pages/mentor/Dashboard'
import MentorBookings from '../pages/mentor/Bookings'
import MentorAvailability from '../pages/mentor/Availability'
import MyBookings from '../pages/mentee/MyBookings'
import BookMentor from '../pages/mentee/BookMentor'
import Profile from '../pages/mentee/Profile'

// ─── Public sayfalar (gerçek bileşenler) ─────────────────────────────
import MentorList from '../pages/public/MentorList'
import MentorDetail from '../pages/public/MentorDetail'

// ─── Placeholder sayfalar (ilerleyen adımlarda doldurulacak) ─────────
const MenteeDashboard = Dashboard
const AdminMentors    = () => <Layout><div className="text-2xl font-semibold text-gray-700">Mentor Onayları</div></Layout>
const AdminUsers      = () => <Layout><div className="text-2xl font-semibold text-gray-700">Kullanıcılar</div></Layout>
const AdminCategories = () => <Layout><div className="text-2xl font-semibold text-gray-700">Kategoriler</div></Layout>

// ─── Guard bileşenleri ────────────────────────────────────────────────

/** Giriş yapılmamışsa login sayfasına yönlendirir */
function ProtectedRoute({ children }: { children: React.ReactNode }) {
  const token = useAuthStore((s) => s.token)
  return token ? <>{children}</> : <Navigate to="/login" replace />
}

/** Rol uygun değilse anasayfaya yönlendirir */
function RoleRoute({ children, roles }: { children: React.ReactNode; roles: UserRole[] }) {
  const user = useAuthStore((s) => s.user)
  if (!user) return <Navigate to="/login" replace />
  if (!roles.includes(user.role)) return <Navigate to="/" replace />
  return <>{children}</>
}

// ─── Router ──────────────────────────────────────────────────────────
export default function AppRouter() {
  return (
    <BrowserRouter>
      <Routes>

        {/* Public — herkes erişebilir */}
        <Route path="/"           element={<Home />} />
        <Route path="/mentors"    element={<MentorList />} />
        <Route path="/mentors/:id" element={<MentorDetail />} />
        <Route path="/login"      element={<Login />} />
        <Route path="/register"   element={<Register />} />

        {/* Mentee — giriş gerektiren sayfalar */}
        <Route path="/dashboard"            element={<ProtectedRoute><MenteeDashboard /></ProtectedRoute>} />
        <Route path="/my-bookings"          element={<ProtectedRoute><MyBookings /></ProtectedRoute>} />
        <Route path="/mentors/:id/book"     element={<ProtectedRoute><BookMentor /></ProtectedRoute>} />
        <Route path="/profile"              element={<ProtectedRoute><Profile /></ProtectedRoute>} />

        {/* Mentor — sadece Mentor rolü */}
        <Route path="/mentor/dashboard"    element={<RoleRoute roles={['Mentor']}><MentorDashboard /></RoleRoute>} />
        <Route path="/mentor/bookings"     element={<RoleRoute roles={['Mentor']}><MentorBookings /></RoleRoute>} />
        <Route path="/mentor/availability" element={<RoleRoute roles={['Mentor']}><MentorAvailability /></RoleRoute>} />

        {/* Admin — sadece Admin rolü */}
        <Route path="/admin/mentors"     element={<RoleRoute roles={['Admin']}><AdminMentors /></RoleRoute>} />
        <Route path="/admin/users"       element={<RoleRoute roles={['Admin']}><AdminUsers /></RoleRoute>} />
        <Route path="/admin/categories"  element={<RoleRoute roles={['Admin']}><AdminCategories /></RoleRoute>} />

      </Routes>
    </BrowserRouter>
  )
}
