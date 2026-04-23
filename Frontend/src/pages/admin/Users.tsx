import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import Layout from '../../components/layout/Layout'
import { adminGetAllUsers } from '../../api/admin'

const ROLE_STYLE: Record<string, { label: string; cls: string }> = {
  Mentee: { label: 'Mentee', cls: 'bg-indigo-50 text-indigo-600 border-indigo-200' },
  Mentor: { label: 'Mentor', cls: 'bg-purple-50 text-purple-600 border-purple-200' },
  Admin:  { label: 'Admin',  cls: 'bg-red-50    text-red-600    border-red-200'    },
}

export default function AdminUsers() {
  const [search, setSearch] = useState('')

  const { data: users = [], isLoading } = useQuery({
    queryKey: ['admin', 'users'],
    queryFn: adminGetAllUsers,
  })

  const filtered = users.filter((u) =>
    u.name.toLowerCase().includes(search.toLowerCase()) ||
    u.email.toLowerCase().includes(search.toLowerCase())
  )

  const counts = {
    total:  users.length,
    mentee: users.filter((u) => String(u.role) === 'Mentee').length,
    mentor: users.filter((u) => String(u.role) === 'Mentor').length,
    admin:  users.filter((u) => String(u.role) === 'Admin').length,
  }

  return (
    <Layout>
      <div className="max-w-4xl mx-auto space-y-5">

        <div>
          <h1 className="text-2xl font-bold text-gray-900">Kullanıcılar</h1>
          <p className="text-sm text-gray-500 mt-1">Tüm kayıtlı kullanıcılar</p>
        </div>

        {/* İstatistikler */}
        <div className="grid grid-cols-4 gap-3">
          {[
            { label: 'Toplam',  value: counts.total,  color: 'gray'   },
            { label: 'Mentee',  value: counts.mentee, color: 'indigo' },
            { label: 'Mentor',  value: counts.mentor, color: 'purple' },
            { label: 'Admin',   value: counts.admin,  color: 'red'    },
          ].map((s) => (
            <div key={s.label} className="bg-white rounded-xl border border-gray-100 shadow-sm p-4 text-center">
              <p className="text-2xl font-bold text-gray-900">{s.value}</p>
              <p className="text-xs text-gray-400 mt-0.5">{s.label}</p>
            </div>
          ))}
        </div>

        {/* Arama */}
        <div className="relative">
          <svg width="16" height="16" className="absolute left-3.5 top-1/2 -translate-y-1/2 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
          </svg>
          <input
            type="text"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            placeholder="İsim veya e-posta ara..."
            className="w-full pl-10 pr-4 py-2.5 border border-gray-200 rounded-xl text-sm focus:outline-none focus:ring-2 focus:ring-indigo-300 focus:border-transparent bg-white"
          />
        </div>

        {/* Liste */}
        <div className="bg-white rounded-2xl border border-gray-100 shadow-sm overflow-hidden">
          {isLoading ? (
            <div className="divide-y divide-gray-50">
              {[1,2,3,4,5].map((i) => (
                <div key={i} className="flex items-center gap-4 px-5 py-4 animate-pulse">
                  <div className="w-9 h-9 rounded-full bg-gray-200 shrink-0" />
                  <div className="flex-1 space-y-1.5">
                    <div className="h-3.5 bg-gray-200 rounded w-36" />
                    <div className="h-3 bg-gray-100 rounded w-52" />
                  </div>
                  <div className="h-5 bg-gray-100 rounded w-16" />
                </div>
              ))}
            </div>
          ) : filtered.length === 0 ? (
            <div className="py-14 text-center text-sm text-gray-400">Kullanıcı bulunamadı.</div>
          ) : (
            <div className="divide-y divide-gray-50">
              {filtered.map((user) => {
                const roleStr = String(user.role)
                const rs      = ROLE_STYLE[roleStr] ?? ROLE_STYLE['Mentee']
                const initials = user.name.split(' ').map((w) => w[0]).slice(0, 2).join('').toUpperCase()
                return (
                  <div key={user.id} className="flex items-center gap-4 px-5 py-4 hover:bg-gray-50/50 transition-colors">
                    <div className="w-9 h-9 rounded-full bg-gradient-to-br from-indigo-400 to-purple-500 flex items-center justify-center text-white text-xs font-bold shrink-0">
                      {initials}
                    </div>
                    <div className="flex-1 min-w-0">
                      <p className="text-sm font-semibold text-gray-800 truncate">{user.name}</p>
                      <p className="text-xs text-gray-400 truncate">{user.email}</p>
                    </div>
                    {user.phoneNumber && (
                      <p className="text-xs text-gray-400 hidden sm:block shrink-0">{user.phoneNumber}</p>
                    )}
                    <span className={`text-xs font-medium px-2.5 py-1 rounded-full border shrink-0 ${rs.cls}`}>
                      {rs.label}
                    </span>
                  </div>
                )
              })}
            </div>
          )}
        </div>

      </div>
    </Layout>
  )
}
