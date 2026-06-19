export interface Diagnosis
{
  id: number;

  title: string;
  symptoms: string;
  description: string;

  notes?: string;
  icd10Code?: string;

  severity: string;

  isActive: boolean;

  diagnosedAt: Date;

  medicalRecordId: number;
  doctorId: number;
}