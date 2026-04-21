/**
 * MentorList — Mentörleri filtreler ve listeler.
 * Sol panel: kategori, fiyat aralığı, deneyim seviyesi filtreleri.
 * Sağ panel: MentorCard grid'i + sayfalama.
 */

import { useState, useMemo } from 'react'
import Layout from '../../components/layout/Layout'
import MentorCard from '../../components/ui/MentorCard'
import { useMentorSearch, useCategories } from '../../hooks/useMentors'
import type { MentorSearchDto, Level } from '../../types'

const EXPERIENCE_LEVELS: { value: Level; label: string }[] = [
  { value: 'Beginner',     label: 'Başlangıç' },
  { value: 'Intermediate', label: 'Orta'      },
  { value: 'Advanced',     label: 'İleri'     },
]

const PAGE_SIZE = 9

export default function MentorList() {
  // ── Filtre state'leri ─────────────────────────────────────────────
  const [selectedCategories, setSelectedCategories] = useState<string[]>([])
  const [experienceLevel,    setExperienceLevel]    = useState<Level | ''>('')
  const [minPrice,           setMinPrice]           = useState('')
  const [maxPrice,           setMaxPrice]           = useState('')
  const [page,               setPage]               = useState(1)

  // ── Arama parametresi ─────────────────────────────────────────────
  const searchParams = useMemo<MentorSearchDto>(() => ({
    categoryIds:     selectedCategories.length ? selectedCategories : undefined,
    experienceLevel: experienceLevel || undefined,
    minPrice:        minPrice ? Number(minPrice) : undefined,
    maxPrice:        maxPrice ? Number(maxPrice) : undefined,
    page,
    pageSize:        PAGE_SIZE,
  }), [selectedCategories, experienceLevel, minPrice, maxPrice, page])

  const { data, isLoading, isError }  = useMentorSearch(searchParams)
  const { data: categories = [] }     = useCategories()

  const totalPages = data ? Math.ceil(data.totalCount / PAGE_SIZE) : 0

  // ── Kategori toggle ───────────────────────────────────────────────
  function toggleCategory(id: string) {
    setPage(1)
    setSelectedCategories((prev) =>
      prev.includes(id) ? prev.filter((c) => c !== id) : [...prev, id],
    )
  }

  function resetFilters() {
    setSelectedCategories([])
    setExperienceLevel('')
    setMinPrice('')
    setMaxPrice('')
    setPage(1)
  }

  return (
    <Layout>
      <div className="flex flex-col lg:flex-row gap-6">

        {/* ── Filtre paneli ────────────────────────────────────────── */}
        <aside className="w-full lg:w-64 shrink-0 space-y-6">

          {/* Başlık + temizle */}
          <div className="flex items-center justify-between">
            <h2 className="font-semibold text-gray-800">Filtreler</h2>
            <button
              onClick={resetFilters}
              className="text-xs text-indigo-600 hover:underline"
            >
              Temizle
            </button>
          </div>

          {/* Kategoriler */}
          <FilterSection title="Kategoriler">
            <div className="space-y-2 max-h-52 overflow-y-auto pr-1">
              {categories.map((cat) => (
                <label key={cat.id} className="flex items-center gap-2 cursor-pointer group">
                  <input
                    type="checkbox"
                    checked={selectedCategories.includes(cat.id)}
                    onChange={() => toggleCategory(cat.id)}
                    className="w-4 h-4 accent-indigo-600 cursor-pointer"
                  />
                  <span className="text-sm text-gray-600 group-hover:text-gray-900 transition-colors">
                    {cat.name}
                  </span>
                </label>
              ))}
            </div>
          </FilterSection>

          {/* Deneyim seviyesi */}
          <FilterSection title="Deneyim Seviyesi">
            <div className="space-y-2">
              {EXPERIENCE_LEVELS.map(({ value, label }) => (
                <label key={value} className="flex items-center gap-2 cursor-pointer group">
                  <input
                    type="radio"
                    name="experienceLevel"
                    checked={experienceLevel === value}
                    onChange={() => { setExperienceLevel(value); setPage(1) }}
                    className="w-4 h-4 accent-indigo-600 cursor-pointer"
                  />
                  <span className="text-sm text-gray-600 group-hover:text-gray-900 transition-colors">
                    {label}
                  </span>
                </label>
              ))}
              {experienceLevel && (
                <button
                  onClick={() => { setExperienceLevel(''); setPage(1) }}
                  className="text-xs text-gray-400 hover:text-gray-600 mt-1"
                >
                  Seçimi kaldır
                </button>
              )}
            </div>
          </FilterSection>

          {/* Fiyat aralığı */}
          <FilterSection title="Fiyat Aralığı (₺/saat)">
            <div className="flex items-center gap-2">
              <input
                type="number"
                min={0}
                placeholder="Min"
                value={minPrice}
                onChange={(e) => { setMinPrice(e.target.value); setPage(1) }}
                className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-300"
              />
              <span className="text-gray-400 shrink-0">–</span>
              <input
                type="number"
                min={0}
                placeholder="Max"
                value={maxPrice}
                onChange={(e) => { setMaxPrice(e.target.value); setPage(1) }}
                className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-300"
              />
            </div>
          </FilterSection>

        </aside>

        {/* ── Sonuç alanı ─────────────────────────────────────────── */}
        <div className="flex-1 min-w-0">

          {/* Üst bilgi satırı */}
          <div className="flex items-center justify-between mb-5">
            <p className="text-sm text-gray-500">
              {isLoading ? 'Yükleniyor…' : `${data?.totalCount ?? 0} mentor bulundu`}
            </p>
          </div>

          {/* Hata */}
          {isError && (
            <div className="bg-red-50 border border-red-200 text-red-700 rounded-xl px-5 py-4 text-sm">
              Mentorlar yüklenirken bir hata oluştu. Lütfen tekrar deneyin.
            </div>
          )}

          {/* Loading skeleton */}
          {isLoading && (
            <div className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-3 gap-4">
              {Array.from({ length: PAGE_SIZE }).map((_, i) => (
                <div key={i} className="bg-white rounded-2xl border border-gray-100 p-5 animate-pulse">
                  <div className="flex items-center gap-3 mb-4">
                    <div className="w-12 h-12 rounded-full bg-gray-200" />
                    <div className="space-y-2 flex-1">
                      <div className="h-4 bg-gray-200 rounded w-2/3" />
                      <div className="h-3 bg-gray-100 rounded w-1/3" />
                    </div>
                  </div>
                  <div className="space-y-2">
                    <div className="h-3 bg-gray-100 rounded" />
                    <div className="h-3 bg-gray-100 rounded w-4/5" />
                  </div>
                </div>
              ))}
            </div>
          )}

          {/* Boş durum */}
          {!isLoading && !isError && data?.items.length === 0 && (
            <div className="flex flex-col items-center justify-center py-20 text-center">
              <div className="w-16 h-16 bg-indigo-50 rounded-full flex items-center justify-center mb-4">
                <svg className="w-8 h-8 text-indigo-300" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M17 20h5v-2a3 3 0 00-5.356-1.857M17 20H7m10 0v-2c0-.656-.126-1.283-.356-1.857M7 20H2v-2a3 3 0 015.356-1.857M7 20v-2c0-.656.126-1.283.356-1.857m0 0a5.002 5.002 0 019.288 0M15 7a3 3 0 11-6 0 3 3 0 016 0z" />
                </svg>
              </div>
              <p className="font-medium text-gray-700">Mentor bulunamadı</p>
              <p className="text-sm text-gray-400 mt-1">Filtrelerinizi değiştirmeyi deneyin.</p>
            </div>
          )}

          {/* Kart grid'i */}
          {!isLoading && data && data.items.length > 0 && (
            <div className="grid grid-cols-1 sm:grid-cols-2 xl:grid-cols-3 gap-4">
              {data.items.map((mentor) => (
                <MentorCard key={mentor.id} mentor={mentor} />
              ))}
            </div>
          )}

          {/* Sayfalama */}
          {totalPages > 1 && (
            <div className="flex items-center justify-center gap-2 mt-8">
              <PaginationBtn onClick={() => setPage((p) => Math.max(1, p - 1))} disabled={page === 1}>
                ‹
              </PaginationBtn>

              {Array.from({ length: totalPages }, (_, i) => i + 1).map((p) => (
                <PaginationBtn
                  key={p}
                  onClick={() => setPage(p)}
                  active={page === p}
                >
                  {p}
                </PaginationBtn>
              ))}

              <PaginationBtn onClick={() => setPage((p) => Math.min(totalPages, p + 1))} disabled={page === totalPages}>
                ›
              </PaginationBtn>
            </div>
          )}

        </div>
      </div>
    </Layout>
  )
}

// ─── Küçük yardımcılar ────────────────────────────────────────────────

function FilterSection({ title, children }: { title: string; children: React.ReactNode }) {
  return (
    <div>
      <h3 className="text-xs font-semibold uppercase tracking-wider text-gray-400 mb-3">{title}</h3>
      {children}
    </div>
  )
}

function PaginationBtn({
  children,
  onClick,
  disabled,
  active,
}: {
  children: React.ReactNode
  onClick: () => void
  disabled?: boolean
  active?: boolean
}) {
  return (
    <button
      onClick={onClick}
      disabled={disabled}
      className={`w-9 h-9 rounded-lg text-sm font-medium transition-colors
        ${active
          ? 'bg-indigo-600 text-white'
          : 'bg-white border border-gray-200 text-gray-600 hover:border-indigo-300 hover:text-indigo-600'
        }
        disabled:opacity-40 disabled:cursor-not-allowed`}
    >
      {children}
    </button>
  )
}
