import client from './client'
import type { MentorResponseDto, UserResponseDto, CategoryResponseDto, CategoryDto } from '../types'

export const adminGetAllMentors = () =>
  client.get<MentorResponseDto[]>('/authadmin/mentors').then((r) => r.data)

export const adminApproveMentor = (id: string) =>
  client.put(`/authadmin/mentors/${id}/approve`).then((r) => r.data)

export const adminRejectMentor = (id: string) =>
  client.put(`/authadmin/mentors/${id}/reject`).then((r) => r.data)

export const adminGetAllUsers = () =>
  client.get<UserResponseDto[]>('/authadmin/users').then((r) => r.data)

export const adminGetCategories = () =>
  client.get<CategoryResponseDto[]>('/category').then((r) => r.data)

export const adminCreateCategory = (dto: CategoryDto) =>
  client.post<CategoryResponseDto>('/category', dto).then((r) => r.data)

export const adminDeleteCategory = (id: string) =>
  client.delete(`/category/${id}`).then((r) => r.data)
