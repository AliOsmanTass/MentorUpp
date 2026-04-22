import client from './client'
import type { UserResponseDto } from '../types'

export interface UpdateUserDto {
  name: string
  phoneNumber?: string
}


export const getMe = () =>
  client.get<UserResponseDto>('/authuser/me').then((r) => r.data)

export const updateMe = (dto: UpdateUserDto) =>
  client.put<UserResponseDto>('/authuser/me', dto).then((r) => r.data)
