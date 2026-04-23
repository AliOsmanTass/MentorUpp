import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import Layout from '../../components/layout/Layout'
import { getMyBookingsAsUser, approveBooking, rejectBooking } from '../../api/appointments'
import type { BookingResponseDto, BookingStatus } from '../../types'

const TABS: { value: BookingStatus | 'all'; label: string }[] = [
  { value: 'all',       label: 'Tümü'      },
  { value: 'Pending',   label: 'Bekleyen'  },
  { value: 'Approved',  label: 'Onaylanan' },
  { value: 'Completed', label: 'Tamamlanan'},
  { value: 'Rejected',  label: 'Reddedilen'},
]

const STATUS_STYLE: Record<BookingStatus, { label: string; cls: string }> = {
  Pending:   { label: 'Bekliyor',    cls: 'bg-amber-50  text-amber-600  border-amber-200'  },
  Approved:  { label: 'Onaylandı',   cls: 'bg-indigo-50 text-indigo-600 border-indigo-200' },
  Completed: { label: 'Tamamlandı',  cls: 'bg-green-50  text-green-600  border-green-200'  },
  Rejected:  { label: 'Reddedildi',  cls: 'bg-red-50    text-red-500    border-red-200'    },
}

export default function MentorBookings() {
  const [activeTab, setActiveTab] = useState<BookingStatus | 'all'>('all')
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

  const filtered = activeTab === 'all'
    ? bookings
    : bookings.filter((b) => b.status === activeTab)

  const sorted = [...filtered].sort(
    (a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime()
  )

  const counts = TABS.reduce((acc, t) => {
    acc[t.value] = t.value === 'all'
      ? bookings.length
      : bookings.filter((b) => b.status === t.value).length
    return acc
  }, {} as Record<string, number>)

  return (
    <Layout>
      <div className="max-w-4xl mx-auto space-y-5">

        {/* Başlık */}
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Gelen Talepler</h1>
          <p className="text-sm text-gray-500 mt-1">Tüm randevu taleplerini buradan yönet</p>
        </div>

        {/* Sekmeler */}
        <div className="flex gap-1 bg-gray-100 p-1 rounded-xl w-fit">
          {TABS.map((tab) => (
            <button
              key={tab.value}
              onClick={() => setActiveTab(tab.value)}
              className={`flex items-center gap-1.5 px-4 py-2 rounded-lg text-sm font-medium transition-all ${
                activeTab === tab.value
                  ? 'bg-white text-gray-900 shadow-sm'
                  : 'text-gray-500 hover:text-gray-700'
              }`}
            >
              {tab.label}
              {counts[tab.value] > 0 && (
                <span className={`text-xs font-bold px-1.5 py-0.5 rounded-full ${
                  activeTab === tab.value ? 'bg-indigo-100 text-indigo-600' : 'bg-gray-200 text-gray-500'
                }`}>
                  {counts[tab.value]}
                </span>
              )}
            </button>
          ))}
        </div>

        {/* İçerik */}
        <div className="bg-white rounded-2xl border border-gray-100 shadow-sm overflow-hidden">
          {isLoading ? (
            <div className="divide-y divide-gray-50">
              {[1,2,3].map((i) => (
                <div key={i} className="flex gap-4 p-6 animate-pulse">
                  <div className="w-10 h-10 rounded-full bg-gray-200 shrink-0" />
                  <div className="flex-1 space-y-2">
                    <div className="h-4 bg-gray-200 rounded w-40" />
                    <div className="h-3 bg-gray-100 rounded w-64" />
                    <div className="h-3 bg-gray-100 rounded w-48" />
                  </div>
                </div>
              ))}
            </div>
          ) : sorted.length === 0 ? (
            <div className="flex flex-col items-center justify-center py-20 text-center">
              <div className="w-14 h-14 bg-gray-50 rounded-2xl flex items-center justify-center mb-4">
                <svg className="w-7 h-7 text-gray-300" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
                </svg>
              </div>
              <p className="font-medium text-gray-600">Talep bulunamadı</p>
              <p className="text-sm text-gray-400 mt-1">Bu kategoride henüz randevu talebi yok.</p>
            </div>
          ) : (
            <div className="divide-y divide-gray-50">
              {sorted.map((booking) => (
                <BookingCard
                  key={booking.id}
                  booking={booking}
                  onApprove={() => approveMutation.mutate(booking.id)}
                  onReject={() => rejectMutation.mutate(booking.id)}
                  isApproving={approveMutation.isPending && approveMutation.variables === booking.id}
                  isRejecting={rejectMutation.isPending && rejectMutation.variables === booking.id}
                />
              ))}
            </div>
          )}
        </div>

      </div>
    </Layout>
  )
}

function BookingCard({ booking, onApprove, onReject, isApproving, isRejecting }: {
  booking: BookingResponseDto
  onApprove: () => void
  onReject: () => void
  isApproving: boolean
  isRejecting: boolean
}) {
  const st = STATUS_STYLE[booking.status]

  return (
    <div className="p-6 hover:bg-gray-50/50 transition-colors">
      <div className="flex items-start gap-4">

        {/* Avatar */}
        <div className="w-10 h-10 rounded-full bg-gradient-to-br from-indigo-400 to-purple-500 flex items-center justify-center text-white text-sm font-bold shrink-0">
          {booking.menteeName.split(' ').map((w) => w[0]).slice(0, 2).join('').toUpperCase()}
        </div>

        {/* Bilgiler */}
        <div className="flex-1 min-w-0">
          <div className="flex items-center gap-2 flex-wrap mb-1">
            <p className="font-semibold text-gray-900">{booking.menteeName}</p>
            <span className={`text-xs font-medium px-2.5 py-0.5 rounded-full border ${st.cls}`}>
              {st.label}
            </span>
          </div>

          {/* Tarih/saat */}
          <div className="flex items-center gap-1.5 text-sm text-gray-600 mb-1">
            <svg className="w-4 h-4 text-gray-400 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
            </svg>
            <span className="font-medium">{formatDate(booking.startTime)}</span>
            <span className="text-gray-400">·</span>
            <span>{formatTime(booking.startTime)} – {formatTime(booking.endTime)}</span>
            <span className="text-gray-400">·</span>
            <span className="text-gray-500">{formatDuration(booking.startTime, booking.endTime)}</span>
          </div>

          {/* Not */}
          {booking.note && (
            <p className="text-sm text-gray-400 italic truncate">"{booking.note}"</p>
          )}

          {/* Alt bilgi */}
          <div className="flex items-center justify-between mt-3">
            <p className="text-xs text-gray-400">
              Talep: {new Date(booking.createdAt).toLocaleDateString('tr-TR', { day: 'numeric', month: 'long' })}
            </p>
            <p className="text-base font-bold text-gray-800">₺{booking.price}</p>
          </div>
        </div>
      </div>

      {/* Aksiyon butonları — sadece Pending */}
      {booking.status === 'Pending' && (
        <div className="flex gap-2 mt-4 ml-14">
          <button
            onClick={onApprove}
            disabled={isApproving || isRejecting}
            className="flex items-center gap-1.5 px-5 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-sm font-semibold rounded-xl transition-colors disabled:opacity-50"
          >
            <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M5 13l4 4L19 7" />
            </svg>
            {isApproving ? 'Onaylanıyor...' : 'Onayla'}
          </button>
          <button
            onClick={onReject}
            disabled={isApproving || isRejecting}
            className="flex items-center gap-1.5 px-5 py-2 bg-white border border-gray-200 hover:border-red-300 hover:text-red-500 text-gray-600 text-sm font-semibold rounded-xl transition-colors disabled:opacity-50"
          >
            <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
            </svg>
            {isRejecting ? 'Reddediliyor...' : 'Reddet'}
          </button>
        </div>
      )}
    </div>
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
