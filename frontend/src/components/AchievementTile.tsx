import { Lock } from 'lucide-react'
import { Card, CardContent } from './ui/Card'
import type { Achievement } from '@/types/api'
import { formatDateTime } from '@/lib/utils'

interface AchievementTileProps {
  achievement: Achievement
}

export function AchievementTile({ achievement }: AchievementTileProps) {
  const isUnlocked = !!achievement.unlockedAt

  return (
    <Card className={`transition-all ${!isUnlocked ? 'opacity-40' : ''}`}>
      <CardContent className="p-6">
        <div className="flex flex-col items-center text-center gap-3">
          <div
            className={`text-5xl ${
              isUnlocked ? 'filter-none' : 'grayscale opacity-50'
            }`}
          >
            {isUnlocked ? achievement.icon : <Lock className="w-12 h-12 text-muted-foreground" />}
          </div>
          <div>
            <h3 className="font-bold text-lg mb-1">{achievement.name}</h3>
            <p className="text-sm text-muted-foreground">{achievement.description}</p>
          </div>
          {isUnlocked && achievement.unlockedAt && (
            <div className="text-xs text-muted-foreground mt-2">
              Получено: {formatDateTime(achievement.unlockedAt)}
            </div>
          )}
        </div>
      </CardContent>
    </Card>
  )
}
