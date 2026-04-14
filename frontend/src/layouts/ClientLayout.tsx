import { Outlet } from 'react-router-dom';
import { Toaster } from 'react-hot-toast';
import { Zap } from 'lucide-react';

export function ClientLayout() {
  return (
    <div className="min-h-screen">
      {/* Minimal top bar */}
      <header className="fixed top-0 inset-x-0 z-50 border-b border-white/[0.06] bg-surface-1/80 backdrop-blur-md">
        <div className="max-w-6xl mx-auto px-6 h-14 flex items-center justify-between">
          <div className="flex items-center gap-2.5">
            <div className="w-7 h-7 rounded-lg bg-brand-600 flex items-center justify-center shadow-brand-glow">
              <Zap size={14} className="text-white" />
            </div>
            <span className="text-sm font-bold text-white">BarberApp</span>
          </div>
          <span className="text-xs text-slate-500">Reserva tu cita</span>
        </div>
      </header>

      <main className="pt-14">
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
            error:   { iconTheme: { primary: '#f87171', secondary: '#1e1e2a' } },
          }}
        />
        <Outlet />
      </main>
    </div>
  );
}
