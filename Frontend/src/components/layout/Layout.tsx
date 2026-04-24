/**
 * Layout — Tüm sayfalara ortak sarmalayıcı.
 * Navbar + sayfa içeriğini birleştirir.
 * Login ve Register sayfaları kendi tam ekran tasarımlarını kullandığı için
 * bu Layout'u kullanmaz.
 */

import Navbar from './Navbar'
import ChatWidget from '../ui/ChatWidget'

interface LayoutProps {
  children: React.ReactNode
}

export default function Layout({ children }: LayoutProps) {
  return (
    <div className="min-h-screen bg-gray-50">
      <Navbar />
      <main className="max-w-6xl mx-auto px-6 py-8">
        {children}
      </main>
      <ChatWidget />
    </div>
  )
}
