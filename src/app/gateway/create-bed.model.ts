export interface CreateBedDto
{
    patientId?: number | null;
    bedNumber?: string | null;
    roomId: number;
}