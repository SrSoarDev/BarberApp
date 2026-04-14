import { useEffect, useState } from 'react';
import { format, addDays, startOfToday, isBefore } from 'date-fns';
import { es } from 'date-fns/locale';
import toast, { Toaster } from 'react-hot-toast';
import clsx from 'clsx';
import {
  ChevronRight, ChevronLeft, User, Scissors, CalendarDays,
  Clock, CheckCircle2, Zap, Star, Phone, Mail, Loader2
} from 'lucide-react';
import {
  getBarbers, getBarberServices, getAvailableSlots, createClient, createAppointment,
  BarberDto, BarberServiceDto,
} from '../../services/api';

/* ─────────────────────────────────────────────────────── */
/* TYPES                                                   */
/* ─────────────────────────────────────────────────────── */
interface Booking {
  barber:    BarberDto | null;
  service:   BarberServiceDto | null;
  date:      Date | null;
  slot:      string | null; // "HH:MM"
  clientName:  string;
  clientPhone: string;
  clientEmail: string;
}

const STEPS = [
  { id: 1, label: 'Barbero',  icon: User },
  { id: 2, label: 'Servicio', icon: Scissors },
  { id: 3, label: 'Fecha',    icon: CalendarDays },
  { id: 4, label: 'Horario',  icon: Clock },
  { id: 5, label: 'Tus datos',icon: User },
  { id: 6, label: 'Confirmar',icon: CheckCircle2 },
];

/* ─────────────────────────────────────────────────────── */
/* STEP INDICATOR                                          */
/* ─────────────────────────────────────────────────────── */
function StepIndicator({ step }: { step: number }) {
  return (
    <div className="flex items-center justify-center gap-1 mb-8">
      {STEPS.map((s, i) => {
        const done    = step > s.id;
        const current = step === s.id;
        return (
          <div key={s.id} className="flex items-center">
            <div className={clsx(
              'w-8 h-8 rounded-full flex items-center justify-center text-xs font-bold transition-all duration-300',
              done    && 'bg-brand-600 text-white shadow-brand-glow',
              current && 'bg-brand-600/30 border border-brand-500 text-brand-300 ring-2 ring-brand-500/30',
              !done && !current && 'bg-surface-3 text-slate-600'
            )}>
              {done ? <CheckCircle2 size={14} /> : s.id}
            </div>
            {i < STEPS.length - 1 && (
              <div className={clsx(
                'w-6 h-px mx-1 transition-all duration-500',
                step > s.id ? 'bg-brand-600' : 'bg-surface-4'
              )} />
            )}
          </div>
        );
      })}
    </div>
  );
}

/* ─────────────────────────────────────────────────────── */
/* NAV BUTTONS                                             */
/* ─────────────────────────────────────────────────────── */
function Nav({ step, canNext, onBack, onNext, nextLabel = 'Continuar' }:
  { step: number; canNext: boolean; onBack: () => void; onNext: () => void; nextLabel?: string }) {
  return (
    <div className="flex justify-between mt-8 pt-6 border-t border-white/[0.06]">
      <button
        onClick={onBack}
        disabled={step === 1}
        className="btn-ghost disabled:opacity-0 disabled:pointer-events-none"
      >
        <ChevronLeft size={16} /> Atrás
      </button>
      <button
        id="btn-next-step"
        onClick={onNext}
        disabled={!canNext}
        className="btn-primary"
      >
        {nextLabel} <ChevronRight size={16} />
      </button>
    </div>
  );
}

