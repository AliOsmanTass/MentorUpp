/**
 * MentorCard — Mentor listesinde tek bir mentor için özet kart.
 * Tıklandığında /mentors/:id sayfasına yönlendirir.
 */

import { Link } from 'react-router-dom'
import type { MentorResponseDto } from '../../types'

const levelColor: Record<string, string> = {
  Beginner:     'bg-green-100 text-green-700',
  Intermediate: 'bg-yellow-100 text-yellow-700',
  Advanced:     'bg-red-100 text-red-700',
}

const levelLabel: Record<string, string> = {
  Beginner:     'Başlangıç',
  Intermediate: 'Orta',
  Advanced:     'İleri',
}

interface MentorCardProps {
  mentor: MentorResponseDto
}

export default function MentorCard({ mentor }: MentorCardProps) {
  const initials = mentor.userName
    .split(' ')
    .map((w) => w[0])
    .slice(0, 2)
    .join('')
    .toUpperCase()

  return (
    <Link
      to={`/mentors/${mentor.id}`}
      className="group bg-white rounded-2xl border border-gray-100 shadow-sm hover:shadow-md hover:-translate-y-0.5 transition-all duration-200 flex flex-col overflow-hidden"
    >
      {/* Üst renk bandı */}
      <div className="h-2 bg-gradient-to-r from-indigo-500 to-purple-500" />

      <div className="p-5 flex flex-col gap-4 flex-1">

        {/* Avatar + isim satırı */}
        <div className="flex items-center gap-3">
          <div className="w-12 h-12 rounded-full bg-gradient-to-br from-indigo-400 to-purple-500 flex items-center justify-center text-white font-bold text-sm shrink-0">
            {initials}
          </div>
          <div className="min-w-0">
            <p className="font-semibold text-gray-800 truncate group-hover:text-indigo-600 transition-colors">
              {mentor.userName}
            </p>
            <span className={`inline-block text-xs font-medium px-2 py-0.5 rounded-full mt-0.5 ${levelColor[mentor.experienceLevel] ?? 'bg-gray-100 text-gray-600'}`}>
              {levelLabel[mentor.experienceLevel] ?? mentor.experienceLevel}
            </span>
          </div>
        </div>

        {/* Bio */}
        {mentor.bio && (
          <p className="text-sm text-gray-500 line-clamp-2 leading-relaxed">
            {mentor.bio}
          </p>
        )}

        {/* Kategori etiketleri */}
        {mentor.categories.length > 0 && (
          <div className="flex flex-wrap gap-1.5">
            {mentor.categories.slice(0, 3).map((c) => (
              <span
                key={c.categoryId}
                className="bg-indigo-50 text-indigo-600 text-xs font-medium px-2 py-0.5 rounded-full"
              >
                {c.categoryName}
              </span>
            ))}
            {mentor.categories.length > 3 && (
              <span className="bg-gray-100 text-gray-500 text-xs font-medium px-2 py-0.5 rounded-full">
                +{mentor.categories.length - 3}
              </span>
            )}
          </div>
        )}

        {/* Alt satır: rating + fiyat */}
        <div className="mt-auto pt-3 border-t border-gray-50 flex items-center justify-between">
          <div className="flex items-center gap-1 text-sm text-gray-500">
            <StarIcon />
            <span className="font-medium text-gray-700">
              {mentor.averageRating != null ? mentor.averageRating.toFixed(1) : '—'}
            </span>
            <span className="text-gray-400">({mentor.reviewCount})</span>
          </div>
          <span className="font-bold text-indigo-600 text-sm">
            ₺{mentor.price}
            <span className="font-normal text-gray-400 text-xs">/saat</span>
          </span>
        </div>

      </div>
    </Link>
  )
}

function StarIcon() {
  return (
    <svg className="w-4 h-4 text-amber-400 fill-current" viewBox="0 0 20 20">
      <path d="M9.049 2.927c.3-.921 1.603-.921 1.902 0l1.07 3.292a1 1 0 00.95.69h3.462c.969 0 1.371 1.24.588 1.81l-2.8 2.034a1 1 0 00-.364 1.118l1.07 3.292c.3.921-.755 1.688-1.54 1.118l-2.8-2.034a1 1 0 00-1.175 0l-2.8 2.034c-.784.57-1.838-.197-1.539-1.118l1.07-3.292a1 1 0 00-.364-1.118L2.98 8.72c-.783-.57-.38-1.81.588-1.81h3.461a1 1 0 00.951-.69l1.07-3.292z" />
    </svg>
  )
}
