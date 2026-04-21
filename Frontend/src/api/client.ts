import axios from 'axios'

const client = axios.create({
  baseURL: 'http://localhost:5000/api',
  // ASP.NET Core array query parametrelerini "ids=1&ids=2" formatında bekler
  paramsSerializer: (params) => {
    const parts: string[] = []
    for (const [key, value] of Object.entries(params)) {
      if (value === undefined || value === null) continue
      if (Array.isArray(value)) {
        value.forEach((v) => parts.push(`${key}=${encodeURIComponent(v)}`))
      } else {
        parts.push(`${key}=${encodeURIComponent(value as string)}`)
      }
    }
    return parts.join('&')
  },
})

client.interceptors.request.use((config) => {
  const token = localStorage.getItem('token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

export default client
