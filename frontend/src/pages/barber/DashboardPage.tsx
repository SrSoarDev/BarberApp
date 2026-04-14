import { useEffect, useState } from 'react';
import {
  CalendarDays, Scissors, Clock4, Users,
  TrendingUp, CheckCircle2, XCircle,
} from 'lucide-react';
import { StatCard } from '../../components/StatCard';
import { getAppointments, getBarbers, AppointmentDto, BarberDto } from '../../services/api';
import { format } from 'date-fns';
import { es } from 'date-fns/locale';
import clsx from 'clsx';

const STATUS_BADGE: Record<string, string> = {
  Scheduled: 'badge-blue',
  Completed: 'badge-green',
  Cancelled: 'badge-red',
};

const STATUS_LABEL: Record<string, string> = {
  Scheduled: 'Programada',
  Completed: 'Completada',
  Cancelled: 'Cancelada',
};

export function DashboardPage() {
  const today = format(new Date(), 'yyyy-MM-dd');
  const [barbers, setBarbers] = useState<BarberDto[]>([]);
  const [selectedBarber, setSelectedBarber] = useState<number | null>(null);
  const [appointments, setAppointments] = useState<AppointmentDto[]>([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    getBarbers().then(data => {
      setBarbers(data);
      if (data.length > 0) setSelectedBarber(data[0].id);
    }).catch(() => {});
  }, []);

  useEffect(() => {
    if (!selectedBarber) return;
    setLoading(true);
    getAppointments(selectedBarber, today)
      .then(setAppointments)
      .catch(() => setAppointments([]))
      .finally(() => setLoading(false));
  }, [selectedBarber, today]);

  const scheduled  = appointments.filter(a => a.status === 'Scheduled').length;
  const completed  = appointments.filter(a => a.status === 'Completed').length;
  const cancelled  = appointments.filter(a => a.status === 'Cancelled').length;

  return (
    <div className="space-y-8 animate-fade-in">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-white">Dashboard</h1>
          <p className="text-slate-400 text-sm mt-0.5">
            {format(new Date(), "EEEE, d 'de' MMMM yyyy", { locale: es })}
          </p>
        </div>
        {barbers.length > 0 && (
          <select
            id="select-barber"
            className="input-field w-48"
            value={selectedBarber ?? ''}
            onChange={e => setSelectedBarber(Number(e.target.value))}
          >
            {barbers.map(b => (
              <option key={b.id} value={b.id}>{b.name}</option>
            ))}
          </select>
        )}
      </div>

      {/* Stat Cards */}
      <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
        <StatCard label="Citas Hoy"       value={appointments.length} icon={CalendarDays} />
        <StatCard label="Programadas"     value={scheduled}  icon={Scissors}    iconBg="bg-brand-500/20"   iconColor="text-brand-400" />
        <StatCard label="Completadas"     value={completed}  icon={CheckCircle2} iconBg="bg-emerald-500/20" iconColor="text-emerald-400" />
        <StatCard label="Canceladas"      value={cancelled}  icon={XCircle}      iconBg="bg-red-500/20"     iconColor="text-red-400" />
      </div>

      {/* Today's Timeline */}
      <div className="glass-card overflow-hidden">
        <div className="px-6 py-4 border-b border-white/[0.06] flex items-center justify-between">
          <div className="flex items-center gap-2">
            <Clock4 size={16} className="text-brand-400" />
            <h2 className="font-semibold text-sm text-white">Agenda del Día</h2>
          </div>
          <span className="badge badge-gray">{appointments.length} citas</span>
        </div>

        {loading ? (
          <div className="py-16 flex items-center justify-center">
            <svg className="animate-spin h-6 w-6 text-brand-400" viewBox="0 0 24 24" fill="none">
              <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
              <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
            </svg>
          </div>
        ) : appointments.length === 0 ? (
          <div className="py-16 text-center">
            <Users size={32} className="text-slate-600 mx-auto mb-3" />
            <p className="text-slate-500 text-sm">No hay citas para hoy</p>
          </div>
        ) : (
          <table className="w-full">
            <thead>
              <tr>
                <th className="table-header">Hora</th>
                <th className="table-header">Cliente</th>
                <th className="table-header">Servicio</th>
                <th className="table-header">Duración</th>
                <th className="table-header">Estado</th>
              </tr>
            </thead>
            <tbody>
              {appointments.map(apt => {
                const start = new Date(apt.startDateTime);
                const end   = new Date(apt.endDateTime);
                const mins  = Math.round((end.getTime() - start.getTime()) / 60000);
                return (
                  <tr key={apt.id} className="hover:bg-white/[0.02] transition-colors">
                    <td className="table-cell font-medium text-white">
                      {format(start, 'HH:mm')} – {format(end, 'HH:mm')}
                    </td>
                    <td className="table-cell">Cliente #{apt.clientId}</td>
                    <td className="table-cell">Servicio #{apt.serviceId}</td>
                    <td className="table-cell">{mins} min</td>
                    <td className="table-cell">
                      <span className={clsx('badge', STATUS_BADGE[apt.status] ?? 'badge-gray')}>
                        {STATUS_LABEL[apt.status] ?? apt.status}
                      </span>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        )}
      </div>

      {/* Quick stats footer */}
      <div className="grid grid-cols-2 gap-4">
        <StatCard
          label="Próximas esta semana"
          value="—"
          icon={TrendingUp}
          iconBg="bg-amber-500/20"
          iconColor="text-amber-400"
          trend="Conecta el backend para ver datos"
        />
        <StatCard
          label="Cola de espera"
          value="—"
          icon={Users}
          iconBg="bg-purple-500/20"
          iconColor="text-purple-400"
        />
      </div>
    </div>
  );
}
