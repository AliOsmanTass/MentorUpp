import { useState, useEffect } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import Layout from '../../components/layout/Layout'
import { useAuthStore } from '../../store/authStore'
import { getMe, updateMe } from '../../api/user'

export default function Profile() {
  const authUser   = useAuthStore((s) => s.user)
  const authLogin  = useAuthStore((s) => s.login)
  const authToken  = useAuthStore((s) => s.token)
  const queryClient = useQueryClient()

  const { data: user, isLoading } = useQuery({
    queryKey: ['user', 'me'],
    queryFn: getMe,
    enabled: !!authToken,
    // API başarısız olursa store'daki verilerle devam et
    retry: 1,
  })

  const [editing, setEditing]         = useState(false)
  const [name, setName]               = useState(() => authUser?.name ?? '')
  const [phone, setPhone]             = useState('')
  const [saveSuccess, setSaveSuccess] = useState(false)

  const displayName  = user?.name  ?? authUser?.name  ?? ''
  const displayEmail = user?.email ?? authUser?.email ?? ''

  // API yanıtı gelince formu güncelle
  useEffect(() => {
    if (user) {
      setName(user.name)
      setPhone(user.phoneNumber ?? '')
    }
  }, [user])

  const { mutate: save, isPending, isError, error, reset: resetError } = useMutation({
    mutationFn: () => updateMe({ name: name.trim(), phoneNumber: phone.trim() || undefined }),
    onSuccess: (updated) => {
      queryClient.setQueryData(['user', 'me'], updated)
      if (authToken) {
        authLogin(authToken, {
          id:    updated.id.toString(),
          name:  updated.name,
          email: updated.email,
          role:  updated.role,
        })
      }
      setEditing(false)
      setSaveSuccess(true)
      setTimeout(() => setSaveSuccess(false), 3000)
    },
  })

  const handleCancel = () => {
    setName(user?.name ?? authUser?.name ?? '')
    setPhone(user?.phoneNumber ?? '')
    setEditing(false)
  }

  const roleLabel: Record<string, { text: string; cls: string }> = {
    Mentee: { text: 'Mentee',  cls: 'bg-indigo-100 text-indigo-700' },
    Mentor: { text: 'Mentor',  cls: 'bg-purple-100 text-purple-700' },
    Admin:  { text: 'Admin',   cls: 'bg-red-100    text-red-700'    },
  }

  const role = user?.role ?? authUser?.role ?? 'Mentee'
  const rl   = roleLabel[role] ?? roleLabel['Mentee']

  const initials = displayName
    .split(' ').map((w) => w[0]).slice(0, 2).join('').toUpperCase()

  // İlk yüklemede skeleton, ama store'da veri varsa direkt göster
  if (isLoading && !authUser) return <LoadingSkeleton />

  return (
    <Layout>
      <div className="max-w-2xl mx-auto space-y-5">

        {/* Başlık */}
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Profilim</h1>
          <p className="text-sm text-gray-500 mt-1">Kişisel bilgilerini görüntüle ve düzenle</p>
        </div>

        {/* Başarı bildirimi */}
        {saveSuccess && (
          <div className="flex items-center gap-2 bg-green-50 border border-green-100 text-green-700 rounded-xl px-4 py-3 text-sm">
            <svg className="w-4 h-4 shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M5 13l4 4L19 7" />
            </svg>
            Profilin başarıyla güncellendi.
          </div>
        )}

        {/* Avatar + özet kartı */}
        <div className="bg-white rounded-2xl border border-gray-100 shadow-sm overflow-hidden">
          <div className="h-24 bg-gradient-to-r from-indigo-500 via-purple-500 to-pink-500" />
          <div className="px-6 pb-6">
            <div className="flex items-end justify-between -mt-10 mb-4">
              <div className="w-20 h-20 rounded-2xl bg-gradient-to-br from-indigo-400 to-purple-500 flex items-center justify-center text-white text-xl font-bold border-4 border-white shadow-lg">
                {initials}
              </div>
              <span className={`text-xs font-semibold px-3 py-1.5 rounded-full ${rl.cls}`}>
                {rl.text}
              </span>
            </div>
            <p className="text-lg font-bold text-gray-900">{displayName}</p>
            <p className="text-sm text-gray-500">{displayEmail}</p>
          </div>
        </div>

        {/* Bilgi formu */}
        <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-6 space-y-5">
          <div className="flex items-center justify-between">
            <h2 className="font-semibold text-gray-800">Kişisel Bilgiler</h2>
            {!editing && (
              <button
                onClick={() => setEditing(true)}
                className="flex items-center gap-1.5 text-sm text-indigo-600 hover:text-indigo-700 font-medium transition-colors"
              >
                <PencilIcon />
                Düzenle
              </button>
            )}
          </div>

          <div className="space-y-4">
            {/* Ad */}
            <Field label="Ad Soyad" icon={<UserIcon />}>
              {editing ? (
                <input
                  value={name}
                  onChange={(e) => setName(e.target.value)}
                  className="w-full rounded-xl border border-gray-200 px-4 py-2.5 text-sm text-gray-800 focus:outline-none focus:ring-2 focus:ring-indigo-300 focus:border-transparent"
                />
              ) : (
                <p className="text-sm text-gray-800 font-medium">{user?.name}</p>
              )}
            </Field>

            {/* E-posta — düzenlenemez */}
            <Field label="E-posta" icon={<MailIcon />}>
              <p className="text-sm text-gray-800 font-medium">{displayEmail}</p>
              {editing && (
                <p className="text-xs text-gray-400 mt-0.5">E-posta adresi değiştirilemez.</p>
              )}
            </Field>

            {/* Telefon */}
            <Field label="Telefon" icon={<PhoneIcon />}>
              {editing ? (
                <input
                  value={phone}
                  onChange={(e) => setPhone(e.target.value)}
                  placeholder="0555 123 45 67"
                  className="w-full rounded-xl border border-gray-200 px-4 py-2.5 text-sm text-gray-800 focus:outline-none focus:ring-2 focus:ring-indigo-300 focus:border-transparent"
                />
              ) : (
                <p className="text-sm text-gray-800 font-medium">
                  {user?.phoneNumber || <span className="text-gray-400">Eklenmemiş</span>}
                </p>
              )}
            </Field>

            {/* Rol — sadece göster */}
            <Field label="Hesap türü" icon={<ShieldIcon />}>
              <p className="text-sm text-gray-800 font-medium">{rl.text}</p>
            </Field>
          </div>

          {/* Hata */}
          {isError && (
            <div className="bg-red-50 border border-red-100 text-red-600 rounded-xl px-4 py-3 text-sm flex items-start justify-between gap-2">
              <span>
                {(error as { response?: { data?: { message?: string } } })?.response?.data?.message
                  || (error as Error)?.message
                  || 'Bir hata oluştu, tekrar dene.'}
              </span>
              <button onClick={() => resetError()} className="shrink-0 text-red-400 hover:text-red-600">✕</button>
            </div>
          )}

          {/* Kaydet / İptal */}
          {editing && (
            <div className="flex gap-2 pt-2">
              <button
                onClick={() => save()}
                disabled={!name.trim() || isPending}
                className={`px-6 py-2.5 rounded-xl text-sm font-semibold transition-all ${
                  name.trim() && !isPending
                    ? 'bg-gradient-to-r from-indigo-600 to-purple-600 hover:from-indigo-700 hover:to-purple-700 text-white shadow-sm'
                    : 'bg-gray-100 text-gray-400 cursor-not-allowed'
                }`}
              >
                {isPending ? 'Kaydediliyor...' : 'Kaydet'}
              </button>
              <button
                onClick={handleCancel}
                className="px-6 py-2.5 rounded-xl text-sm font-medium text-gray-500 hover:text-gray-700 hover:bg-gray-50 transition-colors"
              >
                İptal
              </button>
            </div>
          )}
        </div>

      </div>
    </Layout>
  )
}

