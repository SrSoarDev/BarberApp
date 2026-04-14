import { LucideIcon } from 'lucide-react';
import clsx from 'clsx';

interface StatCardProps {
  label: string;
  value: string | number;
  icon: LucideIcon;
  iconColor?: string;
  iconBg?: string;
  trend?: string;
}

export function StatCard({ label, value, icon: Icon, iconBg = 'bg-brand-500/20', iconColor = 'text-brand-400', trend }: StatCardProps) {
  return (
    <div className="stat-card animate-fade-in">
      <div className={clsx('p-3 rounded-xl', iconBg)}>
        <Icon size={20} className={iconColor} />
      </div>
      <div className="flex-1">
        <p className="text-xs text-slate-500 font-medium mb-0.5">{label}</p>
        <p className="text-2xl font-bold text-white">{value}</p>
        {trend && <p className="text-xs text-emerald-400 mt-0.5">{trend}</p>}
      </div>
    </div>
  );
}
