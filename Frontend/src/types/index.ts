// ─── Auth ────────────────────────────────────────────────────────────
export interface AuthResponseDto {
  token: string
  userId: string
  name: string
  email: string
  role: UserRole
}

export type UserRole = 'Admin' | 'Mentor' | 'Mentee'

export interface RegisterDto {
  name: string
  email: string
  password: string
  phoneNumber?: string
}

export interface LoginDto {
  email: string
  password: string
}

// ─── User ────────────────────────────────────────────────────────────
export interface UserResponseDto {
  id: string
  name: string
  email: string
  role: UserRole
  phoneNumber?: string
}

// ─── Category ────────────────────────────────────────────────────────
export interface CategoryResponseDto {
  id: string
  name: string
}

export interface CategoryDto {
  name: string
}

export type Level = 'Beginner' | 'Intermediate' | 'Advanced'

// ─── Mentor ──────────────────────────────────────────────────────────
export interface MentorCategoryResponseDto {
  categoryId: string
  categoryName: string
  level: Level
}

export interface MentorResponseDto {
  id: string
  userId: string
  userName: string
  userEmail: string
  bio?: string
  cvUrl?: string
  price: number
  experienceLevel: Level
  isApproved: boolean
  averageRating?: number
  reviewCount: number
  categories: MentorCategoryResponseDto[]
}

export interface MentorDto {
  bio?: string
  cvUrl?: string
  price: number
  experienceLevel: Level
  categories: MentorCategoryDto[]
}

export interface MentorCategoryDto {
  categoryId: string
  level: Level
}

export interface MentorSearchDto {
  categoryIds?: string[]
  experienceLevel?: Level
  minPrice?: number
  maxPrice?: number
  minRating?: number
  onlyAvailableSlots?: boolean
  slotStartFrom?: string
  slotEndTo?: string
  sortBy?: string
  sortDirection?: string
  page?: number
  pageSize?: number
}

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
}

// ─── Appointment ─────────────────────────────────────────────────────
export type AppointmentStatus = 'Pending' | 'Approved' | 'Cancelled'

export interface AppointmentResponseDto {
  id: string
  mentorId: string
  mentorName: string
  menteeId: string
  menteeName: string
  startTime: string
  endTime: string
  status: AppointmentStatus
  note?: string
  price: number
}

export interface AppointmentDto {
  mentorId: string
  menteeId: string
  slotId: string
  note?: string
}

// ─── Booking ─────────────────────────────────────────────────────────
export type BookingStatus = 'Pending' | 'Approved' | 'Rejected' | 'Completed'

export interface BookingResponseDto {
  id: string
  mentorId: string
  mentorName: string
  menteeId: string
  menteeName: string
  startTime: string
  endTime: string
  status: BookingStatus
  note?: string
  price: number
  createdAt: string
}

export interface BookingDto {
  mentorId: string
  menteeId: string
  startTime: string
  endTime: string
  note?: string
}

// ─── Slot ────────────────────────────────────────────────────────────
export type SlotStatus = 'Available' | 'Booked' | 'Blocked' | 'Cancelled'

export interface MentorSlotResponseDto {
  id: string
  mentorId: string
  startTime: string
  endTime: string
  status: SlotStatus
}

// ─── Review ──────────────────────────────────────────────────────────
export interface ReviewResponseDto {
  id: string
  mentorId: string
  menteeId: string
  menteeName: string
  rating: number
  comment?: string
  createdAt: string
}

export interface ReviewDto {
  mentorId: string
  menteeId: string
  rating: number
  comment?: string
}

// ─── Mentor Availability ─────────────────────────────────────────────
export interface MentorAvailabilityResponseDto {
  id: string
  mentorId: string
  dayOfWeek: number
  startTime: string
  endTime: string
}

export interface MentorAvailabilityDto {
  dayOfWeek: string
  startTime: string
  endTime: string
}
