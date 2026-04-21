import client from './client'
import type { MentorResponseDto, UserResponseDto } from '../types'

export const getAllMentors = () =>
  client.get<MentorResponseDto[]>('/admin/mentors').then((r) => r.data)

export const approveMentor = (id: string) =>
  client.put(`/admin/mentors/${id}/approve`).then((r) => r.data)

export const getAllUsers = () =>
  client.get<UserResponseDto[]>('/admin/users').then((r) => r.data)
