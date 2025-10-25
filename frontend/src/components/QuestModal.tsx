import { useState, useEffect, type FormEvent } from 'react'
import { X } from 'lucide-react'
import { Button } from './ui/Button'
import { Input } from './ui/Input'
import { Card, CardContent, CardHeader, CardTitle } from './ui/Card'
import type { Quest, QuestWeight, QuestStatus, CreateQuestRequest } from '@/types/api'

interface QuestModalProps {
  quest?: Quest
  onClose: () => void
  onSave: (data: CreateQuestRequest) => void
}

export function QuestModal({ quest, onClose, onSave }: QuestModalProps) {
  const [title, setTitle] = useState(quest?.title || '')
  const [description, setDescription] = useState(quest?.description || '')
  const [weight, setWeight] = useState<QuestWeight>(quest?.weight || 3)
  const [status, setStatus] = useState<QuestStatus>(quest?.status || 'planned')
  const [tags, setTags] = useState(quest?.tags.join(', ') || '')
  const [dueDate, setDueDate] = useState(
    quest?.dueDate ? new Date(quest.dueDate).toISOString().split('T')[0] : ''
  )

  useEffect(() => {
    const handleEscape = (e: KeyboardEvent) => {
      if (e.key === 'Escape') onClose()
    }
    window.addEventListener('keydown', handleEscape)
    return () => window.removeEventListener('keydown', handleEscape)
  }, [onClose])

  const handleSubmit = (e: FormEvent) => {
    e.preventDefault()
    onSave({
      title,
      description: description || undefined,
      weight,
      status,
      tags: tags
        .split(',')
        .map((t) => t.trim())
        .filter(Boolean),
      dueDate: dueDate ? new Date(dueDate).toISOString() : undefined,
    })
  }

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center p-4 z-50">
      <Card className="w-full max-w-2xl max-h-[90vh] overflow-y-auto bg-slate-900">
        <CardHeader className="flex flex-row items-center justify-between">
          <CardTitle>{quest ? 'Редактировать квест' : 'Создать квест'}</CardTitle>
          <Button size="icon" variant="ghost" onClick={onClose}>
            <X className="w-5 h-5" />
          </Button>
        </CardHeader>
        <CardContent>
          <form onSubmit={handleSubmit} className="space-y-4">
            <div>
              <label className="block text-sm font-medium mb-2">Название *</label>
              <Input
                value={title}
                onChange={(e) => setTitle(e.target.value)}
                placeholder="Написать код для фронтенда"
                required
              />
            </div>

            <div>
              <label className="block text-sm font-medium mb-2">Описание</label>
              <textarea
                value={description}
                onChange={(e) => setDescription(e.target.value)}
                placeholder="Детальное описание квеста..."
                className="flex min-h-[100px] w-full rounded-md border border-border bg-background px-3 py-2 text-sm ring-offset-background placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2"
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-sm font-medium mb-2">Сложность *</label>
                <select
                  value={weight}
                  onChange={(e) => setWeight(Number(e.target.value) as QuestWeight)}
                  className="flex h-10 w-full rounded-md border border-border bg-slate-800 text-white px-3 py-2 text-sm ring-offset-background focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2"
                  required
                >
                  <option value={1} className="bg-slate-800 text-white">Trivial (10 XP)</option>
                  <option value={2} className="bg-slate-800 text-white">Easy (20 XP)</option>
                  <option value={3} className="bg-slate-800 text-white">Medium (30 XP)</option>
                  <option value={5} className="bg-slate-800 text-white">Hard (50 XP)</option>
                  <option value={8} className="bg-slate-800 text-white">Epic (80 XP)</option>
                </select>
              </div>

              <div>
                <label className="block text-sm font-medium mb-2">Статус</label>
                <select
                  value={status}
                  onChange={(e) => setStatus(e.target.value as QuestStatus)}
                  className="flex h-10 w-full rounded-md border border-border bg-slate-800 text-white px-3 py-2 text-sm ring-offset-background focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2"
                >
                  <option value="planned" className="bg-slate-800 text-white">Запланирован</option>
                  <option value="in_progress" className="bg-slate-800 text-white">В процессе</option>
                  <option value="done" className="bg-slate-800 text-white">Выполнен</option>
                </select>
              </div>
            </div>

            <div>
              <label className="block text-sm font-medium mb-2">Теги (через запятую)</label>
              <Input
                value={tags}
                onChange={(e) => setTags(e.target.value)}
                placeholder="coding, hackathon, frontend"
              />
            </div>

            <div>
              <label className="block text-sm font-medium mb-2">Срок выполнения</label>
              <Input 
                type="date" 
                value={dueDate} 
                onChange={(e) => setDueDate(e.target.value)}
                className="bg-slate-800 text-white [color-scheme:dark]"
              />
            </div>

            <div className="flex gap-3 justify-end pt-4">
              <Button type="button" variant="outline" onClick={onClose}>
                Отмена
              </Button>
              <Button type="submit">{quest ? 'Сохранить' : 'Создать'}</Button>
            </div>
          </form>
        </CardContent>
      </Card>
    </div>
  )
}
