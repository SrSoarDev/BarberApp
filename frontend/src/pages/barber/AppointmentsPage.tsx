import { useEffect, useState } from 'react';
import { Scissors, XCircle, RefreshCw } from 'lucide-react';
import { format } from 'date-fns';
import { es } from 'date-fns/locale';
import toast from 'react-hot-toast';
import {
  getBarbers, getAppointments, cancelAppointment,
  BarberDto, AppointmentDto,
} from '../../services/api';
import { Modal } from '../../components/Modal';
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

export function AppointmentsPage() {
  const [barbers, setBarbers] = useState<BarberDto[]>([]);
  const [selectedBarber, setSelectedBarber] = useState<number | null>(null);
  const [selectedDate, setSelectedDate] = useState(format(new Date(), 'yyyy-MM-dd'));
  const [appointments, setAppointments] = useState<AppointmentDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [cancelConfirm, setCancelConfirm] = useState<number | null>(null);

  useEffect(() => {
    getBarbers().then(data => {
      setBarbers(data);
      if (data.length > 0) setSelectedBarber(data[0].id);
    }).catch(() => {});
  }, []);

  const fetchAppointments = () => {
    if (!selectedBarber) return;
    setLoading(true);
    getAppointments(selectedBarber, selectedDate)
      .then(setAppointments)
      .catch(() => setAppointments([]))
      .finally(() => setLoading(false));
  };

  useEffect(fetchAppointments, [selectedBarber, selectedDate]);

  const handleCancel = async (id: number) => {
    try {
      await cancelAppointment(id);
      toast.success('Cita cancelada y slots liberados');
      setCancelConfirm(null);
      fetchAppointments();
    } catch {
      toast.error('Error al cancelar la cita');
    }
  };

  // Build hour-by-hour timeline slots (8am to 7pm)
  const HOURS = Array.from({ length: 12 }, (_, i) => i + 8);

  const getAppointmentForHour = (hour: number) =>
    appointments.find(a => new Date(a.startDateTime).getHours() === hour);

  return (
    <div className="space-y-6 animate-fade-in">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-white">Citas</h1>
          <p className="text-slate-400 text-sm mt-0.5">Vista diaria de turnos programados</p>
        </div>
        <div className="flex items-center gap-3">
          <input
            type="date"
            className="input-field w-44"
            value={selectedDate}
            onChange={e => setSelectedDate(e.target.value)}
          />
          <button onClick={fetchAppointments} className="btn-ghost px-3">
            <RefreshCw size={15} />
          </button>
        </div>
      </div>

      {/* Barber Selector */}
      {barbers.length > 0 && (
        <div className="flex items-center gap-3">
          <span className="text-xs text-slate-500 font-medium">Barbero:</span>
          <div className="flex gap-2 flex-wrap">
            {barbers.map(b => (
              <button
                key={b.id}
                onClick={() => setSelectedBarber(b.id)}
                className={clsx(
                  'px-3.5 py-1.5 rounded-xl text-sm font-medium transition-all duration-150',
                  selectedBarber === b.id
                    ? 'bg-brand-600 text-white shadow-brand-glow'
                    : 'bg-surface-3 text-slate-400 hover:text-white hover:bg-surface-4'
                )}
              >
                {b.name}
              </button>
            ))}
          </div>
        </div>
      )}

      {/* Two-column layout: timeline + table */}
      <div className="grid grid-cols-1 xl:grid-cols-2 gap-6">
        {/* Visual Timeline */}
        <div className="glass-card overflow-hidden">
          <div className="px-6 py-4 border-b border-white/[0.06] flex items-center gap-2">
            <Scissors size={16} className="text-brand-400" />
            <h2 className="font-semibold text-sm text-white">Vista de Horario</h2>
            <span className="text-xs text-slate-500 ml-1">
              {format(new Date(selectedDate + 'T12:00:00'), "d 'de' MMMM", { locale: es })}
            </span>
          </div>
          <div className="p-4 space-y-2">
            {loading ? (
              <div className="py-12 flex items-center justify-center">
                <svg className="animate-spin h-6 w-6 text-brand-400" viewBox="0 0 24 24" fill="none">
                  <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
                  <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
                </svg>
              </div>
            ) : HOURS.map(hour => {
              const apt = getAppointmentForHour(hour);
              return (
                <div key={hour} className="flex items-start gap-3">
                  <span className="text-xs text-slate-600 w-10 pt-2 flex-shrink-0 font-mono">
                    {String(hour).padStart(2, '0')}:00
                  </span>
                  {apt ? (
                    <div className="flex-1 bg-brand-500/15 border border-brand-500/25 rounded-xl px-3 py-2">
                      <div className="flex items-center justify-between">
                        <div>
                          <p className="text-xs font-semibold text-brand-300">Cliente #{apt.clientId}</p>
                          <p className="text-[11px] text-slate-500">Servicio #{apt.serviceId}</p>
                        </div>
                        <span className={clsx('badge text-[10px]', STATUS_BADGE[apt.status] ?? 'badge-gray')}>
                          {STATUS_LABEL[apt.status] ?? apt.status}
                        </span>
                      </div>
                    </div>
                  ) : (
                    <div className="flex-1 h-10 rounded-xl bg-surface-3 border border-white/[0.04]" />
                  )}
                </div>
              );
            })}
          </div>
        </div>

        {/* Table */}
        <div className="glass-card overflow-hidden">
          <div className="px-6 py-4 border-b border-white/[0.06]">
            <h2 className="font-semibold text-sm text-white">
              Lista de Citas
              <span className="text-slate-500 font-normal ml-2">({appointments.length})</span>
            </h2>
          </div>
          {appointments.length === 0 ? (
            <div className="py-16 text-center">
              <Scissors size={32} className="text-slate-600 mx-auto mb-3" />
              <p className="text-slate-500 text-sm">Sin citas para este día</p>
            </div>
          ) : (
            <div className="divide-y divide-white/[0.04]">
              {appointments.map(apt => {
                const start = new Date(apt.startDateTime);
                const end   = new Date(apt.endDateTime);
                return (
                  <div key={apt.id} className="px-6 py-4 flex items-center justify-between hover:bg-white/[0.02] transition-colors">
                    <div>
                      <p className="text-sm font-semibold text-white">
                        {format(start, 'HH:mm')} – {format(end, 'HH:mm')}
                      </p>
                      <p className="text-xs text-slate-500 mt-0.5">
                        Cliente #{apt.clientId} · Servicio #{apt.serviceId}
                      </p>
                    </div>
                    <div className="flex items-center gap-2">
                      <span className={clsx('badge', STATUS_BADGE[apt.status] ?? 'badge-gray')}>
                        {STATUS_LABEL[apt.status] ?? apt.status}
                      </span>
                      {apt.status === 'Scheduled' && (
                        <button
                          onClick={() => setCancelConfirm(apt.id)}
                          className="btn-danger py-1 px-2 text-xs"
                          title="Cancelar cita"
                        >
                          <XCircle size={13} />
                        </button>
                      )}
                    </div>
                  </div>
                );
              })}
            </div>
          )}
        </div>
      </div>

      {/* Cancel Confirm Modal */}
      {cancelConfirm !== null && (
        <Modal title="Cancelar Cita" onClose={() => setCancelConfirm(null)}>
          <div className="flex items-start gap-3 mb-5">
            <div className="p-2 rounded-xl bg-red-500/20 mt-0.5">
              <XCircle size={18} className="text-red-400" />
            </div>
            <div>
              <p className="text-sm text-slate-300">¿Confirmas la cancelación de esta cita?</p>
              <p className="text-xs text-slate-500 mt-1">Los time slots serán liberados para futuras reservas.</p>
            </div>
          </div>
          <div className="flex justify-end gap-3">
            <button onClick={() => setCancelConfirm(null)} className="btn-ghost">Volver</button>
            <button
              onClick={() => handleCancel(cancelConfirm)}
              className="inline-flex items-center gap-2 px-5 py-2.5 bg-red-500/20 hover:bg-red-500/30 text-red-400 text-sm font-semibold rounded-xl transition-all active:scale-95"
            >
              <XCircle size={15} /> Cancelar Cita
            </button>
          </div>
        </Modal>
      )}
    </div>
  );
}
