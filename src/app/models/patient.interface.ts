import { Gender } from "./gender";

export interface Patient
{
    id: number;
    firstName: string;
    lastName: string;
    phone?: string;
    imgUrl: string;
    personNumber: number;
    birthDate: string;
    gender: Gender;
    appointments?: any[];
    consultations?: any[];
}