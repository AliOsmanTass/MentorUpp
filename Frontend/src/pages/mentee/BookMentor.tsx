import { useState, useMemo } from 'react'
import { useParams, useNavigate, Link } from 'react-router-dom'
import { useQuery } from '@tanstack/react-query'
import Layout from '../../components/layout/Layout'
import { useMentorById } from '../../hooks/useMentors'
import { useCreateBooking } from '../../hooks/useAppointments'
import { useAuthStore } from '../../store/authStore'
import { getMentorAvailability } from '../../api/availability'
import type { Level } from '../../types'

const DAY_NAME_TO_NUM: Record<string, number> = {
  Sunday: 0, Monday: 1, Tuesday: 2, Wednesday: 3,
  Thursday: 4, Friday: 5, Saturday: 6,
}

// ─── Sabitler ─────────────────────────────────────────────────────────

const DURATION_OPTIONS = [
  { label: '30 dk',  minutes: 30  },
  { label: '1 saat', minutes: 60  },
  { label: '1.5 sa', minutes: 90  },
  { label: '2 saat', minutes: 120 },
]

const TIME_SLOTS = Array.from({ length: 20 }, (_, i) => {
  const hour   = Math.floor(i / 2) + 9
  const minute = i % 2 === 0 ? '00' : '30'
  return `${String(hour).padStart(2, '0')}:${minute}`
})

const LEVEL_LABEL: Record<Level, string> = {
  Beginner:     'Başlangıç',
  Intermediate: 'Orta',
  Advanced:     'İleri',
}

// ─── Yardımcılar ──────────────────────────────────────────────────────

function toLocalDateString(date: Date) {
  return date.toISOString().split('T')[0]
}

function addDays(date: Date, days: number) {
  const d = new Date(date)
  d.setDate(d.getDate() + days)
  return d
}

function formatDisplayDate(isoDate: string) {
  return new Date(isoDate).toLocaleDateString('tr-TR', {
    weekday: 'long', day: 'numeric', month: 'long', year: 'numeric',
  })
}

function buildDateTime(date: string, time: string): string {
  return new Date(`${date}T${time}:00`).toISOString()
}

function addMinutes(isoString: string, minutes: number): string {
  const d = new Date(isoString)
  d.setMinutes(d.getMinutes() + minutes)
  return d.toISOString()
}

function calculateTotal(pricePerHour: number, minutes: number) {
  return ((pricePerHour / 60) * minutes).toFixed(0)
}

// ─── Bileşen ──────────────────────────────────────────────────────────

