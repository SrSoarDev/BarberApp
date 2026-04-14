import axios from 'axios';

const api = axios.create({
  baseURL: 'http://localhost:5000/api',
  headers: { 'Content-Type': 'application/json' },
});

// --- Types ---
export interface BarberDto {
  id: number;
  name: string;
  phone?: string;
}

export interface ServiceDto {
  id: number;
  name: string;
  description?: string;
}

export interface ScheduleDto {
  id: number;
  barberId: number;
  date: string;
  startTime: string;
  endTime: string;
}

export interface TimeBlockDto {
  id: number;
  barberId: number;
  date: string;
  startTime: string;
  endTime: string;
  reason: string;
}

export interface AppointmentDto {
  id: number;
  barberId: number;
  clientId: number;
  serviceId: number;
  startDateTime: string;
  endDateTime: string;
  status: string;
}

export interface SlotDto {
  startTime: string;
  isOccupied: boolean;
  isBlocked: boolean;
}

export interface BarberServiceDto {
  id: number;
  barberId: number;
  barberName: string;
  serviceId: number;
  serviceName: string;
  price: number;
  durationMinutes: number;
}

export interface ClientDto {
  id: number;
  name: string;
  phone?: string;
  email?: string;
}

// --- Barbers ---
export const getBarbers = () => api.get<BarberDto[]>('/barbers').then(r => r.data);

// --- Barber Services ---
export const getBarberServices = (barberId: number) =>
  api.get<BarberServiceDto[]>('/barberservices', { params: { barberId } }).then(r => r.data);

// --- Schedules ---
export const getSchedules = (barberId: number) =>
  api.get<ScheduleDto[]>(`/schedules/${barberId}`).then(r => r.data);

export const createSchedule = (data: { barberId: number; date: string; startTime: string; endTime: string }) =>
  api.post<number>('/schedules', data).then(r => r.data);

export const updateSchedule = (id: number, data: { id: number; startTime: string; endTime: string }) =>
  api.put(`/schedules/${id}`, data);

export const deleteSchedule = (id: number) => api.delete(`/schedules/${id}`);

// --- TimeBlocks ---
export const getTimeBlocks = (barberId: number) =>
  api.get<TimeBlockDto[]>(`/timeblocks/${barberId}`).then(r => r.data);

export const createTimeBlock = (data: {
  barberId: number; date: string; startTime: string; endTime: string; reason: string;
}) => api.post<number>('/timeblocks', data).then(r => r.data);

export const deleteTimeBlock = (id: number) => api.delete(`/timeblocks/${id}`);

// --- Clients ---
export const createClient = (data: { name: string; phone?: string; email?: string }) =>
  api.post<number>('/clients', data).then(r => r.data);

// --- Appointments ---
export const getAppointments = (barberId: number, date: string) =>
  api.get<AppointmentDto[]>(`/appointments/${barberId}`, { params: { date } }).then(r => r.data);

export const createAppointment = (data: {
  barberId: number; clientId: number; serviceId: number; startDateTime: string;
}) => api.post<number>('/appointments', data).then(r => r.data);

export const cancelAppointment = (id: number) => api.delete(`/appointments/${id}`);

// --- Availability ---
export const getAvailableSlots = (barberId: number, date: string) =>
  api.get<string[]>(`/availability/${barberId}`, { params: { date } }).then(r => r.data);
