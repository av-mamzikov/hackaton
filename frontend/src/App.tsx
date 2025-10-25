import { BrowserRouter, Routes, Route, Link, useLocation } from 'react-router-dom'
import { Home, BarChart3, Award } from 'lucide-react'
import { TodayPage } from './pages/TodayPage'
import { StatsPage } from './pages/StatsPage'
import { AchievementsPage } from './pages/AchievementsPage'
import { cn } from './lib/utils'

function Navigation() {
  const location = useLocation()

  const links = [
    { to: '/', icon: Home, label: 'Сегодня' },
    { to: '/stats', icon: BarChart3, label: 'Статистика' },
    { to: '/achievements', icon: Award, label: 'Достижения' },
  ]

  return (
    <nav className="border-b border-border bg-card">
      <div className="container mx-auto px-4">
        <div className="flex items-center justify-between h-16">
          <div className="flex items-center gap-2">
            <div className="text-2xl font-bold bg-gradient-to-r from-blue-500 to-purple-500 bg-clip-text text-transparent">
              QuestLog
            </div>
            <div className="text-xs text-muted-foreground">Жизнь как RPG</div>
          </div>
          <div className="flex gap-1">
            {links.map((link) => {
              const Icon = link.icon
              const isActive = location.pathname === link.to
              return (
                <Link
                  key={link.to}
                  to={link.to}
                  className={cn(
                    'flex items-center gap-2 px-4 py-2 rounded-md transition-colors',
                    isActive
                      ? 'bg-primary text-primary-foreground'
                      : 'text-muted-foreground hover:bg-accent hover:text-accent-foreground'
                  )}
                >
                  <Icon className="w-5 h-5" />
                  <span className="font-medium">{link.label}</span>
                </Link>
              )
            })}
          </div>
        </div>
      </div>
    </nav>
  )
}

function App() {
  return (
    <BrowserRouter>
      <div className="min-h-screen bg-background">
        <Navigation />
        <main className="container mx-auto px-4 py-8">
          <Routes>
            <Route path="/" element={<TodayPage />} />
            <Route path="/stats" element={<StatsPage />} />
            <Route path="/achievements" element={<AchievementsPage />} />
          </Routes>
        </main>
      </div>
    </BrowserRouter>
  )
}

export default App
