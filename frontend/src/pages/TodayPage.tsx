import { useState, useEffect } from 'react'
import { Plus, RefreshCw } from 'lucide-react'
import { LevelBar } from '@/components/LevelBar'
import { StreakChip } from '@/components/StreakChip'
import { QuestCard } from '@/components/QuestCard'
import { QuestModal } from '@/components/QuestModal'
import { Button } from '@/components/ui/Button'
import { api } from '@/lib/api'
import type { UserProfile, Quest, CreateQuestRequest, CompleteQuestResponse } from '@/types/api'

export function TodayPage() {
  const [profile, setProfile] = useState<UserProfile | null>(null)
  const [quests, setQuests] = useState<Quest[]>([])
  const [loading, setLoading] = useState(true)
  const [showModal, setShowModal] = useState(false)
  const [editingQuest, setEditingQuest] = useState<Quest | undefined>()

  const loadData = async () => {
    try {
      setLoading(true)
      const [profileData, questsData] = await Promise.all([
        api.getProfile(),
        api.getQuests('all'),
      ])
      setProfile(profileData)
      setQuests(questsData)
    } catch (error) {
      console.error('Failed to load data:', error)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    loadData()
  }, [])

  const handleCreateQuest = async (data: CreateQuestRequest) => {
    try {
      if (editingQuest) {
        const updated = await api.updateQuest(editingQuest.id, data)
        setQuests(quests.map((q) => (q.id === updated.id ? updated : q)))
      } else {
        const newQuest = await api.createQuest(data)
        setQuests([newQuest, ...quests])
      }
      setShowModal(false)
      setEditingQuest(undefined)
    } catch (error) {
      console.error('Failed to save quest:', error)
    }
  }

  const handleCompleteQuest = async (id: string) => {
    try {
      const result: CompleteQuestResponse = await api.completeQuest(id)
      setQuests(quests.map((q) => (q.id === result.quest.id ? result.quest : q)))
      setProfile(result.userProfile)

      if (result.newAchievements.length > 0) {
        alert(
          `🎉 Новые достижения!\n\n${result.newAchievements.map((a) => `${a.icon} ${a.name}`).join('\n')}`
        )
      }
    } catch (error) {
      console.error('Failed to complete quest:', error)
    }
  }

  const handleEditQuest = (quest: Quest) => {
    setEditingQuest(quest)
    setShowModal(true)
  }

  const handleDeleteQuest = async (id: string) => {
    if (!confirm('Удалить этот квест?')) return
    try {
      await api.deleteQuest(id)
      setQuests(quests.filter((q) => q.id !== id))
    } catch (error) {
      console.error('Failed to delete quest:', error)
    }
  }

  const activeQuests = quests.filter((q) => q.status !== 'done' && q.status !== 'archived')
  const completedQuests = quests.filter((q) => q.status === 'done')
  const todayCompleted = completedQuests.filter((q) => {
    if (!q.completedAt) return false
    const completedDate = new Date(q.completedAt).toDateString()
    return completedDate === new Date().toDateString()
  }).length

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <RefreshCw className="w-8 h-8 animate-spin text-primary" />
      </div>
    )
  }

  return (
    <div className="space-y-6">
      {profile && (
        <>
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-4">
              <h1 className="text-3xl font-bold">Сегодня</h1>
              <StreakChip streak={profile.dailyStreak} />
            </div>
            <Button onClick={() => setShowModal(true)} className="gap-2">
              <Plus className="w-5 h-5" />
              Новый квест
            </Button>
          </div>

          <LevelBar
            level={profile.currentLevel}
            xpCurrent={profile.xpProgressInCurrentLevel}
            xpRequired={profile.xpRequiredForNextLevel}
            xpTotal={profile.xpTotal}
            gold={profile.goldTotal}
          />

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div className="bg-card border border-border rounded-lg p-4 text-center">
              <div className="text-3xl font-bold text-primary">{activeQuests.length}</div>
              <div className="text-sm text-muted-foreground">Активных квестов</div>
            </div>
            <div className="bg-card border border-border rounded-lg p-4 text-center">
              <div className="text-3xl font-bold text-green-500">{todayCompleted}</div>
              <div className="text-sm text-muted-foreground">Выполнено сегодня</div>
            </div>
            <div className="bg-card border border-border rounded-lg p-4 text-center">
              <div className="text-3xl font-bold text-purple-500">{completedQuests.length}</div>
              <div className="text-sm text-muted-foreground">Всего выполнено</div>
            </div>
          </div>
        </>
      )}

      <div className="space-y-4">
        <h2 className="text-2xl font-bold">Активные квесты</h2>
        {activeQuests.length === 0 ? (
          <div className="text-center py-12 text-muted-foreground">
            <p>Нет активных квестов. Создайте свой первый квест!</p>
          </div>
        ) : (
          activeQuests.map((quest) => (
            <QuestCard
              key={quest.id}
              quest={quest}
              onComplete={handleCompleteQuest}
              onEdit={handleEditQuest}
              onDelete={handleDeleteQuest}
            />
          ))
        )}
      </div>

      {completedQuests.length > 0 && (
        <div className="space-y-4">
          <h2 className="text-2xl font-bold">Выполненные квесты</h2>
          {completedQuests.slice(0, 5).map((quest) => (
            <QuestCard
              key={quest.id}
              quest={quest}
              onComplete={handleCompleteQuest}
              onEdit={handleEditQuest}
              onDelete={handleDeleteQuest}
            />
          ))}
        </div>
      )}

      {showModal && (
        <QuestModal
          quest={editingQuest}
          onClose={() => {
            setShowModal(false)
            setEditingQuest(undefined)
          }}
          onSave={handleCreateQuest}
        />
      )}
    </div>
  )
}
