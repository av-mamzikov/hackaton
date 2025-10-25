import { useState, useEffect } from 'react'
import { RefreshCw, Award } from 'lucide-react'
import { AchievementTile } from '@/components/AchievementTile'
import { Button } from '@/components/ui/Button'
import { api } from '@/lib/api'
import type { Achievement } from '@/types/api'

export function AchievementsPage() {
  const [achievements, setAchievements] = useState<Achievement[]>([])
  const [loading, setLoading] = useState(true)

  const loadAchievements = async () => {
    try {
      setLoading(true)
      const data = await api.getAchievements()
      setAchievements(data)
    } catch (error) {
      console.error('Failed to load achievements:', error)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    loadAchievements()
  }, [])

  const handleRecheck = async () => {
    try {
      const result = await api.recheckAchievements()
      if (result.newAchievements.length > 0) {
        alert(
          `🎉 Новые достижения!\n\n${result.newAchievements.map((a) => `${a.icon} ${a.name}`).join('\n')}`
        )
        await loadAchievements()
      } else {
        alert('Новых достижений пока нет. Продолжайте выполнять квесты!')
      }
    } catch (error) {
      console.error('Failed to recheck achievements:', error)
    }
  }

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <RefreshCw className="w-8 h-8 animate-spin text-primary" />
      </div>
    )
  }

  const unlockedCount = achievements.filter((a) => a.unlockedAt).length
  const totalCount = achievements.length

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold flex items-center gap-3">
            <Award className="w-8 h-8 text-primary" />
            Достижения
          </h1>
          <p className="text-muted-foreground mt-2">
            Разблокировано: {unlockedCount} из {totalCount}
          </p>
        </div>
        <Button onClick={handleRecheck} variant="outline" className="gap-2">
          <RefreshCw className="w-4 h-4" />
          Проверить новые
        </Button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {achievements.map((achievement) => (
          <AchievementTile key={achievement.id} achievement={achievement} />
        ))}
      </div>

      {achievements.length === 0 && (
        <div className="text-center py-12 text-muted-foreground">
          <p>Достижения пока не загружены</p>
        </div>
      )}
    </div>
  )
}
