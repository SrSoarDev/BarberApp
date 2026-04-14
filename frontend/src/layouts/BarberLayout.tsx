import { Outlet } from 'react-router-dom';
import { Sidebar } from '../components/Sidebar';
import { Toaster } from 'react-hot-toast';

export function BarberLayout() {
  return (
    <div className="min-h-screen flex">
      <Sidebar />
      <main className="flex-1 ml-60 overflow-y-auto">
        <Toaster
          position="top-right"
          toastOptions={{
            style: {
              background: '#1e1e2a',
              color: '#f8fafc',
              border: '1px solid rgba(255,255,255,0.08)',
              borderRadius: '12px',
              fontSize: '14px',
            },
            success: { iconTheme: { primary: '#34d399', secondary: '#1e1e2a' } },
            error: { iconTheme: { primary: '#f87171', secondary: '#1e1e2a' } },
          }}
        />
        <div className="px-8 py-8 max-w-7xl mx-auto">
          <Outlet />
        </div>
      </main>
    </div>
  );
}
