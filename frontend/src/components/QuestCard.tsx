import { Check, Edit2, Trash2, Clock } from 'lucide-react'
import { Card, CardContent } from './ui/Card'
import { Button } from './ui/Button'
import { Badge } from './ui/Badge'
import type { Quest, QuestWeight } from '@/types/api'
import { formatDate } from '@/lib/utils'

interface QuestCardProps {
  quest: Quest
  onComplete: (id: string) => void
  onEdit: (quest: Quest) => void
  onDelete: (id: string) => void
}

const weightLabels: Record<QuestWeight, { label: string; color: string; xp: number }> = {
  1: { label: 'Trivial', color: 'bg-gray-600', xp: 10 },
  2: { label: 'Easy', color: 'bg-green-600', xp: 20 },
  3: { label: 'Medium', color: 'bg-blue-600', xp: 30 },
  5: { label: 'Hard', color: 'bg-purple-600', xp: 50 },
  8: { label: 'Epic', color: 'bg-orange-600', xp: 80 },
}

export function QuestCard({ quest, onComplete, onEdit, onDelete }: QuestCardProps) {
  const weightInfo = weightLabels[quest.weight]
  const isDone = quest.status === 'done'
  const isOverdue = quest.dueDate && new Date(quest.dueDate) < new Date() && !isDone

  return (
    <Card className={`transition-all ${isDone ? 'opacity-60' : ''}`}>
      <CardContent className="p-4">
        <div className="flex items-start gap-4">
          <button
            onClick={() => !isDone && onComplete(quest.id)}
            disabled={isDone}
            className={`flex-shrink-0 w-6 h-6 rounded border-2 flex items-center justify-center transition-all ${
              isDone
                ? 'bg-green-600 border-green-600'
                : 'border-muted-foreground hover:border-primary hover:bg-primary/10'
            }`}
          >
            {isDone && <Check className="w-4 h-4 text-white" />}
          </button>

          <div className="flex-1 min-w-0">
            <div className="flex items-start justify-between gap-2 mb-2">
              <h3 className={`font-semibold text-lg ${isDone ? 'line-through text-muted-foreground' : ''}`}>
                {quest.title}
              </h3>
              <div className="flex items-center gap-2 flex-shrink-0">
                <Badge className={`${weightInfo.color} text-white`}>
                  {weightInfo.label} • {weightInfo.xp} XP
                </Badge>
              </div>
            </div>

            {quest.description && (
              <p className="text-sm text-muted-foreground mb-3">{quest.description}</p>
            )}

            <div className="flex items-center gap-3 flex-wrap">
              {quest.tags.map((tag) => (
                <Badge key={tag} variant="secondary">
                  {tag}
                </Badge>
              ))}
              {quest.dueDate && (
                <Badge variant={isOverdue ? 'warning' : 'outline'} className="gap-1">
                  <Clock className="w-3 h-3" />
                  {formatDate(quest.dueDate)}
                </Badge>
              )}
            </div>
          </div>

          {!isDone && (
            <div className="flex gap-2 flex-shrink-0">
              <Button size="icon" variant="ghost" onClick={() => onEdit(quest)}>
                <Edit2 className="w-4 h-4" />
              </Button>
              <Button size="icon" variant="ghost" onClick={() => onDelete(quest.id)}>
                <Trash2 className="w-4 h-4 text-red-500" />
              </Button>
            </div>
          )}
        </div>
      </CardContent>
    </Card>
  )
}
