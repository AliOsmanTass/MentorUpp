/**
 * Dashboard — Mentee ana sayfası.
 * Kullanıcıya hoşgeldin mesajı, yaklaşan ve geçmiş randevularını gösterir.
 */

import { Link } from 'react-router-dom'
import { useAuthStore } from '../../store/authStore'
import { useMyBookings } from '../../hooks/useAppointments'
import AppointmentCard from '../../components/ui/AppointmentCard'
import Layout from '../../components/layout/Layout'

export default function Dashboard() {
  const user = useAuthStore((s) => s.user)

  const { data: upcoming, isLoading: loadingUpcoming } = useMyBookings('upcoming')
  const { data: past,     isLoading: loadingPast     } = useMyBookings('past')

  return (
    <Layout>
      <div className="space-y-8">

        {/* ── Hoşgeldin banner'ı ── */}
        <div className="relative overflow-hidden bg-gradient-to-r from-indigo-600 to-purple-600 rounded-2xl px-8 py-10 text-white">
          {/* Arka plan dekorasyon */}
          <div className="absolute -top-6 -right-6 w-40 h-40 bg-white/10 rounded-full" />
          <div className="absolute -bottom-8 -right-16 w-56 h-56 bg-white/5 rounded-full" />

          <div className="relative">
            <h1 className="text-2xl font-bold">
              Merhaba, {user?.name} 👋
            </h1>
            <p className="mt-2 text-indigo-100 text-sm max-w-md">
              Alanında uzman mentorlarla buluşmaya hazır mısın? Hemen bir mentor bul ve kariyerinde bir adım öne geç.
            </p>
            <Link
              to="/mentors"
              className="mt-5 inline-flex items-center gap-2 bg-white text-indigo-600 font-semibold text-sm px-5 py-2.5 rounded-lg hover:bg-indigo-50 transition-colors"
            >
              Mentor Bul →
            </Link>
          </div>
        </div>

        {/* ── Yaklaşan randevular ── */}
        <section>
          <div className="flex items-center justify-between mb-4">
            <h2 className="text-lg font-semibold text-gray-800">Yaklaşan Randevular</h2>
            <Link to="/my-bookings" className="text-sm text-indigo-600 hover:underline">
              Tümünü gör
            </Link>
          </div>

          {loadingUpcoming ? (
            <LoadingSkeleton />
          ) : upcoming && upcoming.length > 0 ? (
            <div className="space-y-3">
              {upcoming.slice(0, 3).map((a) => (
                <AppointmentCard key={a.id} appointment={a} />
              ))}
            </div>
          ) : (
            <EmptyState message="Henüz yaklaşan randevun yok." />
          )}
        </section>

        {/* ── Geçmiş randevular ── */}
        <section>
          <div className="flex items-center justify-between mb-4">
            <h2 className="text-lg font-semibold text-gray-800">Geçmiş Randevular</h2>
            <Link to="/my-bookings?filter=past" className="text-sm text-indigo-600 hover:underline">
              Tümünü gör
            </Link>
          </div>

          {loadingPast ? (
            <LoadingSkeleton />
          ) : past && past.length > 0 ? (
            <div className="space-y-3">
              {past.slice(0, 3).map((a) => (
                <AppointmentCard key={a.id} appointment={a} />
              ))}
            </div>
          ) : (
            <EmptyState message="Henüz tamamlanmış randevun yok." />
          )}
        </section>

      </div>
    </Layout>
  )
}

// ─── Küçük yardımcı bileşenler ───────────────────────────────────────

function LoadingSkeleton() {
  return (
    <div className="space-y-3">
      {[1, 2].map((i) => (
        <div key={i} className="bg-white rounded-xl border border-gray-100 p-5 animate-pulse">
          <div className="h-4 bg-gray-200 rounded w-1/3 mb-2" />
          <div className="h-3 bg-gray-100 rounded w-1/2" />
        </div>
      ))}
    </div>
  )
}

function EmptyState({
  message,
  action,
}: {
  message: string
  action?: { label: string; to: string }
}) {
  return (
    <div className="bg-white rounded-xl border border-dashed border-gray-200 px-6 py-10 text-center">
      <p className="text-gray-400 text-sm">{message}</p>
      {action && (
        <Link
          to={action.to}
          className="mt-4 inline-block text-sm text-indigo-600 font-medium hover:underline"
        >
          {action.label}
        </Link>
      )}
    </div>
  )
}
