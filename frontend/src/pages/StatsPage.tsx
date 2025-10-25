import { useState, useEffect } from 'react'
import { RefreshCw } from 'lucide-react'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/Card'
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, PieChart, Pie, Cell } from 'recharts'
import { api } from '@/lib/api'
import type { StatsSummary } from '@/types/api'
import { formatDate } from '@/lib/utils'

const COLORS = ['#3b82f6', '#8b5cf6', '#ec4899', '#f59e0b', '#10b981', '#06b6d4']

export function StatsPage() {
  const [stats, setStats] = useState<StatsSummary | null>(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const loadStats = async () => {
      try {
        setLoading(true)
        const data = await api.getStats()
        setStats(data)
      } catch (error) {
        console.error('Failed to load stats:', error)
      } finally {
        setLoading(false)
      }
    }
    loadStats()
  }, [])

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <RefreshCw className="w-8 h-8 animate-spin text-primary" />
      </div>
    )
  }

  if (!stats) {
    return <div className="text-center py-12">Не удалось загрузить статистику</div>
  }

  const dailyChartData = stats.dailyStats
    .slice(-14)
    .map((day) => ({
      date: formatDate(day.date),
      quests: day.questsCompleted,
      xp: day.xpEarned,
      gold: day.goldEarned,
    }))
    .reverse()

  const tagChartData = Object.entries(stats.questsByTag).map(([tag, count]) => ({
    name: tag,
    value: count,
  }))

  const weightChartData = Object.entries(stats.questsByWeight).map(([weight, count]) => ({
    name: `Вес ${weight}`,
    value: count,
  }))

  const totalQuests = stats.dailyStats.reduce((sum, day) => sum + day.questsCompleted, 0)
  const totalXP = stats.dailyStats.reduce((sum, day) => sum + day.xpEarned, 0)
  const totalGold = stats.dailyStats.reduce((sum, day) => sum + day.goldEarned, 0)

  return (
    <div className="space-y-6">
      <h1 className="text-3xl font-bold">Статистика</h1>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        <Card>
          <CardContent className="p-6 text-center">
            <div className="text-4xl font-bold text-primary">{totalQuests}</div>
            <div className="text-sm text-muted-foreground mt-2">Всего квестов выполнено</div>
          </CardContent>
        </Card>
        <Card>
          <CardContent className="p-6 text-center">
            <div className="text-4xl font-bold text-blue-500">{totalXP}</div>
            <div className="text-sm text-muted-foreground mt-2">Всего XP заработано</div>
          </CardContent>
        </Card>
        <Card>
          <CardContent className="p-6 text-center">
            <div className="text-4xl font-bold text-yellow-500">{totalGold}</div>
            <div className="text-sm text-muted-foreground mt-2">Всего Gold заработано</div>
          </CardContent>
        </Card>
      </div>

      <Card>
        <CardHeader>
          <CardTitle>Квесты по дням (последние 14 дней)</CardTitle>
        </CardHeader>
        <CardContent>
          <ResponsiveContainer width="100%" height={300}>
            <BarChart data={dailyChartData}>
              <CartesianGrid strokeDasharray="3 3" stroke="#374151" />
              <XAxis dataKey="date" stroke="#9ca3af" />
              <YAxis stroke="#9ca3af" />
              <Tooltip
                contentStyle={{ backgroundColor: '#1f2937', border: '1px solid #374151' }}
                labelStyle={{ color: '#f3f4f6' }}
              />
              <Bar dataKey="quests" fill="#3b82f6" name="Квесты" />
            </BarChart>
          </ResponsiveContainer>
        </CardContent>
      </Card>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        <Card>
          <CardHeader>
            <CardTitle>Квесты по тегам</CardTitle>
          </CardHeader>
          <CardContent>
            {tagChartData.length > 0 ? (
              <ResponsiveContainer width="100%" height={300}>
                <PieChart>
                  <Pie
                    data={tagChartData}
                    cx="50%"
                    cy="50%"
                    labelLine={false}
                    label={(entry: any) => `${entry.name} (${(entry.percent * 100).toFixed(0)}%)`}
                    outerRadius={80}
                    fill="#8884d8"
                    dataKey="value"
                  >
                    {tagChartData.map((_, index) => (
                      <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                    ))}
                  </Pie>
                  <Tooltip
                    contentStyle={{ backgroundColor: '#1f2937', border: '1px solid #374151' }}
                  />
                </PieChart>
              </ResponsiveContainer>
            ) : (
              <div className="text-center py-12 text-muted-foreground">Нет данных</div>
            )}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Квесты по сложности</CardTitle>
          </CardHeader>
          <CardContent>
            {weightChartData.length > 0 ? (
              <ResponsiveContainer width="100%" height={300}>
                <BarChart data={weightChartData}>
                  <CartesianGrid strokeDasharray="3 3" stroke="#374151" />
                  <XAxis dataKey="name" stroke="#9ca3af" />
                  <YAxis stroke="#9ca3af" />
                  <Tooltip
                    contentStyle={{ backgroundColor: '#1f2937', border: '1px solid #374151' }}
                  />
                  <Bar dataKey="value" fill="#8b5cf6" name="Количество" />
                </BarChart>
              </ResponsiveContainer>
            ) : (
              <div className="text-center py-12 text-muted-foreground">Нет данных</div>
            )}
          </CardContent>
        </Card>
      </div>
    </div>
  )
}
