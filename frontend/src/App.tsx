import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { BarberLayout } from './layouts/BarberLayout';
import { ClientLayout } from './layouts/ClientLayout';
import { LoginPage } from './pages/LoginPage';
import { DashboardPage } from './pages/barber/DashboardPage';
import { SchedulesPage } from './pages/barber/SchedulesPage';
import { TimeBlocksPage } from './pages/barber/TimeBlocksPage';
import { AppointmentsPage } from './pages/barber/AppointmentsPage';
import { BookingPage } from './pages/client/BookingPage';

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<LoginPage />} />

        {/* Public Client Booking */}
        <Route path="/book" element={<ClientLayout />}>
          <Route index element={<BookingPage />} />
        </Route>

        {/* Barber Portal */}
        <Route path="/barber" element={<BarberLayout />}>
          <Route index element={<Navigate to="dashboard" replace />} />
          <Route path="dashboard"    element={<DashboardPage />} />
          <Route path="schedules"    element={<SchedulesPage />} />
          <Route path="timeblocks"   element={<TimeBlocksPage />} />
          <Route path="appointments" element={<AppointmentsPage />} />
          <Route path="queue"    element={<ComingSoon title="Cola de Espera" />} />
          <Route path="invoices" element={<ComingSoon title="Facturas" />} />
        </Route>

        <Route path="*" element={<Navigate to="/book" replace />} />
      </Routes>
    </BrowserRouter>
  );
}

function ComingSoon({ title }: { title: string }) {
  return (
    <div className="flex flex-col items-center justify-center h-96 animate-fade-in">
      <div className="glass-card px-12 py-10 text-center">
        <div className="w-14 h-14 rounded-2xl bg-brand-500/20 flex items-center justify-center mx-auto mb-4">
          <span className="text-2xl">🚧</span>
        </div>
        <h2 className="text-xl font-bold text-white mb-2">{title}</h2>
        <p className="text-slate-400 text-sm">Esta sección estará disponible próximamente.</p>
      </div>
    </div>
  );
}

export default App;
