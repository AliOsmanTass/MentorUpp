/**
 * useAuth — Auth işlemleri için TanStack Query mutation hook'ları.
 * Login ve register sonucunda authStore güncellenir, token localStorage'a kaydedilir.
 */

import { useMutation } from '@tanstack/react-query'
import { useNavigate } from 'react-router-dom'
import { login, register } from '../api/auth'
import { useAuthStore } from '../store/authStore'
import type { LoginDto, RegisterDto } from '../types'

export function useLogin() {
  const navigate = useNavigate()
  const setAuth = useAuthStore((s) => s.login)

  return useMutation({
    mutationFn: (dto: LoginDto) => login(dto),
    onSuccess: (data) => {
      setAuth(data.token, {
        id: data.userId,
        name: data.name,
        email: data.email,
        role: data.role,
      })
      // Role'e göre doğru sayfaya yönlendir
      if (data.role === 'Admin') navigate('/admin/mentors')
      else if (data.role === 'Mentor') navigate('/mentor/dashboard')
      else navigate('/dashboard')
    },
  })
}

export function useRegister() {
  const navigate = useNavigate()
  const setAuth = useAuthStore((s) => s.login)

  return useMutation({
    mutationFn: (dto: RegisterDto) => register(dto),
    onSuccess: (data) => {
      setAuth(data.token, {
        id: data.userId,
        name: data.name,
        email: data.email,
        role: data.role,
      })
      navigate('/dashboard')
    },
  })
}
