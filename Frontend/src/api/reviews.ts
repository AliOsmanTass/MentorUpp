import client from './client'
import type { ReviewDto, ReviewResponseDto } from '../types'

export const getMentorReviews = (mentorId: string) =>
  client.get<ReviewResponseDto[]>(`/review/mentor/${mentorId}`).then((r) => r.data)

export const createReview = (dto: ReviewDto) =>
  client.post<{ message: string; reviewId: string }>('/authreview', dto).then((r) => r.data)
