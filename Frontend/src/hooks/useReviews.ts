import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { createReview, getMentorReviews } from '../api/reviews'
import type { ReviewDto } from '../types'

export function useMentorReviews(mentorId: string) {
  return useQuery({
    queryKey: ['reviews', 'mentor', mentorId],
    queryFn: () => getMentorReviews(mentorId),
    enabled: !!mentorId,
  })
}

export function useCreateReview() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (dto: ReviewDto) => createReview(dto),
    onSuccess: (_, variables) => {
      queryClient.invalidateQueries({ queryKey: ['reviews', 'mentor', variables.mentorId] })
      queryClient.invalidateQueries({ queryKey: ['mentors'] })
    },
  })
}
