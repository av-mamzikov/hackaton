import { Trophy } from 'lucide-react'
import { Card, CardContent } from './ui/Card'

interface LevelBarProps {
  level: number
  xpCurrent: number
  xpRequired: number
  xpTotal: number
  gold: number
}

export function LevelBar({ level, xpCurrent, xpRequired, xpTotal, gold }: LevelBarProps) {
  const progress = (xpCurrent / xpRequired) * 100

  return (
    <Card className="bg-gradient-to-r from-blue-900/50 to-purple-900/50">
      <CardContent className="p-6">
        <div className="flex items-center justify-between mb-4">
          <div className="flex items-center gap-3">
            <div className="flex items-center justify-center w-12 h-12 rounded-full bg-primary/20 border-2 border-primary">
              <Trophy className="w-6 h-6 text-primary" />
            </div>
            <div>
              <div className="text-2xl font-bold">Уровень {level}</div>
              <div className="text-sm text-muted-foreground">Всего XP: {xpTotal}</div>
            </div>
          </div>
          <div className="text-right">
            <div className="text-2xl font-bold text-yellow-500">💰 {gold}</div>
            <div className="text-sm text-muted-foreground">Gold</div>
          </div>
        </div>
        <div className="space-y-2">
          <div className="flex justify-between text-sm">
            <span className="text-muted-foreground">Прогресс до уровня {level + 1}</span>
            <span className="font-medium">
              {xpCurrent} / {xpRequired} XP
            </span>
          </div>
          <div className="h-3 bg-secondary rounded-full overflow-hidden">
            <div
              className="h-full bg-gradient-to-r from-blue-500 to-purple-500 transition-all duration-500"
              style={{ width: `${progress}%` }}
            />
          </div>
        </div>
      </CardContent>
    </Card>
  )
}
