/**
 * MentorDetail — Mentor profil sayfası.
 * Mentor bilgileri, kategoriler, rating ve randevu al butonu gösterilir.
 */

import { useParams, useNavigate, Link } from 'react-router-dom'
import Layout from '../../components/layout/Layout'
import { useMentorById } from '../../hooks/useMentors'
import { useMentorReviews } from '../../hooks/useReviews'
import { useAuthStore } from '../../store/authStore'
import { formatDate } from '../../utils/formatDate'
import type { Level, ReviewResponseDto } from '../../types'

const levelLabel: Record<Level, string> = {
  Beginner:     'Başlangıç',
  Intermediate: 'Orta',
  Advanced:     'İleri',
}

const levelColor: Record<Level, string> = {
  Beginner:     'bg-green-100 text-green-700 border-green-200',
  Intermediate: 'bg-yellow-100 text-yellow-700 border-yellow-200',
  Advanced:     'bg-red-100 text-red-700 border-red-200',
}

export default function MentorDetail() {
  const { id }    = useParams<{ id: string }>()
  const navigate  = useNavigate()
  const user      = useAuthStore((s) => s.user)

  const { data: mentor, isLoading, isError } = useMentorById(id ?? '')
  const { data: reviews = [] } = useMentorReviews(id ?? '')

  if (isLoading) return <LoadingSkeleton />

  if (isError || !mentor) {
    return (
      <Layout>
        <div className="flex flex-col items-center justify-center py-32 text-center">
          <div className="w-16 h-16 bg-red-50 rounded-full flex items-center justify-center mb-4">
            <svg className="w-8 h-8 text-red-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M12 9v2m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
          </div>
          <p className="font-semibold text-gray-700">Mentor bulunamadı</p>
          <Link to="/mentors" className="mt-4 text-sm text-indigo-600 hover:underline">
            ← Mentor listesine dön
          </Link>
        </div>
      </Layout>
    )
  }

  const initials = mentor.userName
    .split(' ')
    .map((w) => w[0])
    .slice(0, 2)
    .join('')
    .toUpperCase()

  const handleBooking = () => {
    if (!user) {
      navigate('/login')
    } else {
      // İleride randevu alma akışı buraya gelecek
      navigate(`/mentors/${mentor.id}/book`)
    }
  }

  const reviewCount = reviews.length || mentor.reviewCount || 0
  const avgRating = reviews.length
    ? reviews.reduce((s, r) => s + r.rating, 0) / reviews.length
    : mentor.averageRating

  return (
    <Layout>
      <div className="max-w-4xl mx-auto space-y-6">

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

        {/* ── Profil kartı ── */}
        <div className="bg-white rounded-2xl border border-gray-100 shadow-sm overflow-hidden">
          {/* Üst gradient bant */}
          <div className="h-12 bg-gradient-to-r from-indigo-500 via-purple-500 to-pink-500 relative">
            <div className="absolute inset-0 bg-black/10" />
          </div>

          <div className="px-8 pb-8">
            {/* Avatar — gradient bant üzerine taşıyor */}
            <div className="flex items-end justify-between mt-3 mb-5">
              <div className="w-24 h-24 rounded-2xl bg-gradient-to-br from-indigo-400 to-purple-500 flex items-center justify-center text-white text-2xl font-bold border-4 border-white shadow-lg">
                {initials}
              </div>

              {/* Randevu al butonu */}
              {user?.role !== 'Admin' && user?.role !== 'Mentor' && (
                <button
                  onClick={handleBooking}
                  className="bg-gradient-to-r from-indigo-600 to-purple-600 hover:from-indigo-700 hover:to-purple-700 text-white font-semibold px-6 py-3 rounded-xl shadow-md hover:shadow-lg hover:-translate-y-0.5 transition-all text-sm"
                >
                  Randevu Al
                </button>
              )}
            </div>

            {/* İsim + seviye */}
            <div className="flex items-center gap-3 flex-wrap mb-1">
              <h1 className="text-2xl font-bold text-gray-900">{mentor.userName}</h1>
              <span className={`text-xs font-semibold px-3 py-1 rounded-full border ${levelColor[mentor.experienceLevel]}`}>
                {levelLabel[mentor.experienceLevel]}
              </span>
            </div>
            <p className="text-sm text-gray-500">{mentor.userEmail}</p>

            {/* İstatistik satırı */}
            <div className="flex items-center gap-6 mt-5 pt-5 border-t border-gray-100">
              <StatItem
                icon={<StarIcon />}
                value={avgRating != null ? avgRating.toFixed(1) : '—'}
                label={`${reviewCount} değerlendirme`}
              />
              <div className="w-px h-8 bg-gray-100" />
              <StatItem
                icon={<PriceIcon />}
                value={`₺${mentor.price}`}
                label="saat başı"
              />
              <div className="w-px h-8 bg-gray-100" />
              <StatItem
                icon={<CategoryIcon />}
                value={`${mentor.categories.length}`}
                label="kategori"
              />
            </div>
          </div>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">

          {/* ── Sol: Bio + Kategoriler ── */}
          <div className="lg:col-span-2 space-y-6">

            {/* Hakkında */}
            {mentor.bio && (
              <SectionCard title="Hakkında">
                <p className="text-gray-600 leading-relaxed text-sm">{mentor.bio}</p>
              </SectionCard>
            )}

            {/* Uzmanlık alanları */}
            {mentor.categories.length > 0 && (
              <SectionCard title="Uzmanlık Alanları">
                <div className="space-y-3">
                  {mentor.categories.map((cat) => (
                    <div key={cat.categoryId} className="flex items-center justify-between">
                      <span className="text-sm font-medium text-gray-700">{cat.categoryName}</span>
                      <span className={`text-xs font-semibold px-2.5 py-1 rounded-full border ${levelColor[cat.level]}`}>
                        {levelLabel[cat.level]}
                      </span>
                    </div>
                  ))}
                </div>
              </SectionCard>
            )}
          </div>

          {/* ── Sağ: Randevu kartı ── */}
          <div className="space-y-4">
            <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6 space-y-4">
              <h3 className="font-semibold text-gray-800">Seans Bilgisi</h3>

              <div className="space-y-3">
                <InfoRow icon={<ClockIcon />} text="60 dakika / seans" />
                <InfoRow icon={<VideoIcon />} text="Online (video görüşme)" />
                <InfoRow
                  icon={<PriceIcon />}
                  text={`₺${mentor.price} / saat`}
                  highlight
                />
              </div>

              {user?.role !== 'Admin' && user?.role !== 'Mentor' && (
                <button
                  onClick={handleBooking}
                  className="w-full bg-gradient-to-r from-indigo-600 to-purple-600 hover:from-indigo-700 hover:to-purple-700 text-white font-semibold py-3 rounded-xl shadow-md hover:shadow-lg hover:-translate-y-0.5 transition-all text-sm mt-2"
                >
                  Randevu Al
                </button>
              )}

              {!user && (
                <p className="text-center text-xs text-gray-400">
                  Randevu almak için{' '}
                  <Link to="/login" className="text-indigo-600 hover:underline">giriş yapman</Link> gerekiyor.
                </p>
              )}
            </div>
          </div>

        </div>

        {/* ── Değerlendirmeler ── */}
        <ReviewsSection reviews={reviews} />

      </div>
    </Layout>
  )
}

