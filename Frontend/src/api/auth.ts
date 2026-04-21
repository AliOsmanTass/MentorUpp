import client from './client'
import type { AuthResponseDto, LoginDto, RegisterDto } from '../types'

export const register = (dto: RegisterDto) =>
  client.post<AuthResponseDto>('/auth/register', dto).then((r) => r.data)

export const login = (dto: LoginDto) =>
  client.post<AuthResponseDto>('/auth/login', dto).then((r) => r.data)
