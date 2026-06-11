import { Diagnosis } from "./Diagnosis";

export interface MedicalRecord
{
    id: number,
    notes: string;
    diagnosis: string;
    patientName: string;
    symptoms: string;
    temperature?: number;
    heartRate?: number;
    bloodPressure: string;
    visitDate: string;
    imageUrl?: string;
    status: string;
    patientId: number;
    doctorId: number;
    diagnoses?: Diagnosis[];
}