// ─── Değerlendirmeler bölümü ──────────────────────────────────────────

function ReviewsSection({ reviews }: { reviews: ReviewResponseDto[] }) {
  if (reviews.length === 0) return null

  const avg = (reviews.reduce((s, r) => s + r.rating, 0) / reviews.length).toFixed(1)

  const dist = [5, 4, 3, 2, 1].map((star) => ({
    star,
    count: reviews.filter((r) => r.rating === star).length,
  }))

  return (
    <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6">
      <h2 className="font-semibold text-gray-800 mb-6">
        Değerlendirmeler
        <span className="ml-2 text-sm font-normal text-gray-400">({reviews.length})</span>
      </h2>

      {/* Özet */}
      <div className="flex gap-8 mb-8 pb-6 border-b border-gray-100">
        <div className="flex flex-col items-center justify-center shrink-0">
          <span className="text-5xl font-bold text-gray-900">{avg}</span>
          <StarRow rating={parseFloat(avg)} size="md" />
          <span className="text-xs text-gray-400 mt-1">{reviews.length} değerlendirme</span>
        </div>

        <div className="flex-1 space-y-1.5">
          {dist.map(({ star, count }) => (
            <div key={star} className="flex items-center gap-2">
              <span className="text-xs text-gray-500 w-3">{star}</span>
              <svg className="w-3 h-3 text-amber-400 fill-current shrink-0" viewBox="0 0 20 20">
                <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
              </svg>
              <div className="flex-1 bg-gray-100 rounded-full h-1.5 overflow-hidden">
                <div
                  className="h-full bg-amber-400 rounded-full transition-all"
                  style={{ width: reviews.length ? `${(count / reviews.length) * 100}%` : '0%' }}
                />
              </div>
              <span className="text-xs text-gray-400 w-4 text-right">{count}</span>
            </div>
          ))}
        </div>
      </div>

      {/* Yorum kartları */}
      <div className="space-y-4">
        {reviews.map((review) => (
          <ReviewCard key={review.id} review={review} />
        ))}
      </div>
    </div>
  )
}

