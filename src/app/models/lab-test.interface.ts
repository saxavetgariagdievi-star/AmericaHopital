import { LabResult } from "./lab-result.interface";
import { Patient } from "./patient.interface";

export interface LabTest
{
    id: number;
    testName: string;
    patientId: number;
    patient?: Patient;
    labResults?: LabResult[];
}
