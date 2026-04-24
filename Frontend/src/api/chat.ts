import client from './client'

export const sendChatMessage = (message: string) =>
  client.post<{ reply: string }>('/chat', { message }).then((r) => r.data)
