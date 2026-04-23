import client from './client'
import type { AppointmentDto, AppointmentResponseDto, BookingDto, BookingResponseDto } from '../types'

export const createAppointment = (dto: AppointmentDto) =>
  client.post('/appointment', dto).then((r) => r.data)

export const approveAppointment = (id: string) =>
  client.put(`/appointment/${id}/approve`).then((r) => r.data)

export const cancelAppointment = (id: string) =>
  client.put(`/appointment/${id}/cancel`).then((r) => r.data)

export const getMyBookings = (filter?: 'upcoming' | 'past') =>
  client.get<BookingResponseDto[]>('/appointment/my', { params: filter ? { filter } : {} }).then((r) => r.data)

export const getAppointmentsByMentor = (mentorId: string) =>
  client.get<AppointmentResponseDto[]>(`/appointment/mentor/${mentorId}`).then((r) => r.data)

export const createBooking = (dto: BookingDto) =>
  client.post<{ message: string; bookingId: string }>('/authbooking', dto).then((r) => r.data)

export const getMyBookingsAsUser = () =>
  client.get<BookingResponseDto[]>('/authbooking/my').then((r) => r.data)

export const approveBooking = (id: string) =>
  client.put(`/authbooking/${id}/approve`).then((r) => r.data)

export const rejectBooking = (id: string) =>
  client.put(`/authbooking/${id}/reject`).then((r) => r.data)
