export interface UpdateDiagnosisDto
{
    title?: string;
    symptoms?: string;
    description?: string;

    notes?: string;
    icd10Code?: string;

    severity?: string;
    isActive?: boolean;
}