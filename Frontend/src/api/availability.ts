import client from './client'
import type { MentorAvailabilityResponseDto } from '../types'

export const getMyAvailabilities = () =>
  client.get<MentorAvailabilityResponseDto[]>('/authavailability').then((r) => r.data)

export const getMentorAvailability = (mentorUserId: string) =>
  client.get<MentorAvailabilityResponseDto[]>('/availability', { params: { mentorUserId } }).then((r) => r.data)

export const createAvailabilities = (dtos: { dayOfWeek: string; startTime: string; endTime: string }[]) =>
  client.post<MentorAvailabilityResponseDto[]>('/authavailability', dtos).then((r) => r.data)

export const deleteAvailability = (id: string) =>
  client.delete(`/authavailability/${id}`).then((r) => r.data)

export const generateSlots = (dto: { startDate: string; endDate: string; slotDurationMinutes: number }) =>
  client.post('/authavailability/generate-slots', dto).then((r) => r.data)
