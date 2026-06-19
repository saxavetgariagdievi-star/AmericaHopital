export interface CreateDiagnosisDto
{
    title: string;
    symptoms: string;
    description: string;

    notes?: string;
    icD10Code?: string;

    medicalRecordId: number;
    doctorId: number;
}