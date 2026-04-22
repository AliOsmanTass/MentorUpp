/**
 * useMentors — Mentor sorguları için TanStack Query hook'ları.
 * Filtre parametreleri değiştiğinde otomatik yeniden fetch yapar.
 */

import { useQuery } from '@tanstack/react-query'
import { searchMentors, getMentorById } from '../api/mentors'
import { getCategories } from '../api/categories'
import type { MentorSearchDto } from '../types'

export function useMentorSearch(params: MentorSearchDto) {
  return useQuery({
    queryKey: ['mentors', 'search', params],
    queryFn: () => searchMentors(params),
  })
}

export function useMentorById(id: string) {
  return useQuery({
    queryKey: ['mentors', id],
    queryFn: () => getMentorById(id),
    enabled: !!id,
  })
}

export function useCategories() {
  return useQuery({
    queryKey: ['categories'],
    queryFn: getCategories,
    staleTime: 5 * 60 * 1000,
  })
}
