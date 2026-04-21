/**
 * useAppointments — Randevu sorguları için TanStack Query hook'ları.
 */

import { useQuery } from '@tanstack/react-query'
import { getMyBookings } from '../api/appointments'

export function useMyBookings(filter?: 'upcoming' | 'past') {
  return useQuery({
    queryKey: ['appointments', 'my', filter],
    queryFn: () => getMyBookings(filter),
  })
}
