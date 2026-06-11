export interface Bed
{
    id: number;
    bedNumber: number;
    roomId: boolean;
    isOccupied: boolean;
    patientId?: number | null;
}