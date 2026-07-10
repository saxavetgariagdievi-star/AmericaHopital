export interface Consultation
{
    id: number;
    patientId: number;
    patientName?: string;
    doctorId: number;
    doctorName?: string;
    appointmentId?: number | null;
    complaint: string;
    diagnosis?: string;
    prescription?: string;
    doctorNotes?: string;
    isVerified: boolean;
    isCompleted: boolean;
    isCancelled: boolean;
    otpSent: boolean;
    consultationDate: string;
}

export interface CreateConsultation
{
    patientId: number;
    doctorId: number;
    appointmentId?: number | null;
    complaint: string;
}

export interface UpdateConsultation
{
    id?: number;
    diagnosis?: string;
    prescription?: string;
    doctorNotes?: string;
    isVerified: boolean;
    isCompleted: boolean;
    isCancelled: boolean;
}

export interface GenerateOtp
{
    consultationId: number;
}

export interface VerifyOtp
{
    consultationId: number;
    code: string;
}

export enum ConsultationStatus
{
    Created = 0,
    WaitingOtp = 1,
    Active = 2,
    Rejected = 3,
    Completed = 4
}