import { useState, useEffect } from 'react'
import { useQuery, useQueryClient } from '@tanstack/react-query'
import Layout from '../../components/layout/Layout'
import { getMyAvailabilities, createAvailabilities, deleteAvailability } from '../../api/availability'

const DAYS = [
  { value: 1, label: 'Pzt' },
  { value: 2, label: 'Sal' },
  { value: 3, label: 'Çar' },
  { value: 4, label: 'Per' },
  { value: 5, label: 'Cum' },
  { value: 6, label: 'Cmt' },
  { value: 0, label: 'Paz' },
]

const HOURS = Array.from({ length: 14 }, (_, i) => i + 8) // 08 – 21

// Grid state: selected[day][hour] = true/false
type Grid = Record<number, Record<number, boolean>>

const DAY_NAME_TO_NUM: Record<string, number> = {
  Sunday: 0, Monday: 1, Tuesday: 2, Wednesday: 3,
  Thursday: 4, Friday: 5, Saturday: 6,
}

function buildGridFromAvailabilities(list: { dayOfWeek: number | string; startTime: string; endTime: string }[]): Grid {
  const grid: Grid = {}
  DAYS.forEach(({ value }) => { grid[value] = {} })
  list.forEach(({ dayOfWeek, startTime, endTime }) => {
    const dayNum = typeof dayOfWeek === 'string' ? DAY_NAME_TO_NUM[dayOfWeek] ?? -1 : dayOfWeek
    if (dayNum === -1 || !grid[dayNum]) return
    const start = parseInt(startTime.slice(0, 2))
    const end   = parseInt(endTime.slice(0, 2))
    for (let h = start; h < end; h++) {
      if (HOURS.includes(h)) grid[dayNum][h] = true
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
    const hours = HOURS.filter((h) => grid[day]?.[h])
    if (!hours.length) return
    let blockStart = hours[0]
    for (let i = 1; i <= hours.length; i++) {
      if (i === hours.length || hours[i] !== hours[i - 1] + 1) {
        dtos.push({
          dayOfWeek: DAY_NUM_TO_NAME[day],
          startTime: `${String(blockStart).padStart(2, '0')}:00:00`,
          endTime:   `${String(hours[i - 1] + 1).padStart(2, '0')}:00:00`,
        })
        if (i < hours.length) blockStart = hours[i]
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

  const { data: existing = [], isLoading } = useQuery({
    queryKey: ['mentor', 'availability'],
    queryFn: getMyAvailabilities,
  })

  useEffect(() => {
    if (existing.length > 0) setGrid(buildGridFromAvailabilities(existing))
  }, [existing])

  function toggleCell(day: number, hour: number, forceValue?: boolean) {
    setGrid((prev) => ({
      ...prev,
      [day]: { ...prev[day], [hour]: forceValue ?? !prev[day]?.[hour] },
    }))
  }

  function handleMouseDown(day: number, hour: number) {
    const newVal = !grid[day]?.[hour]
    setDragging(newVal)
    toggleCell(day, hour, newVal)
  }

  function handleMouseEnter(day: number, hour: number) {
    if (dragging === null) return
    toggleCell(day, hour, dragging)
  }

  async function handleSave() {
    setSaving(true)
    setErrorMsg('')
    setSaveMsg('')
    try {
      await Promise.all(existing.map((a) => deleteAvailability(a.id)))
      const dtos = gridToDto(grid)
      if (dtos.length > 0) await createAvailabilities(dtos)
      queryClient.invalidateQueries({ queryKey: ['mentor', 'availability'] })
      setSaveMsg('Müsaitlik bilgilerin kaydedildi.')
      setTimeout(() => setSaveMsg(''), 3000)
    } catch {
      setErrorMsg('Kaydedilirken bir hata oluştu.')
    } finally {
      setSaving(false)
    }
  }

  const selectedCount = DAYS.reduce((acc, { value }) =>
    acc + HOURS.filter((h) => grid[value]?.[h]).length, 0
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
              const count = HOURS.filter((h) => grid[value]?.[h]).length
              return (
                <div key={value} className="py-3 text-center border-r border-gray-100 last:border-r-0">
                  <p className="text-sm font-semibold text-gray-700">{label}</p>
                  {count > 0 && (
                    <p className="text-xs text-indigo-500 font-medium">{count} saat</p>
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
            HOURS.map((hour) => (
              <div
                key={hour}
                className="grid border-b border-gray-50 last:border-b-0"
                style={{ gridTemplateColumns: '4rem repeat(7, 1fr)' }}
              >
                {/* Saat etiketi */}
                <div className="py-2 px-2 text-xs text-gray-400 text-right pr-3 border-r border-gray-100 flex items-center justify-end">
                  {String(hour).padStart(2, '0')}:00
                </div>

                {/* Hücreler */}
                {DAYS.map(({ value: day }) => {
                  const selected = !!grid[day]?.[hour]
                  return (
                    <div
                      key={day}
                      onMouseDown={() => handleMouseDown(day, hour)}
                      onMouseEnter={() => handleMouseEnter(day, hour)}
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
