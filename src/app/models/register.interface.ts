import { UserRole } from "./user-role.enum";


export interface RegisterUserDto
{
    userName: string;
    email: string;
    password: string;
    role: UserRole;
}