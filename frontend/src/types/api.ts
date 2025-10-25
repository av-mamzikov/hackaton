export type QuestStatus = 'planned' | 'in_progress' | 'done' | 'archived'
export type QuestWeight = 1 | 2 | 3 | 5 | 8

export interface UserProfile {
  id: string
  xpTotal: number
  goldTotal: number
  dailyStreak: number
  currentLevel: number
  xpProgressInCurrentLevel: number
  xpRequiredForNextLevel: number
}

export interface Quest {
  id: string
  title: string
  description?: string
  status: QuestStatus
  weight: QuestWeight
  tags: string[]
  dueDate?: string
  completedAt?: string
  createdAt: string
}

export interface CreateQuestRequest {
  title: string
  description?: string
  status?: QuestStatus
  weight: QuestWeight
  tags?: string[]
  dueDate?: string
}

export interface UpdateQuestRequest {
  title?: string
  description?: string
  status?: QuestStatus
  weight?: QuestWeight
  tags?: string[]
  dueDate?: string
}

export interface CompleteQuestResponse {
  quest: Quest
  userProfile: UserProfile
  xpEarned: number
  goldEarned: number
  newAchievements: Achievement[]
}

export interface Achievement {
  id: string
  code: string
  name: string
  description: string
  icon: string
  unlockedAt?: string
}

export interface StatsSummary {
  dailyStats: DailyStat[]
  questsByTag: Record<string, number>
  questsByWeight: Record<string, number>
}

export interface DailyStat {
  date: string
  questsCompleted: number
  xpEarned: number
  goldEarned: number
}
