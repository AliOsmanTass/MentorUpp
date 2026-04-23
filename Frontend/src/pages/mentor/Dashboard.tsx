import { useMemo } from 'react'
import { Link } from 'react-router-dom'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import Layout from '../../components/layout/Layout'
import { getMyBookingsAsUser, approveBooking, rejectBooking } from '../../api/appointments'
import type { BookingResponseDto } from '../../types'

export default function MentorDashboard() {
  const queryClient = useQueryClient()

  const { data: bookings = [], isLoading } = useQuery({
    queryKey: ['mentor', 'bookings'],
    queryFn: getMyBookingsAsUser,
  })

  const approveMutation = useMutation({
    mutationFn: approveBooking,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['mentor', 'bookings'] }),
  })

  const rejectMutation = useMutation({
    mutationFn: rejectBooking,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['mentor', 'bookings'] }),
  })

  const stats = useMemo(() => {
    const pending   = bookings.filter((b) => b.status === 'Pending').length
    const approved  = bookings.filter((b) => b.status === 'Approved').length
    const completed = bookings.filter((b) => b.status === 'Completed').length
    const earnings  = bookings
      .filter((b) => b.status === 'Completed')
      .reduce((sum, b) => sum + b.price, 0)
    return { pending, approved, completed, earnings, total: bookings.length }
  }, [bookings])

  const pendingBookings = bookings
    .filter((b) => b.status === 'Pending')
    .sort((a, b) => new Date(a.startTime).getTime() - new Date(b.startTime).getTime())
    .slice(0, 5)

  const upcomingBookings = bookings
    .filter((b) => b.status === 'Approved' && new Date(b.startTime) > new Date())
    .sort((a, b) => new Date(a.startTime).getTime() - new Date(b.startTime).getTime())
    .slice(0, 5)

  return (
    <Layout>
      <div className="max-w-5xl mx-auto space-y-6">

        {/* Başlık */}
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Dashboard</h1>
          <p className="text-sm text-gray-500 mt-1">Randevularını ve istatistiklerini takip et</p>
        </div>

        {/* İstatistik kartları */}
        <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
          <StatCard
            label="Bekleyen Talepler"
            value={stats.pending}
            icon={<ClockIcon />}
            color="amber"
            urgent={stats.pending > 0}
          />
          <StatCard
            label="Onaylanan"
            value={stats.approved}
            icon={<CheckIcon />}
            color="indigo"
          />
          <StatCard
            label="Tamamlanan"
            value={stats.completed}
            icon={<StarIcon />}
            color="green"
          />
          <StatCard
            label="Toplam Kazanç"
            value={`₺${stats.earnings.toLocaleString('tr-TR')}`}
            icon={<MoneyIcon />}
            color="purple"
          />
        </div>

        {/* Bekleyen talepler */}
        <Section
          title="Bekleyen Talepler"
          badge={stats.pending}
          action={{ label: 'Tümünü Gör', to: '/mentor/bookings' }}
        >
          {isLoading ? (
            <LoadingRows />
          ) : pendingBookings.length === 0 ? (
            <EmptyState text="Bekleyen talep yok" />
          ) : (
            <div className="divide-y divide-gray-50">
              {pendingBookings.map((b) => (
                <BookingRow
                  key={b.id}
                  booking={b}
                  onApprove={() => approveMutation.mutate(b.id)}
                  onReject={() => rejectMutation.mutate(b.id)}
                  isApproving={approveMutation.isPending && approveMutation.variables === b.id}
                  isRejecting={rejectMutation.isPending && rejectMutation.variables === b.id}
                />
              ))}
            </div>
          )}
        </Section>

        {/* Yaklaşan randevular */}
        <Section
          title="Yaklaşan Randevular"
          badge={upcomingBookings.length}
          action={{ label: 'Tümünü Gör', to: '/mentor/bookings' }}
        >
          {isLoading ? (
            <LoadingRows />
          ) : upcomingBookings.length === 0 ? (
            <EmptyState text="Yaklaşan randevu yok" />
          ) : (
            <div className="divide-y divide-gray-50">
              {upcomingBookings.map((b) => (
                <UpcomingRow key={b.id} booking={b} />
              ))}
            </div>
          )}
        </Section>

      </div>
    </Layout>
  )
}

