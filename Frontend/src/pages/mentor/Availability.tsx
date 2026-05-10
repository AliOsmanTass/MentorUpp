import { useState, useEffect } from 'react'
import { useQuery, useQueryClient } from '@tanstack/react-query'
import Layout from '../../components/layout/Layout'
import { getMyAvailabilities, createAvailabilities, deleteAvailability, generateSlots } from '../../api/availability'

const DAYS = [
  { value: 1, label: 'Pzt' },
  { value: 2, label: 'Sal' },
  { value: 3, label: 'Çar' },
  { value: 4, label: 'Per' },
  { value: 5, label: 'Cum' },
  { value: 6, label: 'Cmt' },
  { value: 0, label: 'Paz' },
]

const TIME_SLOTS = Array.from({ length: 26 }, (_, i) => {
  const totalMinutes = 8 * 60 + i * 30
  const hour = Math.floor(totalMinutes / 60)
  const minute = totalMinutes % 60
  return `${String(hour).padStart(2, '0')}:${String(minute).padStart(2, '0')}`
})

// Grid state: selected[day][hour] = true/false
type Grid = Record<number, Record<string, boolean>>

const DAY_NAME_TO_NUM: Record<string, number> = {
  Sunday: 0, Monday: 1, Tuesday: 2, Wednesday: 3,
  Thursday: 4, Friday: 5, Saturday: 6,
}

function parseTimeToMinutes(time: string) {
  const [h, m] = time.split(':').map((v) => parseInt(v, 10))
  return h * 60 + (m || 0)
}

function minutesToTime(totalMinutes: number) {
  const hour = Math.floor(totalMinutes / 60)
  const minute = totalMinutes % 60
  return `${String(hour).padStart(2, '0')}:${String(minute).padStart(2, '0')}`
}

