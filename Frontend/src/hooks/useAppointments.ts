/**
 * useAppointments — Randevu sorguları için TanStack Query hook'ları.
 */

import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { createBooking, getMyBookings } from '../api/appointments'
import type { BookingDto } from '../types'

export function useMyBookings(filter: 'upcoming' | 'past') {
  return useQuery({
    queryKey: ['bookings', 'my', filter],
    queryFn: () => getMyBookings(filter),
  })
}

export function useCreateBooking() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (dto: BookingDto) => createBooking(dto),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['bookings'] })
    },
  })
}