// ─── Alt bileşenler ───────────────────────────────────────────────────

function StatCard({
  label, value, icon, color, urgent,
}: {
  label: string; value: string | number; icon: React.ReactNode; color: string; urgent?: boolean
}) {
  const colors: Record<string, string> = {
    amber:  'bg-amber-50  text-amber-600  border-amber-100',
    indigo: 'bg-indigo-50 text-indigo-600 border-indigo-100',
    green:  'bg-green-50  text-green-600  border-green-100',
    purple: 'bg-purple-50 text-purple-600 border-purple-100',
  }
  return (
    <div className={`bg-white rounded-2xl border shadow-sm p-5 ${urgent ? 'border-amber-200 ring-1 ring-amber-100' : 'border-gray-100'}`}>
      <div className={`w-10 h-10 rounded-xl flex items-center justify-center mb-3 ${colors[color]}`}>
        {icon}
      </div>
      <p className="text-2xl font-bold text-gray-900">{value}</p>
      <p className="text-xs text-gray-400 mt-0.5">{label}</p>
    </div>
  )
}

function Section({
  title, badge, action, children,
}: {
  title: string; badge?: number; action?: { label: string; to: string }; children: React.ReactNode
}) {
  return (
    <div className="bg-white rounded-2xl border border-gray-100 shadow-sm overflow-hidden">
      <div className="flex items-center justify-between px-6 py-4 border-b border-gray-50">
        <div className="flex items-center gap-2">
          <h2 className="font-semibold text-gray-800">{title}</h2>
          {!!badge && (
            <span className="text-xs font-bold bg-indigo-100 text-indigo-600 px-2 py-0.5 rounded-full">
              {badge}
            </span>
          )}
        </div>
        {action && (
          <Link to={action.to} className="text-xs text-indigo-600 hover:underline font-medium">
            {action.label} →
          </Link>
        )}
      </div>
      {children}
    </div>
  )
}

function BookingRow({ booking, onApprove, onReject, isApproving, isRejecting }: {
  booking: BookingResponseDto
  onApprove: () => void
  onReject: () => void
  isApproving: boolean
  isRejecting: boolean
}) {
  return (
    <div className="flex items-center gap-4 px-6 py-4 hover:bg-gray-50 transition-colors">
      <div className="w-9 h-9 rounded-full bg-gradient-to-br from-indigo-400 to-purple-500 flex items-center justify-center text-white text-xs font-bold shrink-0">
        {booking.menteeName.split(' ').map((w) => w[0]).slice(0, 2).join('').toUpperCase()}
      </div>
      <div className="flex-1 min-w-0">
        <p className="text-sm font-semibold text-gray-800 truncate">{booking.menteeName}</p>
        <p className="text-xs text-gray-500 font-medium">{formatDate(booking.startTime)}</p>
        <p className="text-xs text-gray-400">{formatTime(booking.startTime)} – {formatTime(booking.endTime)} · {formatDuration(booking.startTime, booking.endTime)}</p>
      </div>
      <p className="text-sm font-semibold text-gray-700 shrink-0">₺{booking.price}</p>
      <div className="flex gap-2 shrink-0">
        <button
          onClick={onApprove}
          disabled={isApproving || isRejecting}
          className="px-3 py-1.5 text-xs font-semibold bg-indigo-600 hover:bg-indigo-700 text-white rounded-lg transition-colors disabled:opacity-50"
        >
          {isApproving ? '...' : 'Onayla'}
        </button>
        <button
          onClick={onReject}
          disabled={isApproving || isRejecting}
          className="px-3 py-1.5 text-xs font-semibold bg-white border border-gray-200 hover:border-red-300 hover:text-red-500 text-gray-500 rounded-lg transition-colors disabled:opacity-50"
        >
          {isRejecting ? '...' : 'Reddet'}
        </button>
      </div>
    </div>
  )
}

