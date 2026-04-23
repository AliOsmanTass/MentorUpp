import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import Layout from '../../components/layout/Layout'
import { adminGetAllMentors, adminApproveMentor, adminRejectMentor } from '../../api/admin'
import type { MentorResponseDto } from '../../types'

const LEVEL_LABEL: Record<string, string> = {
  Beginner: 'Başlangıç', Intermediate: 'Orta', Advanced: 'İleri',
}

type Tab = 'pending' | 'approved'

export default function MentorApprovals() {
  const [tab, setTab] = useState<Tab>('pending')
  const queryClient  = useQueryClient()

  const { data: mentors = [], isLoading } = useQuery({
    queryKey: ['admin', 'mentors'],
    queryFn: adminGetAllMentors,
  })

  const approveMutation = useMutation({
    mutationFn: adminApproveMentor,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['admin', 'mentors'] }),
  })

  const rejectMutation = useMutation({
    mutationFn: adminRejectMentor,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['admin', 'mentors'] }),
  })

  const pending  = mentors.filter((m) => !m.isApproved)
  const approved = mentors.filter((m) => m.isApproved)
  const list     = tab === 'pending' ? pending : approved

  return (
    <Layout>
      <div className="max-w-4xl mx-auto space-y-5">

        <div>
          <h1 className="text-2xl font-bold text-gray-900">Mentor Onayları</h1>
          <p className="text-sm text-gray-500 mt-1">Mentor başvurularını incele ve onayla</p>
        </div>

        {/* Sekmeler */}
        <div className="flex gap-1 bg-gray-100 p-1 rounded-xl w-fit">
          {([['pending', 'Bekleyenler'], ['approved', 'Onaylananlar']] as [Tab, string][]).map(([value, label]) => (
            <button
              key={value}
              onClick={() => setTab(value)}
              className={`flex items-center gap-1.5 px-4 py-2 rounded-lg text-sm font-medium transition-all ${
                tab === value ? 'bg-white text-gray-900 shadow-sm' : 'text-gray-500 hover:text-gray-700'
              }`}
            >
              {label}
              <span className={`text-xs font-bold px-1.5 py-0.5 rounded-full ${
                tab === value ? 'bg-indigo-100 text-indigo-600' : 'bg-gray-200 text-gray-500'
              }`}>
                {value === 'pending' ? pending.length : approved.length}
              </span>
            </button>
          ))}
        </div>

        <div className="bg-white rounded-2xl border border-gray-100 shadow-sm overflow-hidden">
          {isLoading ? (
            <LoadingRows />
          ) : list.length === 0 ? (
            <div className="py-16 text-center text-sm text-gray-400">
              {tab === 'pending' ? 'Bekleyen başvuru yok.' : 'Onaylanan mentor yok.'}
            </div>
          ) : (
            <div className="divide-y divide-gray-50">
              {list.map((mentor) => (
                <MentorRow
                  key={mentor.id}
                  mentor={mentor}
                  onApprove={() => approveMutation.mutate(mentor.id)}
                  onReject={() => rejectMutation.mutate(mentor.id)}
                  isApproving={approveMutation.isPending && approveMutation.variables === mentor.id}
                  isRejecting={rejectMutation.isPending && rejectMutation.variables === mentor.id}
                />
              ))}
            </div>
          )}
        </div>

      </div>
    </Layout>
  )
}

function MentorRow({ mentor, onApprove, onReject, isApproving, isRejecting }: {
  mentor: MentorResponseDto
  onApprove: () => void
  onReject: () => void
  isApproving: boolean
  isRejecting: boolean
}) {
  const initials = mentor.userName.split(' ').map((w) => w[0]).slice(0, 2).join('').toUpperCase()

  return (
    <div className="p-5 hover:bg-gray-50/50 transition-colors">
      <div className="flex items-start gap-4">
        <div className="w-11 h-11 rounded-xl bg-gradient-to-br from-indigo-400 to-purple-500 flex items-center justify-center text-white font-bold shrink-0">
          {initials}
        </div>
        <div className="flex-1 min-w-0">
          <div className="flex items-center gap-2 flex-wrap">
            <p className="font-semibold text-gray-900">{mentor.userName}</p>
            <span className={`text-xs font-medium px-2 py-0.5 rounded-full border ${
              mentor.isApproved
                ? 'bg-green-50 text-green-600 border-green-200'
                : 'bg-amber-50 text-amber-600 border-amber-200'
            }`}>
              {mentor.isApproved ? 'Onaylı' : 'Bekliyor'}
            </span>
          </div>
          <p className="text-sm text-gray-400 mt-0.5">{mentor.userEmail}</p>
          <div className="flex items-center gap-3 mt-1.5 text-xs text-gray-500 flex-wrap">
            <span>{LEVEL_LABEL[mentor.experienceLevel] ?? mentor.experienceLevel}</span>
            <span>·</span>
            <span>₺{mentor.price}/saat</span>
            {mentor.categories.length > 0 && (
              <>
                <span>·</span>
                <span>{mentor.categories.map((c) => c.categoryName).join(', ')}</span>
              </>
            )}
          </div>
          {mentor.bio && (
            <p className="text-sm text-gray-400 mt-2 line-clamp-2 italic">"{mentor.bio}"</p>
          )}
        </div>
      </div>

      {!mentor.isApproved && (
        <div className="flex gap-2 mt-4 ml-15">
          <button
            onClick={onApprove}
            disabled={isApproving || isRejecting}
            className="flex items-center gap-1.5 px-4 py-2 bg-indigo-600 hover:bg-indigo-700 text-white text-sm font-semibold rounded-xl transition-colors disabled:opacity-50"
          >
            <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M5 13l4 4L19 7" />
            </svg>
            {isApproving ? 'Onaylanıyor...' : 'Onayla'}
          </button>
          <button
            onClick={onReject}
            disabled={isApproving || isRejecting}
            className="flex items-center gap-1.5 px-4 py-2 bg-white border border-gray-200 hover:border-red-300 hover:text-red-500 text-gray-600 text-sm font-semibold rounded-xl transition-colors disabled:opacity-50"
          >
            <svg className="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
            </svg>
            {isRejecting ? 'Reddediliyor...' : 'Reddet'}
          </button>
        </div>
      )}
    </div>
  )
}

function LoadingRows() {
  return (
    <div className="divide-y divide-gray-50">
      {[1, 2, 3].map((i) => (
        <div key={i} className="flex gap-4 p-5 animate-pulse">
          <div className="w-11 h-11 rounded-xl bg-gray-200 shrink-0" />
          <div className="flex-1 space-y-2">
            <div className="h-4 bg-gray-200 rounded w-40" />
            <div className="h-3 bg-gray-100 rounded w-56" />
            <div className="h-3 bg-gray-100 rounded w-32" />
          </div>
        </div>
      ))}
    </div>
  )
}
