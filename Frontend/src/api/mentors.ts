import client from './client'
import type { MentorResponseDto, MentorDto, MentorSearchDto, PagedResult, MentorCategoryDto } from '../types'

export const getMentors = () =>
  client.get<MentorResponseDto[]>('/mentor').then((r) => r.data)

export const searchMentors = (params: MentorSearchDto) =>
  client.get<PagedResult<MentorResponseDto>>('/mentor/search', { params }).then((r) => r.data)

export const getMentorById = (id: string) =>
  client.get<MentorResponseDto>(`/mentor/${id}`).then((r) => r.data)

export const createMentorProfile = (userId: string, dto: MentorDto) =>
  client.post('/mentor', dto, { params: { userId } }).then((r) => r.data)

export const getApplicationStatus = (userId: string) =>
  client.get(`/mentor/application-status/${userId}`).then((r) => r.data)

export const assignCategories = (mentorId: string, categories: MentorCategoryDto[]) =>
  client.put(`/mentor/${mentorId}/categories`, categories).then((r) => r.data)
