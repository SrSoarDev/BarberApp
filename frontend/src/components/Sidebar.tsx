import { NavLink, useNavigate } from 'react-router-dom';
import {
  LayoutDashboard, Calendar, Clock, Users, Scissors,
  Banknote, ChevronRight, LogOut, Zap,
} from 'lucide-react';
import clsx from 'clsx';

const NAV_ITEMS = [
  { to: '/barber/dashboard', label: 'Dashboard', icon: LayoutDashboard },
  { to: '/barber/schedules', label: 'Horarios',  icon: Calendar },
  { to: '/barber/timeblocks', label: 'Bloqueos',  icon: Clock },
  { to: '/barber/appointments', label: 'Citas',    icon: Scissors },
  { to: '/barber/queue', label: 'Cola Espera', icon: Users },
  { to: '/barber/invoices', label: 'Facturas',  icon: Banknote },
];

export function Sidebar() {
  const navigate = useNavigate();

  return (
    <aside className="fixed inset-y-0 left-0 w-60 bg-surface-1 border-r border-white/[0.06] flex flex-col z-40">
      {/* Logo */}
      <div className="px-5 py-6 border-b border-white/[0.06]">
        <div className="flex items-center gap-2.5">
          <div className="w-9 h-9 rounded-xl bg-brand-600 flex items-center justify-center shadow-brand-glow">
            <Zap size={18} className="text-white" />
          </div>
          <div>
            <p className="text-sm font-bold text-white leading-tight">BarberApp</p>
            <p className="text-[10px] text-slate-500">Panel del Barbero</p>
          </div>
        </div>
      </div>

      {/* Navigation */}
      <nav className="flex-1 px-3 py-4 space-y-0.5 overflow-y-auto">
        {NAV_ITEMS.map(({ to, label, icon: Icon }) => (
          <NavLink
            key={to}
            to={to}
            className={({ isActive }) =>
              clsx('sidebar-link group', isActive && 'active')
            }
          >
            {({ isActive }) => (
              <>
                <Icon size={17} className={isActive ? 'text-brand-400' : 'text-slate-500 group-hover:text-slate-300'} />
                <span className="flex-1">{label}</span>
                {isActive && <ChevronRight size={14} className="text-brand-400" />}
              </>
            )}
          </NavLink>
        ))}
      </nav>

      {/* Footer */}
      <div className="px-3 py-4 border-t border-white/[0.06]">
        <button
          onClick={() => navigate('/login')}
          className="sidebar-link w-full text-red-400 hover:text-red-300 hover:bg-red-500/10"
        >
          <LogOut size={17} />
          <span>Cerrar Sesión</span>
        </button>
      </div>
    </aside>
  );
}
