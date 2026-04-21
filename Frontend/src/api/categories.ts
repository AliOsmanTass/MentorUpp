import client from './client'
import type { CategoryDto, CategoryResponseDto } from '../types'

export const getCategories = () =>
  client.get<CategoryResponseDto[]>('/category').then((r) => r.data)

export const createCategory = (dto: CategoryDto) =>
  client.post<CategoryResponseDto>('/category', dto).then((r) => r.data)

export const deleteCategory = (id: string) =>
  client.delete(`/category/${id}`).then((r) => r.data)