/* ─────────────────────────────────────────────────────── */
/* MAIN PAGE                                               */
/* ─────────────────────────────────────────────────────── */
export function BookingPage() {
  const [step, setStep] = useState(1);
  const [booking, setBooking] = useState<Booking>({
    barber: null, service: null, date: null, slot: null,
    clientName: '', clientPhone: '', clientEmail: '',
  });
  const [submitting, setSubmitting] = useState(false);
  const [confirmedId, setConfirmedId] = useState<number | null>(null);

  /* ── STEP 1: Barbers ─────────────────────────── */
  const [barbers, setBarbers] = useState<BarberDto[]>([]);
  useEffect(() => { getBarbers().then(setBarbers).catch(() => {}); }, []);

  /* ── STEP 2: Services ────────────────────────── */
  const [services, setServices] = useState<BarberServiceDto[]>([]);
  useEffect(() => {
    if (booking.barber) {
      getBarberServices(booking.barber.id).then(setServices).catch(() => setServices([]));
    }
  }, [booking.barber]);

  /* ── STEP 3: Calendar ────────────────────────── */
  const today = startOfToday();
  const [calOffset, setCalOffset] = useState(0);
  const calDays = Array.from({ length: 14 }, (_, i) => addDays(today, i + calOffset));

  /* ── STEP 4: Slots ───────────────────────────── */
  const [slots, setSlots] = useState<string[]>([]);
  const [loadingSlots, setLoadingSlots] = useState(false);
  useEffect(() => {
    if (booking.barber && booking.date) {
      setLoadingSlots(true);
      getAvailableSlots(booking.barber.id, format(booking.date, 'yyyy-MM-dd'))
        .then(setSlots)
        .catch(() => setSlots([]))
        .finally(() => setLoadingSlots(false));
    }
  }, [booking.barber, booking.date]);

  /* ── Submit ─────────────────────────────────── */
  const handleBook = async () => {
    if (!booking.barber || !booking.service || !booking.date || !booking.slot) return;
    setSubmitting(true);
    try {
      const clientId = await createClient({
        name: booking.clientName,
        phone: booking.clientPhone || undefined,
        email: booking.clientEmail || undefined,
      });
      const [h, m] = booking.slot.split(':').map(Number);
      const startDateTime = new Date(booking.date);
      startDateTime.setHours(h, m, 0, 0);

      const aptId = await createAppointment({
        barberId: booking.barber.id,
        clientId,
        serviceId: booking.service.serviceId,
        startDateTime: startDateTime.toISOString(),
      });
      setConfirmedId(aptId);
      setStep(6);
    } catch {
      toast.error('Error al reservar. Por favor intenta de nuevo.');
    } finally {
      setSubmitting(false);
    }
  };

  /* ── STEP 1 UI ──────────────────────────────── */
  const Step1 = () => (
    <div>
      <h2 className="text-xl font-bold text-white mb-1">Elige tu Barbero</h2>
      <p className="text-slate-400 text-sm mb-6">Selecciona el profesional de tu preferencia</p>
      {barbers.length === 0 ? (
        <div className="py-12 flex justify-center"><Loader2 size={24} className="animate-spin text-brand-400" /></div>
      ) : (
        <div className="grid gap-3">
          {barbers.map(b => (
            <button
              key={b.id}
              id={`barber-${b.id}`}
              onClick={() => setBooking(bk => ({ ...bk, barber: b, service: null, slot: null }))}
              className={clsx(
                'flex items-center gap-4 p-4 rounded-2xl border text-left transition-all duration-200',
                booking.barber?.id === b.id
                  ? 'border-brand-500 bg-brand-600/15 shadow-brand-glow'
                  : 'border-white/[0.06] bg-surface-2 hover:border-brand-500/40 hover:bg-surface-3'
              )}
            >
              <div className="w-12 h-12 rounded-xl bg-gradient-to-br from-brand-600 to-brand-800 flex items-center justify-center text-white font-bold text-lg flex-shrink-0">
                {b.name.charAt(0).toUpperCase()}
              </div>
              <div className="flex-1 min-w-0">
                <p className="font-semibold text-white">{b.name}</p>
                {b.phone && <p className="text-xs text-slate-400 mt-0.5 flex items-center gap-1"><Phone size={10} />{b.phone}</p>}
              </div>
              {booking.barber?.id === b.id && (
                <CheckCircle2 size={20} className="text-brand-400 flex-shrink-0" />
              )}
            </button>
          ))}
        </div>
      )}
      <Nav step={step} canNext={!!booking.barber} onBack={() => {}} onNext={() => setStep(2)} />
    </div>
  );

  /* ── STEP 2 UI ──────────────────────────────── */
  const Step2 = () => (
    <div>
      <h2 className="text-xl font-bold text-white mb-1">Elige tu Servicio</h2>
      <p className="text-slate-400 text-sm mb-6">Servicios de <span className="text-brand-300 font-medium">{booking.barber?.name}</span></p>
      {services.length === 0 ? (
        <div className="py-12 flex justify-center"><Loader2 size={24} className="animate-spin text-brand-400" /></div>
      ) : (
        <div className="grid gap-3">
          {services.map(s => (
            <button
              key={s.id}
              id={`service-${s.id}`}
              onClick={() => setBooking(bk => ({ ...bk, service: s, slot: null }))}
              className={clsx(
                'flex items-center gap-4 p-4 rounded-2xl border text-left transition-all duration-200',
                booking.service?.id === s.id
                  ? 'border-brand-500 bg-brand-600/15 shadow-brand-glow'
                  : 'border-white/[0.06] bg-surface-2 hover:border-brand-500/40 hover:bg-surface-3'
              )}
            >
              <div className="w-11 h-11 rounded-xl bg-surface-4 flex items-center justify-center flex-shrink-0">
                <Scissors size={18} className="text-brand-400" />
              </div>
              <div className="flex-1 min-w-0">
                <p className="font-semibold text-white">{s.serviceName}</p>
                <p className="text-xs text-slate-400 mt-0.5">{s.durationMinutes} min</p>
              </div>
              <div className="text-right flex-shrink-0">
                <p className="text-lg font-bold text-white">${s.price.toFixed(2)}</p>
                {booking.service?.id === s.id && <CheckCircle2 size={14} className="text-brand-400 ml-auto mt-1" />}
              </div>
            </button>
          ))}
        </div>
      )}
      <Nav step={step} canNext={!!booking.service} onBack={() => setStep(1)} onNext={() => setStep(3)} />
    </div>
  );

  /* ── STEP 3 UI ──────────────────────────────── */
  const Step3 = () => (
    <div>
      <h2 className="text-xl font-bold text-white mb-1">Elige la Fecha</h2>
      <p className="text-slate-400 text-sm mb-6">Selecciona el día de tu cita</p>

      <div className="flex items-center justify-between mb-4">
        <button
          onClick={() => setCalOffset(o => Math.max(0, o - 7))}
          disabled={calOffset === 0}
          className="btn-ghost px-3 disabled:opacity-30"
        >
          <ChevronLeft size={16} />
        </button>
        <span className="text-sm text-slate-300 font-medium capitalize">
          {format(addDays(today, calOffset), 'MMMM yyyy', { locale: es })}
        </span>
        <button onClick={() => setCalOffset(o => o + 7)} className="btn-ghost px-3">
          <ChevronRight size={16} />
        </button>
      </div>

      <div className="grid grid-cols-7 gap-2 mb-2">
        {['D','L','M','X','J','V','S'].map(d => (
          <p key={d} className="text-center text-[10px] font-semibold text-slate-600 uppercase">{d}</p>
        ))}
      </div>

      <div className="grid grid-cols-7 gap-2">
        {/* Blank slots to align day-of-week */}
        {Array.from({ length: calDays[0].getDay() }, (_, i) => (
          <div key={`empty-${i}`} />
        ))}
        {calDays.map(d => {
          const past     = isBefore(d, today);
          const selected = booking.date && format(d, 'yyyy-MM-dd') === format(booking.date, 'yyyy-MM-dd');
          return (
            <button
              key={d.toISOString()}
              disabled={past}
              onClick={() => setBooking(bk => ({ ...bk, date: d, slot: null }))}
              className={clsx(
                'h-11 rounded-xl text-sm font-medium transition-all duration-150 flex flex-col items-center justify-center gap-0.5',
                past && 'text-slate-700 cursor-not-allowed',
                !past && !selected && 'text-slate-300 hover:bg-surface-3 hover:text-white',
                selected && 'bg-brand-600 text-white shadow-brand-glow font-bold'
              )}
            >
              <span>{format(d, 'd')}</span>
              <span className="text-[9px] opacity-60 capitalize">{format(d, 'EEE', { locale: es })}</span>
            </button>
          );
        })}
      </div>

      {booking.date && (
        <div className="mt-4 text-center text-sm text-brand-300 font-medium animate-fade-in">
          📅&nbsp;{format(booking.date, "EEEE d 'de' MMMM", { locale: es })}
        </div>
      )}

      <Nav step={step} canNext={!!booking.date} onBack={() => setStep(2)} onNext={() => setStep(4)} />
    </div>
  );

  /* ── STEP 4 UI ──────────────────────────────── */
  const Step4 = () => (
    <div>
      <h2 className="text-xl font-bold text-white mb-1">Elige el Horario</h2>
      <p className="text-slate-400 text-sm mb-6">
        {booking.date && format(booking.date, "d 'de' MMMM  ·  ", { locale: es })}
        {booking.service?.durationMinutes} min con <span className="text-brand-300">{booking.barber?.name}</span>
      </p>
      {loadingSlots ? (
        <div className="py-12 flex justify-center"><Loader2 size={24} className="animate-spin text-brand-400" /></div>
      ) : slots.length === 0 ? (
        <div className="py-12 text-center">
          <Clock size={32} className="text-slate-600 mx-auto mb-3" />
          <p className="text-slate-400 text-sm font-medium">Sin disponibilidad este día</p>
          <p className="text-slate-600 text-xs mt-1">Prueba con otra fecha</p>
        </div>
      ) : (
        <div className="grid grid-cols-4 gap-2">
          {slots.map(slot => {
            // slot comes as "HH:MM:SS" — normalize
            const display = slot.slice(0, 5);
            return (
              <button
                key={slot}
                id={`slot-${display}`}
                onClick={() => setBooking(bk => ({ ...bk, slot: display }))}
                className={clsx(
                  'py-2.5 rounded-xl text-sm font-semibold transition-all duration-150',
                  booking.slot === display
                    ? 'bg-brand-600 text-white shadow-brand-glow'
                    : 'bg-surface-3 text-slate-300 border border-white/[0.06] hover:border-brand-500/40 hover:bg-surface-4'
                )}
              >
                {display}
              </button>
            );
          })}
        </div>
      )}
      <Nav step={step} canNext={!!booking.slot} onBack={() => setStep(3)} onNext={() => setStep(5)} />
    </div>
  );

  /* ── STEP 5 UI ──────────────────────────────── */
  const Step5 = () => (
    <div>
      <h2 className="text-xl font-bold text-white mb-1">Tus Datos</h2>
      <p className="text-slate-400 text-sm mb-6">Ingresa tu información de contacto</p>
      <div className="space-y-4">
        <div>
          <label className="block text-xs text-slate-400 mb-1.5">
            Nombre completo <span className="text-red-400">*</span>
          </label>
          <div className="relative">
            <User size={14} className="absolute left-3.5 top-1/2 -translate-y-1/2 text-slate-500" />
            <input
              id="client-name"
              type="text"
              placeholder="Juan Pérez"
              className="input-field pl-9"
              value={booking.clientName}
              onChange={e => setBooking(bk => ({ ...bk, clientName: e.target.value }))}
              required
            />
          </div>
        </div>
        <div>
          <label className="block text-xs text-slate-400 mb-1.5">Teléfono</label>
          <div className="relative">
            <Phone size={14} className="absolute left-3.5 top-1/2 -translate-y-1/2 text-slate-500" />
            <input
              id="client-phone"
              type="tel"
              placeholder="+1 (809) 000-0000"
              className="input-field pl-9"
              value={booking.clientPhone}
              onChange={e => setBooking(bk => ({ ...bk, clientPhone: e.target.value }))}
            />
          </div>
        </div>
        <div>
          <label className="block text-xs text-slate-400 mb-1.5">Correo electrónico</label>
          <div className="relative">
            <Mail size={14} className="absolute left-3.5 top-1/2 -translate-y-1/2 text-slate-500" />
            <input
              id="client-email"
              type="email"
              placeholder="juan@correo.com"
              className="input-field pl-9"
              value={booking.clientEmail}
              onChange={e => setBooking(bk => ({ ...bk, clientEmail: e.target.value }))}
            />
          </div>
        </div>
      </div>
      <Nav
        step={step}
        canNext={booking.clientName.trim().length >= 2}
        onBack={() => setStep(4)}
        onNext={() => setStep(5.5 as never)}     // will call handleBook
        nextLabel="Revisar Resumen"
      />
    </div>
  );

  /* ── STEP 5.5 → Summary before confirm ─────── */
  const StepSummary = () => (
    <div className="animate-slide-up">
      <h2 className="text-xl font-bold text-white mb-1">Confirmar tu cita</h2>
      <p className="text-slate-400 text-sm mb-6">Revisa los detalles antes de reservar</p>

      <div className="space-y-3 mb-6">
        {[
          { label: 'Barbero',  value: booking.barber?.name ?? '—' },
          { label: 'Servicio', value: `${booking.service?.serviceName} — $${booking.service?.price.toFixed(2)}` },
          { label: 'Duración', value: `${booking.service?.durationMinutes} minutos` },
          { label: 'Fecha',    value: booking.date ? format(booking.date, "EEEE d 'de' MMMM yyyy", { locale: es }) : '—' },
          { label: 'Hora',     value: booking.slot ?? '—' },
          { label: 'Cliente',  value: booking.clientName },
          ...(booking.clientPhone ? [{ label: 'Teléfono', value: booking.clientPhone }] : []),
          ...(booking.clientEmail ? [{ label: 'Email',    value: booking.clientEmail }] : []),
        ].map(({ label, value }) => (
          <div key={label} className="flex justify-between items-start gap-4 py-2.5 border-b border-white/[0.04]">
            <span className="text-xs text-slate-500 font-medium flex-shrink-0">{label}</span>
            <span className="text-sm text-white text-right capitalize">{value}</span>
          </div>
        ))}
      </div>

      <div className="flex justify-between mt-6">
        <button onClick={() => setStep(5)} className="btn-ghost">
          <ChevronLeft size={16} /> Atrás
        </button>
        <button
          id="btn-confirm-booking"
          onClick={handleBook}
          disabled={submitting}
          className="btn-primary"
        >
          {submitting
            ? <><Loader2 size={15} className="animate-spin" /> Reservando...</>
            : <><Zap size={15} /> Confirmar Reserva</>
          }
        </button>
      </div>
    </div>
  );

  /* ── STEP 6: SUCCESS ────────────────────────── */
  const StepSuccess = () => (
    <div className="text-center py-4 animate-slide-up">
      <div className="w-20 h-20 rounded-full bg-emerald-500/20 flex items-center justify-center mx-auto mb-5 shadow-[0_0_30px_rgba(52,211,153,0.2)]">
        <CheckCircle2 size={36} className="text-emerald-400" />
      </div>
      <h2 className="text-2xl font-bold text-white mb-2">¡Cita Reservada!</h2>
      <p className="text-slate-400 text-sm mb-1">Cita #{confirmedId} confirmada exitosamente</p>
      <p className="text-slate-500 text-xs mb-8">
        {booking.barber?.name} · {booking.service?.serviceName} · {booking.slot}
        {booking.date && ' · ' + format(booking.date, "d MMM", { locale: es })}
      </p>
      <div className="flex justify-center gap-3">
        <button
          onClick={() => { setStep(1); setBooking({ barber: null, service: null, date: null, slot: null, clientName: '', clientPhone: '', clientEmail: '' }); setConfirmedId(null); }}
          className="btn-primary"
        >
          <Star size={15} /> Nueva Reserva
        </button>
      </div>
    </div>
  );

  /* ─────────────────────────────────────────── */
  /* RENDER                                     */
  /* ─────────────────────────────────────────── */
  return (
    <div className="min-h-screen py-12 px-4">
      <Toaster position="top-center" />
      <div className="max-w-lg mx-auto">
        {/* Hero text */}
        {step === 1 && (
          <div className="text-center mb-8 animate-fade-in">
            <span className="badge badge-blue mb-3">✂️ Reserva en línea</span>
            <h1 className="text-3xl font-extrabold text-white mb-2 bg-gradient-to-r from-white via-slate-200 to-slate-400 bg-clip-text text-transparent">
              Agenda tu cita
            </h1>
            <p className="text-slate-400 text-sm">Rápido, sencillo y sin llamadas</p>
          </div>
        )}

        <StepIndicator step={step > 5 ? 6 : step} />

        <div className="glass-card p-6">
          {step === 1           && <Step1 />}
          {step === 2           && <Step2 />}
          {step === 3           && <Step3 />}
          {step === 4           && <Step4 />}
          {step === 5           && <Step5 />}
          {(step as number) > 5 && step < 6  && <StepSummary />}
          {step === 6           && <StepSuccess />}
        </div>
      </div>
    </div>
  );
}

