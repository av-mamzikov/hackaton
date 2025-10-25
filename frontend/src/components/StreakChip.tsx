import { Flame } from 'lucide-react'
import { Badge } from './ui/Badge'

interface StreakChipProps {
  streak: number
}

export function StreakChip({ streak }: StreakChipProps) {
  return (
    <Badge variant="warning" className="text-base px-4 py-2 gap-2">
      <Flame className="w-5 h-5" />
      <span className="font-bold">{streak} дней</span>
    </Badge>
  )
}
