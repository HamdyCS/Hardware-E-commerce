import { RouterProvider } from 'react-router'
import { Toaster } from 'sonner'
import { router } from '@/routes'
import { useSessionBootstrap } from '@/hooks/useAuth'
import { useAppSelector } from '@/store/hooks'

function SessionBootstrapper() {
  useSessionBootstrap()
  return null
}

function App() {
  const theme = useAppSelector((state) => state.ui.theme)

  return (
    <>
      <SessionBootstrapper />
      <RouterProvider router={router} />
      <Toaster
        position="top-center"
        theme={theme}
        richColors={false}
        closeButton={false}
        toastOptions={{ duration: 4000 }}
      />
    </>
  )
}

export default App
