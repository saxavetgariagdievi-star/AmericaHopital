import { AppointmentStatus } from "./appointment-status.enum";

export interface Appointment
{
    id: number;
    doctorId: number;
    patientId: number;
    appointmentDate: string;
    doctorName: string;
    patientName: string;
    startTime: string;
    endTime: string;
    status: AppointmentStatus;
}