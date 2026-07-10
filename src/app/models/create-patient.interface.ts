import { Gender } from "./gender";

export interface CreatePatient
{
    firstName: string;
    lastName: string;
    phone?: string;
    imgUrl?: string;
    personNumber: number;
    birthDate: string;
    gender: Gender;
}