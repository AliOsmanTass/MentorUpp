/**
 * AppointmentCard — Tek bir randevu özet kartı.
 * Dashboard ve MyBookings sayfalarında kullanılır.
 */

import Badge from './Badge'
import { formatDateTime } from '../../utils/formatDate'
import type { AppointmentResponseDto } from '../../types'

// Sol kenardaki durum rengi
const borderColor: Record<string, string> = {
  Pending:   'border-l-yellow-400',
  Approved:  'border-l-green-400',
  Cancelled: 'border-l-red-400',
}

interface AppointmentCardProps {
  appointment: AppointmentResponseDto
}

export default function AppointmentCard({ appointment }: AppointmentCardProps) {
  const border = borderColor[appointment.status] ?? 'border-l-gray-300'

  return (
    <div className={`bg-white rounded-xl shadow-sm border border-gray-100 border-l-4 ${border} p-5 hover:shadow-md transition-shadow`}>
      <div className="flex items-start justify-between gap-4">

        {/* Sol: mentor + tarih */}
        <div className="space-y-1">
          <p className="font-semibold text-gray-800">{appointment.mentorName}</p>
          <p className="text-sm text-gray-500">{formatDateTime(appointment.startTime)}</p>
          {appointment.note && (
            <p className="text-xs text-gray-400 italic">"{appointment.note}"</p>
          )}
        </div>

        {/* Sağ: badge + fiyat */}
        <div className="flex flex-col items-end gap-2 shrink-0">
          <Badge status={appointment.status} />
          <span className="text-sm font-semibold text-indigo-600">
            ₺{appointment.price}
          </span>
        </div>
      </div>
    </div>
  )
}