export default function BookMentor() {
  const { id }     = useParams<{ id: string }>()
  const navigate   = useNavigate()
  const user       = useAuthStore((s) => s.user)

  const { data: mentor, isLoading } = useMentorById(id ?? '')
  const { mutate: createBooking, isPending, isSuccess, isError, error } = useCreateBooking()

  const { data: availabilities = [] } = useQuery({
    queryKey: ['availability', mentor?.userId],
    queryFn: () => getMentorAvailability(mentor!.userId),
    enabled: !!mentor?.userId,
  })

  // dayOfWeek (number) -> { startHour, endHour }[]
  const availMap = useMemo(() => {
    const map: Record<number, { start: number; end: number }[]> = {}
    availabilities.forEach((a) => {
      const dayNum = typeof a.dayOfWeek === 'string'
        ? DAY_NAME_TO_NUM[a.dayOfWeek as string] ?? -1
        : Number(a.dayOfWeek)
      if (dayNum === -1) return
      if (!map[dayNum]) map[dayNum] = []
      map[dayNum].push({
        start: parseInt(String(a.startTime).slice(0, 2)),
        end:   parseInt(String(a.endTime).slice(0, 2)),
      })
    })
    return map
  }, [availabilities])

  const hasAvailability = availabilities.length > 0

  function isDayAvailable(date: Date) {
    if (!hasAvailability) return true // müsaitlik tanımlanmamışsa tüm günler açık
    return !!availMap[date.getDay()]?.length
  }

  function isTimeAvailable(time: string) {
    if (!selectedDate || !hasAvailability) return true
    const dayNum = new Date(selectedDate + 'T12:00:00').getDay()
    const slots  = availMap[dayNum]
    if (!slots?.length) return false
    const hour = parseInt(time.slice(0, 2))
    const min  = parseInt(time.slice(3, 5))
    return slots.some((s) => hour >= s.start && (hour < s.end || (hour === s.end - 1 && min === 0)))
  }

  const today = toLocalDateString(new Date())

  // ─── Form state ───────────────────────────────────────────────────
  const [selectedDate, setSelectedDate]         = useState<string>('')
  const [selectedTime, setSelectedTime]         = useState<string>('')
  const [selectedDuration, setSelectedDuration] = useState<number>(60)
  const [note, setNote]                         = useState<string>('')

  // Takvim için gösterilen hafta başlangıcı
  const [weekStart, setWeekStart] = useState<Date>(() => {
    const d = new Date()
    d.setHours(0, 0, 0, 0)
    return d
  })

  const weekDays = useMemo(
    () => Array.from({ length: 7 }, (_, i) => addDays(weekStart, i)),
    [weekStart],
  )

  const startISO = selectedDate && selectedTime
    ? buildDateTime(selectedDate, selectedTime)
    : null
  const endISO = startISO ? addMinutes(startISO, selectedDuration) : null

  const totalPrice = mentor ? calculateTotal(mentor.price, selectedDuration) : '0'

  const canSubmit = !!selectedDate && !!selectedTime && !isPending

  // ─── Gönderim ────────────────────────────────────────────────────
  const handleSubmit = () => {
    if (!canSubmit || !user || !mentor || !startISO || !endISO) return

    createBooking(
      {
        mentorId:  mentor.id,
        menteeId:  user.id,
        startTime: startISO,
        endTime:   endISO,
        note:      note.trim() || undefined,
      },
      {
        onSuccess: () => {
          setTimeout(() => navigate('/my-bookings'), 2000)
        },
      },
    )
  }

  // ─── Yükleme / hata ──────────────────────────────────────────────
  if (isLoading) return <LoadingSkeleton />

  if (!mentor) {
    return (
      <Layout>
        <div className="flex flex-col items-center justify-center py-32 text-center">
          <p className="font-semibold text-gray-700">Mentor bulunamadı.</p>
          <Link to="/mentors" className="mt-4 text-sm text-indigo-600 hover:underline">
            ← Mentor listesine dön
          </Link>
        </div>
      </Layout>
    )
  }

  const initials = mentor.userName.split(' ').map((w) => w[0]).slice(0, 2).join('').toUpperCase()

  // ─── Başarı ekranı ───────────────────────────────────────────────
  if (isSuccess) {
    return (
      <Layout>
        <div className="max-w-md mx-auto flex flex-col items-center justify-center py-24 text-center space-y-5">
          <div className="w-20 h-20 rounded-full bg-green-100 flex items-center justify-center">
            <svg className="w-10 h-10 text-green-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M5 13l4 4L19 7" />
            </svg>
          </div>
          <h2 className="text-2xl font-bold text-gray-800">Talep Gönderildi!</h2>
          <p className="text-gray-500 text-sm leading-relaxed">
            Randevu talebiniz <span className="font-semibold text-gray-700">{mentor.userName}</span>'a iletildi.
            Onaylandığında bildirim alacaksınız.
          </p>
          <Link
            to="/my-bookings"
            className="mt-2 inline-flex items-center gap-2 bg-indigo-600 hover:bg-indigo-700 text-white font-semibold text-sm px-6 py-3 rounded-xl transition-colors"
          >
            Randevularıma Git →
          </Link>
        </div>
      </Layout>
    )
  }

  return (
    <Layout>
      <div className="max-w-5xl mx-auto space-y-6">

        {/* Geri butonu */}
        <button
          onClick={() => navigate(-1)}
          className="flex items-center gap-1.5 text-sm text-gray-500 hover:text-indigo-600 transition-colors"
        >
          <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 19l-7-7 7-7" />
          </svg>
          Geri
        </button>

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">

          {/* ── Sol: Form ── */}
          <div className="lg:col-span-2 space-y-5">

            {/* Mentor mini kart */}
            <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-5 flex items-center gap-4">
              <div className="w-14 h-14 rounded-xl bg-gradient-to-br from-indigo-400 to-purple-500 flex items-center justify-center text-white font-bold text-lg shrink-0">
                {initials}
              </div>
              <div className="flex-1 min-w-0">
                <p className="font-semibold text-gray-900">{mentor.userName}</p>
                <p className="text-xs text-gray-400 mt-0.5">
                  {LEVEL_LABEL[mentor.experienceLevel]} · {mentor.categories.map((c) => c.categoryName).slice(0, 2).join(', ')}
                </p>
              </div>
              <div className="text-right shrink-0">
                <p className="text-lg font-bold text-indigo-600">₺{mentor.price}</p>
                <p className="text-xs text-gray-400">/ saat</p>
              </div>
            </div>

            {/* ── 1. Tarih seçimi ── */}
            <FormSection step={1} title="Tarih Seçin">
              {/* Hafta navigasyonu */}
              <div className="flex items-center justify-between mb-4">
                <button
                  onClick={() => setWeekStart((d) => addDays(d, -7))}
                  disabled={toLocalDateString(weekStart) <= today}
                  className="p-1.5 rounded-lg hover:bg-gray-100 disabled:opacity-30 disabled:cursor-not-allowed transition-colors"
                >
                  <svg className="w-4 h-4 text-gray-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 19l-7-7 7-7" />
                  </svg>
                </button>
                <span className="text-sm font-medium text-gray-600">
                  {weekDays[0].toLocaleDateString('tr-TR', { day: 'numeric', month: 'long' })}
                  {' – '}
                  {weekDays[6].toLocaleDateString('tr-TR', { day: 'numeric', month: 'long', year: 'numeric' })}
                </span>
                <button
                  onClick={() => setWeekStart((d) => addDays(d, 7))}
                  className="p-1.5 rounded-lg hover:bg-gray-100 transition-colors"
                >
                  <svg className="w-4 h-4 text-gray-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 5l7 7-7 7" />
                  </svg>
                </button>
              </div>

              {/* Gün kartları */}
              <div className="grid grid-cols-7 gap-1.5">
                {weekDays.map((day) => {
                  const iso        = toLocalDateString(day)
                  const isPast     = iso < today
                  const unavailable = !isDayAvailable(day)
                  const isDisabled  = isPast || unavailable
                  const isSelected  = iso === selectedDate
                  const dayName    = day.toLocaleDateString('tr-TR', { weekday: 'short' })
                  const dayNum     = day.getDate()

                  return (
                    <button
                      key={iso}
                      disabled={isDisabled}
                      onClick={() => { setSelectedDate(iso); setSelectedTime('') }}
                      className={`flex flex-col items-center py-3 rounded-xl text-sm transition-all
                        ${isSelected
                          ? 'bg-indigo-600 text-white shadow-md shadow-indigo-200 scale-105'
                          : isDisabled
                            ? 'text-gray-300 cursor-not-allowed bg-gray-50'
                            : 'bg-gray-50 hover:bg-indigo-50 text-gray-700 hover:text-indigo-600 border border-gray-100'
                        }
                      `}
                    >
                      <span className="text-xs font-medium uppercase tracking-wide">{dayName}</span>
                      <span className="text-base font-bold mt-0.5">{dayNum}</span>
                      {unavailable && !isPast && (
                        <span className="text-[9px] mt-0.5 text-gray-300">Müsait değil</span>
                      )}
                    </button>
                  )
                })}
              </div>
            </FormSection>

            {/* ── 2. Saat seçimi ── */}
            <FormSection step={2} title="Saat Seçin">
              {!selectedDate ? (
                <p className="text-sm text-gray-400 py-2">Önce bir tarih seçin.</p>
              ) : (
                <div className="grid grid-cols-4 sm:grid-cols-5 gap-2">
                  {TIME_SLOTS.map((slot) => {
                    const available = isTimeAvailable(slot)
                    return (
                      <button
                        key={slot}
                        disabled={!available}
                        onClick={() => setSelectedTime(slot)}
                        className={`py-2.5 rounded-xl text-sm font-medium transition-all
                          ${selectedTime === slot
                            ? 'bg-indigo-600 text-white shadow-md shadow-indigo-200'
                            : !available
                              ? 'bg-gray-50 text-gray-300 cursor-not-allowed'
                              : 'bg-gray-50 text-gray-600 hover:bg-indigo-50 hover:text-indigo-600 border border-gray-100'
                          }
                        `}
                      >
                        {slot}
                      </button>
                    )
                  })}
                </div>
              )}
              {selectedDate && hasAvailability && TIME_SLOTS.every((s) => !isTimeAvailable(s)) && (
                <p className="text-sm text-gray-400 py-2">Bu gün için müsait saat bulunmuyor.</p>
              )}
            </FormSection>

            {/* ── 3. Süre seçimi ── */}
            <FormSection step={3} title="Süre">
              <div className="flex gap-2 flex-wrap">
                {DURATION_OPTIONS.map(({ label, minutes }) => (
                  <button
                    key={minutes}
                    onClick={() => setSelectedDuration(minutes)}
                    className={`px-5 py-2.5 rounded-xl text-sm font-semibold transition-all
                      ${selectedDuration === minutes
                        ? 'bg-indigo-600 text-white shadow-md shadow-indigo-200'
                        : 'bg-gray-50 text-gray-600 hover:bg-indigo-50 hover:text-indigo-600 border border-gray-100'
                      }
                    `}
                  >
                    {label}
                  </button>
                ))}
              </div>
            </FormSection>

            {/* ── 4. Not ── */}
            <FormSection step={4} title="Not (isteğe bağlı)">
              <textarea
                rows={3}
                value={note}
                onChange={(e) => setNote(e.target.value)}
                placeholder="Mentora iletmek istediğin bir not var mı? Hangi konuyu konuşmak istediğini yazabilirsin..."
                className="w-full rounded-xl border border-gray-200 px-4 py-3 text-sm text-gray-700 placeholder-gray-400 focus:outline-none focus:ring-2 focus:ring-indigo-300 focus:border-transparent resize-none transition"
              />
            </FormSection>

          </div>

          {/* ── Sağ: Özet kartı ── */}
          <div className="lg:col-span-1">
            <div className="sticky top-6 space-y-4">
              <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6 space-y-5">
                <h3 className="font-semibold text-gray-800 text-base">Randevu Özeti</h3>

                <div className="space-y-3">
                  <SummaryRow
                    icon={<CalendarIcon />}
                    label="Tarih"
                    value={selectedDate ? formatDisplayDate(selectedDate) : '—'}
                    highlight={!!selectedDate}
                  />
                  <SummaryRow
                    icon={<ClockIcon />}
                    label="Saat"
                    value={selectedTime || '—'}
                    highlight={!!selectedTime}
                  />
                  <SummaryRow
                    icon={<TimerIcon />}
                    label="Süre"
                    value={DURATION_OPTIONS.find((d) => d.minutes === selectedDuration)?.label ?? '—'}
                    highlight
                  />
                </div>

                <div className="border-t border-gray-100 pt-4">
                  <div className="flex items-center justify-between">
                    <span className="text-sm text-gray-500">Toplam</span>
                    <span className="text-xl font-bold text-indigo-600">₺{totalPrice}</span>
                  </div>
                  <p className="text-xs text-gray-400 mt-1">
                    ₺{mentor.price}/sa × {DURATION_OPTIONS.find((d) => d.minutes === selectedDuration)?.label}
                  </p>
                </div>

                {isError && (
                  <div className="bg-red-50 border border-red-100 text-red-600 rounded-xl px-4 py-3 text-xs">
                    {(error as { response?: { data?: { message?: string } } })?.response?.data?.message
                      ?? 'Bir hata oluştu, lütfen tekrar deneyin.'}
                  </div>
                )}

                <button
                  onClick={handleSubmit}
                  disabled={!canSubmit}
                  className={`w-full py-3.5 rounded-xl font-semibold text-sm transition-all
                    ${canSubmit
                      ? 'bg-gradient-to-r from-indigo-600 to-purple-600 hover:from-indigo-700 hover:to-purple-700 text-white shadow-md hover:shadow-lg hover:-translate-y-0.5'
                      : 'bg-gray-100 text-gray-400 cursor-not-allowed'
                    }
                  `}
                >
                  {isPending ? (
                    <span className="flex items-center justify-center gap-2">
                      <svg className="w-4 h-4 animate-spin" fill="none" viewBox="0 0 24 24">
                        <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
                        <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8v8z" />
                      </svg>
                      Gönderiliyor...
                    </span>
                  ) : 'Randevu Talebi Gönder'}
                </button>

                {!canSubmit && !isPending && (
                  <p className="text-xs text-center text-gray-400">
                    Devam etmek için tarih ve saat seçin
                  </p>
                )}
              </div>

              <p className="text-xs text-center text-gray-400 px-2 leading-relaxed">
                Talep gönderildikten sonra mentor onaylayana kadar randevu kesinleşmez.
              </p>
            </div>
          </div>

        </div>
      </div>
    </Layout>
  )
}

