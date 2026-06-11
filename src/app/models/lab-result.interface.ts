import { LabTest } from "./lab-test.interface";

export interface LabResult
{
    id: number;
    result: string;
    unit?: string;
    referenceRange: string;
    isAbnormal: boolean;
    labTestId: number;
    labTest?: LabTest;
}