function UpcomingRow({ booking }: { booking: BookingResponseDto }) {
  const daysLeft = Math.ceil((new Date(booking.startTime).getTime() - Date.now()) / 86400000)
  return (
    <div className="flex items-center gap-4 px-6 py-4 hover:bg-gray-50 transition-colors">
      <div className="w-9 h-9 rounded-full bg-gradient-to-br from-green-400 to-emerald-500 flex items-center justify-center text-white text-xs font-bold shrink-0">
        {booking.menteeName.split(' ').map((w) => w[0]).slice(0, 2).join('').toUpperCase()}
      </div>
      <div className="flex-1 min-w-0">
        <p className="text-sm font-semibold text-gray-800 truncate">{booking.menteeName}</p>
        <p className="text-xs text-gray-500 font-medium">{formatDate(booking.startTime)}</p>
        <p className="text-xs text-gray-400">{formatTime(booking.startTime)} – {formatTime(booking.endTime)} · {formatDuration(booking.startTime, booking.endTime)}</p>
      </div>
      <div className="text-right shrink-0">
        <p className="text-sm font-semibold text-gray-700">₺{booking.price}</p>
        <p className="text-xs text-gray-400">{daysLeft === 0 ? 'Bugün' : daysLeft === 1 ? 'Yarın' : `${daysLeft} gün`}</p>
      </div>
    </div>
  )
}

function LoadingRows() {
  return (
    <div className="divide-y divide-gray-50">
      {[1, 2, 3].map((i) => (
        <div key={i} className="flex items-center gap-4 px-6 py-4 animate-pulse">
          <div className="w-9 h-9 rounded-full bg-gray-200 shrink-0" />
          <div className="flex-1 space-y-1.5">
            <div className="h-3.5 bg-gray-200 rounded w-32" />
            <div className="h-3 bg-gray-100 rounded w-48" />
          </div>
          <div className="h-3 bg-gray-200 rounded w-16" />
        </div>
      ))}
    </div>
  )
}

function EmptyState({ text }: { text: string }) {
  return (
    <div className="px-6 py-10 text-center text-sm text-gray-400">{text}</div>
  )
}

function formatDate(iso: string) {
  return new Date(iso).toLocaleDateString('tr-TR', {
    weekday: 'long', day: 'numeric', month: 'long',
  })
}

function formatTime(iso: string) {
  return new Date(iso).toLocaleTimeString('tr-TR', { hour: '2-digit', minute: '2-digit' })
}

function formatDuration(start: string, end: string) {
  const mins = (new Date(end).getTime() - new Date(start).getTime()) / 60000
  return mins >= 60 ? `${mins / 60} saat` : `${mins} dk`
}

// ─── İkonlar ─────────────────────────────────────────────────────────

function ClockIcon() {
  return (
    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
    </svg>
  )
}

function CheckIcon() {
  return (
    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
    </svg>
  )
}

function StarIcon() {
  return (
    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M11.049 2.927c.3-.921 1.603-.921 1.902 0l1.519 4.674a1 1 0 00.95.69h4.915c.969 0 1.371 1.24.588 1.81l-3.976 2.888a1 1 0 00-.363 1.118l1.518 4.674c.3.922-.755 1.688-1.538 1.118l-3.976-2.888a1 1 0 00-1.176 0l-3.976 2.888c-.783.57-1.838-.197-1.538-1.118l1.518-4.674a1 1 0 00-.363-1.118l-3.976-2.888c-.784-.57-.38-1.81.588-1.81h4.914a1 1 0 00.951-.69l1.519-4.674z" />
    </svg>
  )
}

function MoneyIcon() {
  return (
    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M12 8c-1.657 0-3 .895-3 2s1.343 2 3 2 3 .895 3 2-1.343 2-3 2m0-8c1.11 0 2.08.402 2.599 1M12 8V7m0 1v8m0 0v1m0-1c-1.11 0-2.08-.402-2.599-1M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
    </svg>
  )
}
