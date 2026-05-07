import client from './client'
import type { MentorSlotResponseDto } from '../types'

export const getAvailableSlots = (mentorId: string, startFrom: string, endTo: string) =>
  client.get<MentorSlotResponseDto[]>(`/slot/mentor/${mentorId}`, { params: { startFrom, endTo } })
    .then((r) => r.data)
