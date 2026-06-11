import { Department } from "./department.interface";

export interface Hospital
{
    id: number;
    hospitalName: string;
    address: string;
    email: string;
    departments: Department[];
}