// ─── Yardımcı bileşenler ──────────────────────────────────────────────

function FormSection({ step, title, children }: { step: number; title: string; children: React.ReactNode }) {
  return (
    <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6">
      <div className="flex items-center gap-3 mb-5">
        <div className="w-7 h-7 rounded-full bg-indigo-600 text-white text-xs font-bold flex items-center justify-center shrink-0">
          {step}
        </div>
        <h2 className="font-semibold text-gray-800">{title}</h2>
      </div>
      {children}
    </div>
  )
}

function SummaryRow({ icon, label, value, highlight }: {
  icon: React.ReactNode
  label: string
  value: string
  highlight?: boolean
}) {
  return (
    <div className="flex items-start gap-3">
      <div className="text-gray-400 mt-0.5 shrink-0">{icon}</div>
      <div className="flex-1 min-w-0">
        <p className="text-xs text-gray-400">{label}</p>
        <p className={`text-sm font-medium mt-0.5 ${highlight && value !== '—' ? 'text-gray-800' : 'text-gray-400'}`}>
          {value}
        </p>
      </div>
    </div>
  )
}

function LoadingSkeleton() {
  return (
    <Layout>
      <div className="max-w-5xl mx-auto animate-pulse space-y-6">
        <div className="h-4 bg-gray-200 rounded w-16" />
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <div className="lg:col-span-2 space-y-5">
            {[1, 2, 3, 4].map((i) => (
              <div key={i} className="bg-white rounded-2xl border border-gray-100 p-6">
                <div className="h-5 bg-gray-200 rounded w-32 mb-4" />
                <div className="h-20 bg-gray-100 rounded-xl" />
              </div>
            ))}
          </div>
          <div className="bg-white rounded-2xl border border-gray-100 p-6 h-64" />
        </div>
      </div>
    </Layout>
  )
}

function CalendarIcon() {
  return (
    <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
    </svg>
  )
}

function ClockIcon() {
  return (
    <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
    </svg>
  )
}

function TimerIcon() {
  return (
    <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
    </svg>
  )
}
