import { FiCpu } from 'react-icons/fi'
import { Button } from '@/components/ui/button'

function App() {
  return (
    <main className="grid min-h-svh place-items-center bg-background p-6 text-foreground">
      <section className="w-full max-w-md space-y-4 rounded-xl border bg-card p-6 text-card-foreground shadow-sm">
        <FiCpu aria-hidden="true" className="size-6 text-primary" />
        <div className="space-y-1">
          <h1 className="text-xl font-semibold tracking-tight">
            Hardware E-commerce
          </h1>
          <p className="text-sm text-muted-foreground">
            Frontend scaffold is ready. No feature UI has been implemented yet.
          </p>
        </div>
        <Button type="button" disabled>
          Awaiting approved prototype
        </Button>
      </section>
    </main>
  )
}

export default App
