import { useEffect, useState } from 'react';
import { Calendar, Plus, Pencil, Trash2, AlertCircle } from 'lucide-react';
import { format } from 'date-fns';
import toast from 'react-hot-toast';
import {
  getBarbers, getSchedules, createSchedule, updateSchedule, deleteSchedule,
  BarberDto, ScheduleDto,
} from '../../services/api';
import { Modal } from '../../components/Modal';
import clsx from 'clsx';

export function SchedulesPage() {
  const [barbers, setBarbers] = useState<BarberDto[]>([]);
  const [selectedBarber, setSelectedBarber] = useState<number | null>(null);
  const [schedules, setSchedules] = useState<ScheduleDto[]>([]);
  const [loading, setLoading] = useState(false);

  const [showCreateModal, setShowCreateModal] = useState(false);
  const [showEditModal, setShowEditModal] = useState<ScheduleDto | null>(null);
  const [deleteConfirm, setDeleteConfirm] = useState<number | null>(null);

  const [form, setForm] = useState({ date: '', startTime: '', endTime: '' });
  const [editForm, setEditForm] = useState({ startTime: '', endTime: '' });
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    getBarbers().then(data => {
      setBarbers(data);
      if (data.length > 0) setSelectedBarber(data[0].id);
    }).catch(() => {});
  }, []);

  useEffect(() => {
    if (!selectedBarber) return;
    setLoading(true);
    getSchedules(selectedBarber)
      .then(setSchedules)
      .catch(() => setSchedules([]))
      .finally(() => setLoading(false));
  }, [selectedBarber]);

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedBarber) return;
    setSubmitting(true);
    try {
      await createSchedule({ barberId: selectedBarber, ...form });
      toast.success('Horario creado exitosamente');
      setShowCreateModal(false);
      setForm({ date: '', startTime: '', endTime: '' });
      getSchedules(selectedBarber).then(setSchedules);
    } catch {
      toast.error('Error al crear el horario');
    } finally {
      setSubmitting(false);
    }
  };

  const handleEdit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!showEditModal) return;
    setSubmitting(true);
    try {
      await updateSchedule(showEditModal.id, { id: showEditModal.id, ...editForm });
      toast.success('Horario actualizado');
      setShowEditModal(null);
      if (selectedBarber) getSchedules(selectedBarber).then(setSchedules);
    } catch {
      toast.error('Error al actualizar');
    } finally {
      setSubmitting(false);
    }
  };

  const handleDelete = async (id: number) => {
    try {
      await deleteSchedule(id);
      toast.success('Horario eliminado');
      setDeleteConfirm(null);
      if (selectedBarber) getSchedules(selectedBarber).then(setSchedules);
    } catch {
      toast.error('No se puede eliminar: hay citas activas');
    }
  };

  return (
    <div className="space-y-6 animate-fade-in">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-white">Horarios</h1>
          <p className="text-slate-400 text-sm mt-0.5">Gestiona la disponibilidad del barbero</p>
        </div>
        <button id="btn-add-schedule" onClick={() => setShowCreateModal(true)} className="btn-primary">
          <Plus size={16} />
          Nuevo Horario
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
          <Calendar size={16} className="text-brand-400" />
          <h2 className="font-semibold text-sm text-white">Horarios Registrados</h2>
        </div>

        {loading ? (
          <div className="py-16 flex items-center justify-center">
            <svg className="animate-spin h-6 w-6 text-brand-400" viewBox="0 0 24 24" fill="none">
              <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
              <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
            </svg>
          </div>
        ) : schedules.length === 0 ? (
          <div className="py-16 text-center">
            <Calendar size={32} className="text-slate-600 mx-auto mb-3" />
            <p className="text-slate-500 text-sm">No hay horarios registrados</p>
          </div>
        ) : (
          <table className="w-full">
            <thead>
              <tr>
                <th className="table-header">Fecha</th>
                <th className="table-header">Entrada</th>
                <th className="table-header">Salida</th>
                <th className="table-header">Duración</th>
                <th className="table-header">Acciones</th>
              </tr>
            </thead>
            <tbody>
              {schedules.map(s => {
                const [startH, startM] = s.startTime.split(':').map(Number);
                const [endH, endM]     = s.endTime.split(':').map(Number);
                const totalMins = (endH * 60 + endM) - (startH * 60 + startM);
                return (
                  <tr key={s.id} className="hover:bg-white/[0.02] transition-colors">
                    <td className="table-cell font-medium text-white">
                      {format(new Date(s.date + 'T00:00:00'), 'dd MMM yyyy')}
                    </td>
                    <td className="table-cell">{s.startTime.slice(0, 5)}</td>
                    <td className="table-cell">{s.endTime.slice(0, 5)}</td>
                    <td className="table-cell">
                      <span className="badge badge-blue">{totalMins} min</span>
                    </td>
                    <td className="table-cell">
                      <div className="flex items-center gap-1">
                        <button
                          onClick={() => { setShowEditModal(s); setEditForm({ startTime: s.startTime.slice(0,5), endTime: s.endTime.slice(0,5) }); }}
                          className="btn-ghost py-1 px-2 text-xs"
                        >
                          <Pencil size={13} />
                        </button>
                        <button
                          onClick={() => setDeleteConfirm(s.id)}
                          className="btn-danger py-1 px-2 text-xs"
                        >
                          <Trash2 size={13} />
                        </button>
                      </div>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        )}
      </div>

      {/* Create Modal */}
      {showCreateModal && (
        <Modal title="Nuevo Horario" onClose={() => setShowCreateModal(false)}>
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
            <div className="flex justify-end gap-3 pt-2">
              <button type="button" onClick={() => setShowCreateModal(false)} className="btn-ghost">Cancelar</button>
              <button type="submit" id="btn-save-schedule" className="btn-primary" disabled={submitting}>
                {submitting ? 'Guardando...' : 'Crear Horario'}
              </button>
            </div>
          </form>
        </Modal>
      )}

      {/* Edit Modal */}
      {showEditModal && (
        <Modal title="Editar Horario" onClose={() => setShowEditModal(null)}>
          <form onSubmit={handleEdit} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="block text-xs text-slate-400 mb-1.5">Hora Inicio</label>
                <input type="time" className="input-field" value={editForm.startTime}
                  onChange={e => setEditForm(f => ({ ...f, startTime: e.target.value }))} required />
              </div>
              <div>
                <label className="block text-xs text-slate-400 mb-1.5">Hora Fin</label>
                <input type="time" className="input-field" value={editForm.endTime}
                  onChange={e => setEditForm(f => ({ ...f, endTime: e.target.value }))} required />
              </div>
            </div>
            <div className="flex justify-end gap-3 pt-2">
              <button type="button" onClick={() => setShowEditModal(null)} className="btn-ghost">Cancelar</button>
              <button type="submit" className="btn-primary" disabled={submitting}>
                {submitting ? 'Guardando...' : 'Actualizar'}
              </button>
            </div>
          </form>
        </Modal>
      )}

      {/* Delete Confirm */}
      {deleteConfirm !== null && (
        <Modal title="Eliminar Horario" onClose={() => setDeleteConfirm(null)}>
          <div className="flex items-start gap-3 mb-5">
            <div className="p-2 rounded-xl bg-red-500/20 mt-0.5">
              <AlertCircle size={18} className="text-red-400" />
            </div>
            <div>
              <p className="text-sm text-slate-300">
                ¿Estás seguro de que deseas eliminar este horario?
              </p>
              <p className="text-xs text-slate-500 mt-1">
                Si hay citas activas en ese día, no podrá eliminarse.
              </p>
            </div>
          </div>
          <div className="flex justify-end gap-3">
            <button onClick={() => setDeleteConfirm(null)} className="btn-ghost">Cancelar</button>
            <button
              id="btn-confirm-delete-schedule"
              onClick={() => handleDelete(deleteConfirm)}
              className="inline-flex items-center gap-2 px-5 py-2.5 bg-red-500/20 hover:bg-red-500/30 text-red-400 text-sm font-semibold rounded-xl transition-all active:scale-95"
            >
              <Trash2 size={15} />
              Eliminar
            </button>
          </div>
        </Modal>
      )}
    </div>
  );
}