// ─── Yardımcı bileşenler ──────────────────────────────────────────────

function Field({ label, icon, children }: { label: string; icon: React.ReactNode; children: React.ReactNode }) {
  return (
    <div className="flex items-start gap-3">
      <div className="text-gray-400 mt-0.5 shrink-0">{icon}</div>
      <div className="flex-1 min-w-0">
        <p className="text-xs text-gray-400 mb-1">{label}</p>
        {children}
      </div>
    </div>
  )
}

function LoadingSkeleton() {
  return (
    <Layout>
      <div className="max-w-2xl mx-auto space-y-5 animate-pulse">
        <div className="h-6 bg-gray-200 rounded w-32" />
        <div className="bg-white rounded-2xl border border-gray-100 overflow-hidden">
          <div className="h-24 bg-gray-200" />
          <div className="px-6 pb-6 pt-2 space-y-2">
            <div className="w-20 h-20 rounded-2xl bg-gray-300" />
            <div className="h-5 bg-gray-200 rounded w-40" />
            <div className="h-4 bg-gray-100 rounded w-56" />
          </div>
        </div>
        <div className="bg-white rounded-2xl border border-gray-100 p-6 space-y-4">
          {[1,2,3,4].map((i) => (
            <div key={i} className="flex gap-3">
              <div className="w-5 h-5 rounded bg-gray-200 shrink-0 mt-1" />
              <div className="flex-1 space-y-1">
                <div className="h-3 bg-gray-100 rounded w-20" />
                <div className="h-4 bg-gray-200 rounded w-48" />
              </div>
            </div>
          ))}
        </div>
      </div>
    </Layout>
  )
}

function UserIcon() {
  return (
    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
    </svg>
  )
}

function MailIcon() {
  return (
    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" />
    </svg>
  )
}

function PhoneIcon() {
  return (
    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M3 5a2 2 0 012-2h3.28a1 1 0 01.948.684l1.498 4.493a1 1 0 01-.502 1.21l-2.257 1.13a11.042 11.042 0 005.516 5.516l1.13-2.257a1 1 0 011.21-.502l4.493 1.498a1 1 0 01.684.948V19a2 2 0 01-2 2h-1C9.716 21 3 14.284 3 6V5z" />
    </svg>
  )
}

function ShieldIcon() {
  return (
    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z" />
    </svg>
  )
}

function PencilIcon() {
  return (
    <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15.232 5.232l3.536 3.536m-2.036-5.036a2.5 2.5 0 113.536 3.536L6.5 21.036H3v-3.572L16.732 3.732z" />
    </svg>
  )
}