function toLocalDateString(date: Date) {
  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${year}-${month}-${day}`
}

function addDays(date: Date, days: number) {
  const d = new Date(date)
  d.setDate(d.getDate() + days)
  return d
}

function buildGridFromAvailabilities(list: { dayOfWeek: number | string; startTime: string; endTime: string }[]): Grid {
  const grid: Grid = {}
  DAYS.forEach(({ value }) => { grid[value] = {} })
  list.forEach(({ dayOfWeek, startTime, endTime }) => {
    const dayNum = typeof dayOfWeek === 'string' ? DAY_NAME_TO_NUM[dayOfWeek] ?? -1 : dayOfWeek
    if (dayNum === -1 || !grid[dayNum]) return
    const start = parseTimeToMinutes(startTime)
    const end   = parseTimeToMinutes(endTime)
    for (let m = start; m < end; m += 30) {
      const key = minutesToTime(m)
      if (TIME_SLOTS.includes(key)) grid[dayNum][key] = true
    }
  })
  return grid
}

const DAY_NUM_TO_NAME: Record<number, string> = {
  0: 'Sunday', 1: 'Monday', 2: 'Tuesday', 3: 'Wednesday',
  4: 'Thursday', 5: 'Friday', 6: 'Saturday',
}

function gridToDto(grid: Grid) {
  const dtos: { dayOfWeek: string; startTime: string; endTime: string }[] = []
  DAYS.forEach(({ value: day }) => {
    const times = TIME_SLOTS.filter((t) => grid[day]?.[t]).map(parseTimeToMinutes)
    if (!times.length) return
    times.sort((a, b) => a - b)
    let blockStart = times[0]
    for (let i = 1; i <= times.length; i++) {
      if (i === times.length || times[i] !== times[i - 1] + 30) {
        const blockEnd = times[i - 1] + 30
        dtos.push({
          dayOfWeek: DAY_NUM_TO_NAME[day],
          startTime: `${minutesToTime(blockStart)}:00`,
          endTime:   `${minutesToTime(blockEnd)}:00`,
        })
        if (i < times.length) blockStart = times[i]
      }
    }
  })
  return dtos
}

export default function Availability() {
  const queryClient = useQueryClient()
  const [grid,     setGrid]     = useState<Grid>(() => { const g: Grid = {}; DAYS.forEach(({ value }) => { g[value] = {} }); return g })
  const [dragging, setDragging] = useState<boolean | null>(null) // true=select, false=deselect
  const [saveMsg,  setSaveMsg]  = useState('')
  const [errorMsg, setErrorMsg] = useState('')
  const [saving,   setSaving]   = useState(false)
  const [rangeStart, setRangeStart] = useState('')
  const [rangeEnd, setRangeEnd] = useState('')
  const [weekStart, setWeekStart] = useState<Date>(() => {
    const d = new Date()
    d.setHours(0, 0, 0, 0)
    return d
  })

  const weekEnd = addDays(weekStart, 6)

  const { data: existing = [], isLoading } = useQuery({
    queryKey: ['mentor', 'availability'],
    queryFn: getMyAvailabilities,
  })

  useEffect(() => {
    if (existing.length > 0) setGrid(buildGridFromAvailabilities(existing))
  }, [existing])

  function toggleCell(day: number, time: string, forceValue?: boolean) {
    setGrid((prev) => ({
      ...prev,
      [day]: { ...prev[day], [time]: forceValue ?? !prev[day]?.[time] },
    }))
  }

  function handleMouseDown(day: number, time: string) {
    const newVal = !grid[day]?.[time]
    setDragging(newVal)
    toggleCell(day, time, newVal)
  }

  function handleMouseEnter(day: number, time: string) {
    if (dragging === null) return
    toggleCell(day, time, dragging)
  }

  async function handleSave() {
    setSaving(true)
    setErrorMsg('')
    setSaveMsg('')
    try {
      if (!rangeStart || !rangeEnd) {
        setErrorMsg('Tarih araligi secmelisin.')
        return
      }
      if (rangeStart > rangeEnd) {
        setErrorMsg('Baslangic tarihi bitis tarihinden once olmalidir.')
        return
      }
      await Promise.all(existing.map((a) => deleteAvailability(a.id)))
      const dtos = gridToDto(grid)
      if (dtos.length > 0) {
        await createAvailabilities(dtos)
        await generateSlots({
          startDate: rangeStart,
          endDate: rangeEnd,
          slotDurationMinutes: 30,
        })
      }
      queryClient.invalidateQueries({ queryKey: ['mentor', 'availability'] })
      setSaveMsg('Müsaitlik bilgilerin kaydedildi.')
      setTimeout(() => setSaveMsg(''), 3000)
    } catch (err) {
      const message = (err as { response?: { data?: { message?: string } } })?.response?.data?.message
      setErrorMsg(message || 'Kaydedilirken bir hata oluştu.')
    } finally {
      setSaving(false)
    }
  }

  const selectedCount = DAYS.reduce((acc, { value }) =>
    acc + TIME_SLOTS.filter((t) => grid[value]?.[t]).length, 0
  )

  return (
    <Layout>
      <div
        className="max-w-4xl mx-auto space-y-5"
        onMouseUp={() => setDragging(null)}
        onMouseLeave={() => setDragging(null)}
      >

        {/* Başlık */}
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-2xl font-bold text-gray-900">Müsaitlik</h1>
            <p className="text-sm text-gray-500 mt-1">
              Müsait olduğun saat bloklarına tıkla veya sürükle
            </p>
          </div>
          <button
            onClick={handleSave}
            disabled={saving}
            className="px-5 py-2.5 bg-gradient-to-r from-indigo-600 to-purple-600 hover:from-indigo-700 hover:to-purple-700 text-white text-sm font-semibold rounded-xl shadow-sm transition-all disabled:opacity-60"
          >
            {saving ? 'Kaydediliyor...' : 'Kaydet'}
          </button>
        </div>

        {/* Tarih araligi */}
        <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-4">
          <div className="flex items-center justify-between mb-3">
            <div className="flex items-center gap-2 text-sm text-gray-600">
              <button
                onClick={() => setWeekStart((d) => addDays(d, -7))}
                className="p-1.5 rounded-lg hover:bg-gray-100 transition-colors"
              >
                <svg className="w-4 h-4 text-gray-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 19l-7-7 7-7" />
                </svg>
              </button>
              <span className="font-medium text-gray-700">
                {weekStart.toLocaleDateString('tr-TR', { day: 'numeric', month: 'long' })}
                {' – '}
                {weekEnd.toLocaleDateString('tr-TR', { day: 'numeric', month: 'long', year: 'numeric' })}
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
            <button
              onClick={() => {
                setRangeStart(toLocalDateString(weekStart))
                setRangeEnd(toLocalDateString(weekEnd))
              }}
              className="text-xs text-indigo-600 hover:underline"
            >
              Haftayi aralik olarak sec
            </button>
          </div>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
            <label className="text-sm text-gray-600">
              Baslangic tarihi
              <input
                type="date"
                value={rangeStart}
                onChange={(e) => setRangeStart(e.target.value)}
                className="mt-1 w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-300"
              />
            </label>
            <label className="text-sm text-gray-600">
              Bitis tarihi
              <input
                type="date"
                value={rangeEnd}
                onChange={(e) => setRangeEnd(e.target.value)}
                className="mt-1 w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-300"
              />
            </label>
          </div>
          <p className="text-xs text-gray-400 mt-2">
            Bu aralik icin 30 dakikalik slotlar olusturulur.
          </p>
        </div>

        {/* Bildirimler */}
        {saveMsg && (
          <div className="flex items-center gap-2 bg-green-50 border border-green-100 text-green-700 rounded-xl px-4 py-3 text-sm">
            <svg className="w-4 h-4 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M5 13l4 4L19 7" />
            </svg>
            {saveMsg}
          </div>
        )}
        {errorMsg && (
          <div className="bg-red-50 border border-red-100 text-red-600 rounded-xl px-4 py-3 text-sm">{errorMsg}</div>
        )}

        {/* Grid */}
        <div className="bg-white rounded-2xl border border-gray-100 shadow-sm overflow-hidden select-none">

          {/* Gün başlıkları */}
          <div className="grid border-b border-gray-100" style={{ gridTemplateColumns: '4rem repeat(7, 1fr)' }}>
            <div className="py-3 px-2 text-xs text-gray-400 font-medium text-center border-r border-gray-100" />
            {DAYS.map(({ value, label }) => {
              const count = TIME_SLOTS.filter((t) => grid[value]?.[t]).length
              const totalMinutes = count * 30
              const hours = Math.floor(totalMinutes / 60)
              const minutes = totalMinutes % 60
              const durationLabel = hours > 0
                ? `${hours} saat${minutes ? ` ${minutes} dk` : ''}`
                : `${minutes} dk`
              return (
                <div key={value} className="py-3 text-center border-r border-gray-100 last:border-r-0">
                  <p className="text-sm font-semibold text-gray-700">{label}</p>
                  {count > 0 && (
                    <p className="text-xs text-indigo-500 font-medium">{durationLabel}</p>
                  )}
                </div>
              )
            })}
          </div>

          {/* Saat satırları */}
          {isLoading ? (
            <div className="flex items-center justify-center py-16 text-sm text-gray-400 animate-pulse">
              Yükleniyor...
            </div>
          ) : (
            TIME_SLOTS.map((time) => (
              <div
                key={time}
                className="grid border-b border-gray-50 last:border-b-0"
                style={{ gridTemplateColumns: '4rem repeat(7, 1fr)' }}
              >
                {/* Saat etiketi */}
                <div className="py-2 px-2 text-xs text-gray-400 text-right pr-3 border-r border-gray-100 flex items-center justify-end">
                  {time}
                </div>

                {/* Hücreler */}
                {DAYS.map(({ value: day }) => {
                  const selected = !!grid[day]?.[time]
                  return (
                    <div
                      key={day}
                      onMouseDown={() => handleMouseDown(day, time)}
                      onMouseEnter={() => handleMouseEnter(day, time)}
                      className={`h-9 border-r border-gray-50 last:border-r-0 cursor-pointer transition-colors ${
                        selected
                          ? 'bg-indigo-500 hover:bg-indigo-600'
                          : 'hover:bg-indigo-50'
                      }`}
                    />
                  )
                })}
              </div>
            ))
          )}
        </div>

        {/* Özet + ipucu */}
        <div className="flex items-center justify-between text-sm text-gray-400">
          <div className="flex items-center gap-3">
            <div className="flex items-center gap-1.5">
              <div className="w-3 h-3 rounded bg-indigo-500" />
              <span>Müsait</span>
            </div>
            <div className="flex items-center gap-1.5">
              <div className="w-3 h-3 rounded bg-gray-100 border border-gray-200" />
              <span>Müsait değil</span>
            </div>
          </div>
          {selectedCount > 0 && (
            <p className="text-indigo-600 font-medium">{selectedCount} saat seçildi</p>
          )}
        </div>

        <p className="text-xs text-gray-400 text-center">
          Tıkla veya sürükle · Kaydetmek için sağ üstteki butonu kullan
        </p>

      </div>
    </Layout>
  )
}
