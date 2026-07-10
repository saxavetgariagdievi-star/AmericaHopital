import { Gender } from "./gender";

export interface UpdatePatient
{
    firstName?: string;
    lastName?: string;

    phone?: string;
    imgUrl?: string;

    birthDate?: string; // ISO string

    personNumber?: number;

    gender?: Gender;
}