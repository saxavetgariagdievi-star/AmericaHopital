
import { RoomStatus } from "./room-status.enum";

export interface Room
{
    id: number;
    name: string;
    roomNumber: number;
    status: RoomStatus;
    capacity: number;
    ImgUrl: string;
}