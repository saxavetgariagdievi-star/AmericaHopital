export interface Prescription
{
    id?: number;
    description: string;
    medicationName: string;
    dosage: string;
    durationDays: number;
    instructions: string;
    quantity: number;
    refillsAllowed: number;
    status: string;
    medicalRecordId: number;
    doctorId: number;
}