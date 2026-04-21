/**
 * Badge — Durum göstergesi.
 * Appointment ve Booking status'larını renkli etiketle gösterir.
 */

type BadgeVariant = 'pending' | 'approved' | 'cancelled' | 'rejected' | 'completed'

const styles: Record<BadgeVariant, string> = {
  pending:   'bg-yellow-100 text-yellow-700 border border-yellow-200',
  approved:  'bg-green-100  text-green-700  border border-green-200',
  cancelled: 'bg-red-100    text-red-600    border border-red-200',
  rejected:  'bg-red-100    text-red-600    border border-red-200',
  completed: 'bg-blue-100   text-blue-700   border border-blue-200',
}

const labels: Record<BadgeVariant, string> = {
  pending:   'Bekliyor',
  approved:  'Onaylandı',
  cancelled: 'İptal',
  rejected:  'Reddedildi',
  completed: 'Tamamlandı',
}

interface BadgeProps {
  status: string
}

export default function Badge({ status }: BadgeProps) {
  const key = status.toLowerCase() as BadgeVariant
  const cls = styles[key] ?? 'bg-gray-100 text-gray-600 border border-gray-200'
  const label = labels[key] ?? status

  return (
    <span className={`inline-flex items-center px-2.5 py-0.5 rounded-full text-xs font-medium ${cls}`}>
      {label}
    </span>
  )
}