function ReviewCard({ review }: { review: ReviewResponseDto }) {
  const initials = review.menteeName
    .split(' ').map((w) => w[0]).slice(0, 2).join('').toUpperCase()

  return (
    <div className="flex gap-4 py-4 border-b border-gray-50 last:border-0">
      <div className="w-10 h-10 rounded-full bg-gradient-to-br from-indigo-100 to-purple-100 flex items-center justify-center text-indigo-600 font-bold text-sm shrink-0">
        {initials}
      </div>
      <div className="flex-1 min-w-0">
        <div className="flex items-center justify-between gap-2 flex-wrap">
          <p className="font-medium text-gray-800 text-sm">{review.menteeName}</p>
          <span className="text-xs text-gray-400">{formatDate(review.createdAt)}</span>
        </div>
        <StarRow rating={review.rating} size="sm" />
        {review.comment && (
          <p className="text-sm text-gray-600 mt-2 leading-relaxed">"{review.comment}"</p>
        )}
      </div>
    </div>
  )
}

function StarRow({ rating, size }: { rating: number; size: 'sm' | 'md' }) {
  const cls = size === 'md' ? 'w-5 h-5' : 'w-3.5 h-3.5'
  return (
    <div className="flex items-center gap-0.5 mt-1">
      {[1, 2, 3, 4, 5].map((s) => (
        <svg
          key={s}
          className={`${cls} ${s <= Math.round(rating) ? 'text-amber-400' : 'text-gray-200'} fill-current`}
          viewBox="0 0 20 20"
        >
          <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
        </svg>
      ))}
    </div>
  )
}

// ─── Yardımcı bileşenler ──────────────────────────────────────────────

function SectionCard({ title, children }: { title: string; children: React.ReactNode }) {
  return (
    <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6">
      <h2 className="font-semibold text-gray-800 mb-4">{title}</h2>
      {children}
    </div>
  )
}

function StatItem({ icon, value, label }: { icon: React.ReactNode; value: string; label: string }) {
  return (
    <div className="flex items-center gap-2">
      <div className="text-indigo-500">{icon}</div>
      <div>
        <p className="font-bold text-gray-800 text-sm leading-none">{value}</p>
        <p className="text-xs text-gray-400 mt-0.5">{label}</p>
      </div>
    </div>
  )
}

function InfoRow({ icon, text, highlight }: { icon: React.ReactNode; text: string; highlight?: boolean }) {
  return (
    <div className="flex items-center gap-3">
      <div className="text-gray-400 shrink-0">{icon}</div>
      <span className={`text-sm ${highlight ? 'font-bold text-indigo-600' : 'text-gray-600'}`}>
        {text}
      </span>
    </div>
  )
}

function LoadingSkeleton() {
  return (
    <Layout>
      <div className="max-w-4xl mx-auto space-y-6 animate-pulse">
        <div className="h-4 bg-gray-200 rounded w-16" />
        <div className="bg-white rounded-2xl border border-gray-100 overflow-hidden">
          <div className="h-32 bg-gray-200" />
          <div className="px-8 pb-8">
            <div className="flex items-end justify-between -mt-12 mb-5">
              <div className="w-24 h-24 rounded-2xl bg-gray-300 border-4 border-white" />
              <div className="h-10 w-32 bg-gray-200 rounded-xl" />
            </div>
            <div className="h-6 bg-gray-200 rounded w-48 mb-2" />
            <div className="h-4 bg-gray-100 rounded w-32" />
          </div>
        </div>
      </div>
    </Layout>
  )
}

function StarIcon() {
  return (
    <svg className="w-5 h-5 text-amber-400 fill-current" viewBox="0 0 20 20">
      <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
    </svg>
  )
}

function PriceIcon() {
  return (
    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 8c-1.657 0-3 .895-3 2s1.343 2 3 2 3 .895 3 2-1.343 2-3 2m0-8c1.11 0 2.08.402 2.599 1M12 8V7m0 1v8m0 0v1m0-1c-1.11 0-2.08-.402-2.599-1M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
    </svg>
  )
}

function CategoryIcon() {
  return (
    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M7 7h.01M7 3h5c.512 0 1.024.195 1.414.586l7 7a2 2 0 010 2.828l-7 7a2 2 0 01-2.828 0l-7-7A1.994 1.994 0 013 12V7a4 4 0 014-4z" />
    </svg>
  )
}

function ClockIcon() {
  return (
    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
    </svg>
  )
}

function VideoIcon() {
  return (
    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 10l4.553-2.069A1 1 0 0121 8.82v6.36a1 1 0 01-1.447.894L15 14M5 18h8a2 2 0 002-2V8a2 2 0 00-2-2H5a2 2 0 00-2 2v8a2 2 0 002 2z" />
    </svg>
  )
}
