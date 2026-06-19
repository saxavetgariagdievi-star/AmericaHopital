export interface UpdateBedDto
{
    patientId?: number | null;
    bedNumber?: string | null;
    isOccupied: boolean;
}