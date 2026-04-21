/**
 * MyBookings — Mentee'nin tüm randevularını listeler.
 * Upcoming / Past sekmeleriyle filtreleme yapılabilir.
 */

import { useState } from 'react'
import { Link } from 'react-router-dom'
import Layout from '../../components/layout/Layout'
import Badge from '../../components/ui/Badge'
import { useMyBookings } from '../../hooks/useAppointments'
import { formatDateTime } from '../../utils/formatDate'
import type { BookingResponseDto } from '../../types'

type Tab = 'upcoming' | 'past'

export default function MyBookings() {
  const [activeTab, setActiveTab] = useState<Tab>('upcoming')

  const { data, isLoading, isError } = useMyBookings(activeTab)

  return (
    <Layout>
      <div className="max-w-3xl mx-auto space-y-6">

        {/* Başlık */}
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Randevularım</h1>
          <p className="text-sm text-gray-500 mt-1">Tüm randevu geçmişin ve yaklaşan seansların</p>
        </div>

        {/* Sekmeler */}
        <div className="flex gap-1 bg-gray-100 p-1 rounded-xl w-fit">
          <TabButton active={activeTab === 'upcoming'} onClick={() => setActiveTab('upcoming')}>
            Yaklaşan
          </TabButton>
          <TabButton active={activeTab === 'past'} onClick={() => setActiveTab('past')}>
            Geçmiş
          </TabButton>
        </div>

        {/* İçerik */}
        {isLoading && <LoadingSkeleton />}

        {isError && (
          <div className="bg-red-50 border border-red-100 text-red-600 rounded-xl px-5 py-4 text-sm">
            Randevular yüklenirken bir hata oluştu.
          </div>
        )}

        {!isLoading && !isError && data?.length === 0 && (
          <EmptyState tab={activeTab} />
        )}

        {!isLoading && data && data.length > 0 && (
          <div className="space-y-3">
            {data.map((booking) => (
              <BookingCard key={booking.id} booking={booking} />
            ))}
          </div>
        )}

      </div>
    </Layout>
  )
}

// ─── Booking kartı ────────────────────────────────────────────────────

function BookingCard({ booking }: { booking: BookingResponseDto }) {
  const initials = booking.mentorName
    .split(' ')
    .map((w) => w[0])
    .slice(0, 2)
    .join('')
    .toUpperCase()

  return (
    <div className="bg-white rounded-2xl border border-gray-100 shadow-sm hover:shadow-md transition-shadow p-5">
      <div className="flex items-start gap-4">

        {/* Avatar */}
        <div className="w-12 h-12 rounded-xl bg-gradient-to-br from-indigo-400 to-purple-500 flex items-center justify-center text-white font-bold text-sm shrink-0">
          {initials}
        </div>

        {/* Bilgiler */}
        <div className="flex-1 min-w-0">
          <div className="flex items-start justify-between gap-3 flex-wrap">
            <div>
              <p className="font-semibold text-gray-800">{booking.mentorName}</p>
              <p className="text-sm text-gray-500 mt-0.5">{formatDateTime(booking.startTime)}</p>
            </div>
            <Badge status={booking.status} />
          </div>

          {booking.note && (
            <p className="text-sm text-gray-400 italic mt-2 line-clamp-2">
              "{booking.note}"
            </p>
          )}

          <div className="flex items-center justify-between mt-3 pt-3 border-t border-gray-50">
            <span className="text-sm font-bold text-indigo-600">
              ₺{booking.price}
              <span className="font-normal text-gray-400 text-xs ml-1">/ saat</span>
            </span>
            <Link
              to={`/mentors/${booking.mentorId}`}
              className="text-xs text-indigo-600 hover:underline font-medium"
            >
              Mentor profiline git →
            </Link>
          </div>
        </div>
      </div>
    </div>
  )
}

// ─── Yardımcı bileşenler ──────────────────────────────────────────────

function TabButton({ active, onClick, children }: { active: boolean; onClick: () => void; children: React.ReactNode }) {
  return (
    <button
      onClick={onClick}
      className={`px-5 py-2 rounded-lg text-sm font-medium transition-all ${
        active
          ? 'bg-white text-indigo-600 shadow-sm'
          : 'text-gray-500 hover:text-gray-700'
      }`}
    >
      {children}
    </button>
  )
}

function EmptyState({ tab }: { tab: Tab }) {
  return (
    <div className="flex flex-col items-center justify-center py-20 text-center">
      <div className="w-16 h-16 bg-indigo-50 rounded-full flex items-center justify-center mb-4">
        <svg className="w-8 h-8 text-indigo-300" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
        </svg>
      </div>
      <p className="font-medium text-gray-700">
        {tab === 'upcoming' ? 'Yaklaşan randevun yok' : 'Geçmiş randevun yok'}
      </p>
      {tab === 'upcoming' && (
        <Link
          to="/mentors"
          className="mt-4 text-sm text-indigo-600 hover:underline font-medium"
        >
          Mentor bul →
        </Link>
      )}
    </div>
  )
}

function LoadingSkeleton() {
  return (
    <div className="space-y-3">
      {[1, 2, 3].map((i) => (
        <div key={i} className="bg-white rounded-2xl border border-gray-100 p-5 animate-pulse">
          <div className="flex items-start gap-4">
            <div className="w-12 h-12 rounded-xl bg-gray-200 shrink-0" />
            <div className="flex-1 space-y-2">
              <div className="h-4 bg-gray-200 rounded w-1/3" />
              <div className="h-3 bg-gray-100 rounded w-1/2" />
              <div className="h-3 bg-gray-100 rounded w-2/3" />
            </div>
          </div>
        </div>
      ))}
    </div>
  )
}
