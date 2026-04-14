import { useEffect, useState } from 'react';
import { Clock, Plus, Trash2, AlertCircle } from 'lucide-react';
import { format } from 'date-fns';
import toast from 'react-hot-toast';
import {
  getBarbers, getTimeBlocks, createTimeBlock, deleteTimeBlock,
  BarberDto, TimeBlockDto,
} from '../../services/api';
import { Modal } from '../../components/Modal';
import clsx from 'clsx';

export function TimeBlocksPage() {
  const [barbers, setBarbers] = useState<BarberDto[]>([]);
  const [selectedBarber, setSelectedBarber] = useState<number | null>(null);
  const [blocks, setBlocks] = useState<TimeBlockDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [showModal, setShowModal] = useState(false);
  const [deleteConfirm, setDeleteConfirm] = useState<number | null>(null);
  const [submitting, setSubmitting] = useState(false);
  const [form, setForm] = useState({ date: '', startTime: '', endTime: '', reason: '' });

  useEffect(() => {
    getBarbers().then(data => {
      setBarbers(data);
      if (data.length > 0) setSelectedBarber(data[0].id);
    }).catch(() => {});
  }, []);

  useEffect(() => {
    if (!selectedBarber) return;
    setLoading(true);
    getTimeBlocks(selectedBarber)
      .then(setBlocks)
      .catch(() => setBlocks([]))
      .finally(() => setLoading(false));
  }, [selectedBarber]);

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedBarber) return;
    setSubmitting(true);
    try {
      await createTimeBlock({ barberId: selectedBarber, ...form });
      toast.success('Bloqueo de tiempo creado');
      setShowModal(false);
      setForm({ date: '', startTime: '', endTime: '', reason: '' });
      getTimeBlocks(selectedBarber).then(setBlocks);
    } catch {
      toast.error('Error: puede haber citas en ese horario');
    } finally {
      setSubmitting(false);
    }
  };

  const handleDelete = async (id: number) => {
    try {
      await deleteTimeBlock(id);
      toast.success('Bloqueo eliminado y slots liberados');
      setDeleteConfirm(null);
      if (selectedBarber) getTimeBlocks(selectedBarber).then(setBlocks);
    } catch {
      toast.error('Error al eliminar el bloqueo');
    }
  };

  return (
    <div className="space-y-6 animate-fade-in">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-white">Bloqueos de Tiempo</h1>
          <p className="text-slate-400 text-sm mt-0.5">Descansos, citas médicas o períodos fuera de servicio</p>
        </div>
        <button id="btn-add-timeblock" onClick={() => setShowModal(true)} className="btn-primary">
          <Plus size={16} />
          Nuevo Bloqueo
        </button>
      </div>

      {/* Barber Selector */}
      {barbers.length > 0 && (
        <div className="flex items-center gap-3">
          <span className="text-xs text-slate-500 font-medium">Barbero:</span>
          <div className="flex gap-2">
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

      {/* Table */}
      <div className="glass-card overflow-hidden">
        <div className="px-6 py-4 border-b border-white/[0.06] flex items-center gap-2">
          <Clock size={16} className="text-red-400" />
          <h2 className="font-semibold text-sm text-white">Períodos Bloqueados</h2>
        </div>

        {loading ? (
          <div className="py-16 flex items-center justify-center">
            <svg className="animate-spin h-6 w-6 text-brand-400" viewBox="0 0 24 24" fill="none">
              <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
              <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
            </svg>
          </div>
        ) : blocks.length === 0 ? (
          <div className="py-16 text-center">
            <Clock size={32} className="text-slate-600 mx-auto mb-3" />
            <p className="text-slate-500 text-sm">No hay bloqueos registrados</p>
          </div>
        ) : (
          <table className="w-full">
            <thead>
              <tr>
                <th className="table-header">Fecha</th>
                <th className="table-header">Inicio</th>
                <th className="table-header">Fin</th>
                <th className="table-header">Motivo</th>
                <th className="table-header">Acción</th>
              </tr>
            </thead>
            <tbody>
              {blocks.map(b => (
                <tr key={b.id} className="hover:bg-white/[0.02] transition-colors">
                  <td className="table-cell font-medium text-white">
                    {format(new Date(b.date + 'T00:00:00'), 'dd MMM yyyy')}
                  </td>
                  <td className="table-cell">{b.startTime.slice(0,5)}</td>
                  <td className="table-cell">{b.endTime.slice(0,5)}</td>
                  <td className="table-cell">
                    <span className="badge badge-yellow">{b.reason}</span>
                  </td>
                  <td className="table-cell">
                    <button onClick={() => setDeleteConfirm(b.id)} className="btn-danger py-1 px-2 text-xs">
                      <Trash2 size={13} />
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      {/* Create Modal */}
      {showModal && (
        <Modal title="Nuevo Bloqueo de Tiempo" onClose={() => setShowModal(false)}>
          <form onSubmit={handleCreate} className="space-y-4">
            <div>
              <label className="block text-xs text-slate-400 mb-1.5">Fecha</label>
              <input type="date" className="input-field" value={form.date}
                onChange={e => setForm(f => ({ ...f, date: e.target.value }))} required />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs text-slate-400 mb-1.5">Hora Inicio</label>
                <input type="time" className="input-field" value={form.startTime}
                  onChange={e => setForm(f => ({ ...f, startTime: e.target.value }))} required />
              </div>
              <div>
                <label className="block text-xs text-slate-400 mb-1.5">Hora Fin</label>
                <input type="time" className="input-field" value={form.endTime}
                  onChange={e => setForm(f => ({ ...f, endTime: e.target.value }))} required />
              </div>
            </div>
            <div>
              <label className="block text-xs text-slate-400 mb-1.5">Motivo</label>
              <input type="text" placeholder="Ej. Descanso, Cita médica..." className="input-field"
                value={form.reason}
                onChange={e => setForm(f => ({ ...f, reason: e.target.value }))} required />
            </div>
            <div className="flex justify-end gap-3 pt-2">
              <button type="button" onClick={() => setShowModal(false)} className="btn-ghost">Cancelar</button>
              <button type="submit" className="btn-primary" disabled={submitting}>
                {submitting ? 'Guardando...' : 'Crear Bloqueo'}
              </button>
            </div>
          </form>
        </Modal>
      )}

      {/* Delete Confirm */}
      {deleteConfirm !== null && (
        <Modal title="Eliminar Bloqueo" onClose={() => setDeleteConfirm(null)}>
          <div className="flex items-start gap-3 mb-5">
            <div className="p-2 rounded-xl bg-red-500/20 mt-0.5">
              <AlertCircle size={18} className="text-red-400" />
            </div>
            <p className="text-sm text-slate-300">
              ¿Eliminar este bloqueo? Los slots serán liberados nuevamente para citas.
            </p>
          </div>
          <div className="flex justify-end gap-3">
            <button onClick={() => setDeleteConfirm(null)} className="btn-ghost">Cancelar</button>
            <button
              onClick={() => handleDelete(deleteConfirm)}
              className="inline-flex items-center gap-2 px-5 py-2.5 bg-red-500/20 hover:bg-red-500/30 text-red-400 text-sm font-semibold rounded-xl transition-all active:scale-95"
            >
              <Trash2 size={15} /> Eliminar
            </button>
          </div>
        </Modal>
      )}
    </div>
  );
}
