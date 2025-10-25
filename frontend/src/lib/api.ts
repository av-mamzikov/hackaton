import { getDeviceId } from './utils'
import type {
  UserProfile,
  Quest,
  CreateQuestRequest,
  UpdateQuestRequest,
  CompleteQuestResponse,
  Achievement,
  StatsSummary,
  QuestStatus,
} from '@/types/api'

const API_BASE = '/api'

async function apiCall<T>(endpoint: string, options: RequestInit = {}): Promise<T> {
  const response = await fetch(`${API_BASE}${endpoint}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      'x-device-id': getDeviceId(),
      ...options.headers,
    },
  })

  if (!response.ok) {
    throw new Error(`API Error: ${response.status} ${response.statusText}`)
  }

  return response.json()
}

export const api = {
  // User endpoints
  getProfile: () => apiCall<UserProfile>('/me'),

  // Quest endpoints
  getQuests: (status?: QuestStatus | 'all', tag?: string) => {
    const params = new URLSearchParams()
    if (status) params.append('status', status)
    if (tag) params.append('tag', tag)
    const query = params.toString()
    return apiCall<Quest[]>(`/quests${query ? `?${query}` : ''}`)
  },

  createQuest: (data: CreateQuestRequest) =>
    apiCall<Quest>('/quests', {
      method: 'POST',
      body: JSON.stringify(data),
    }),

  updateQuest: (id: string, data: UpdateQuestRequest) =>
    apiCall<Quest>(`/quests/${id}`, {
      method: 'PATCH',
      body: JSON.stringify(data),
    }),

  completeQuest: (id: string) =>
    apiCall<CompleteQuestResponse>(`/quests/${id}/complete`, {
      method: 'POST',
    }),

  deleteQuest: (id: string) =>
    apiCall<void>(`/quests/${id}`, {
      method: 'DELETE',
    }),

  // Stats endpoints
  getStats: (from?: string, to?: string) => {
    const params = new URLSearchParams()
    if (from) params.append('from', from)
    if (to) params.append('to', to)
    const query = params.toString()
    return apiCall<StatsSummary>(`/stats/summary${query ? `?${query}` : ''}`)
  },

  // Achievement endpoints
  getAchievements: () => apiCall<Achievement[]>('/achievements'),

  recheckAchievements: () =>
    apiCall<{ newAchievements: Achievement[] }>('/achievements/recheck', {
      method: 'POST',
    }),
}
