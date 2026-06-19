import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RoomService } from '../../gateway/room';
import { ApiResponse } from '../../models/api-response';
import { Room } from '../../models/room.interface';
import { RoomStatus } from '../../models/room-status.enum';

@Component({
    selector: 'app-room',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './room.html',
    styleUrl: './room.css'
})
export class RoomComponent implements OnInit
{

    // ================= DATA =================
    RoomStatus = RoomStatus;
    rooms: Room[] = [];

    // ================= FORM STATE =================
    id: number | null = null;

    name: string = '';
    roomNumber: number = 0;
    status: RoomStatus = RoomStatus.Available;
    capacity: number = 0;

    // ================= UI =================
    loading: boolean = false;

    constructor(private roomService: RoomService) { }

    ngOnInit(): void
    {
        this.getAll();
    }

    // ================= GET ALL =================
    getAll(): void
    {
        this.loading = true;

        this.roomService.getAll().subscribe({
            next: (res: ApiResponse<Room[]>) =>
            {
                this.rooms = res.data;
                this.loading = false;
            },
            error: () =>
            {
                this.loading = false;
            }
        });
    }

    // ================= SUBMIT (CREATE / UPDATE) =================
    submit(): void
    {

        const dto = {
            name: this.name,
            roomNumber: Number(this.roomNumber),
            status: Number(this.status),
            capacity: Number(this.capacity)
        };

        if (this.id)
        {

            this.roomService.update(this.id, dto).subscribe({
                next: () =>
                {
                    this.getAll();
                    this.clear();
                },
                error: err => console.log("UPDATE ERROR:", err)
            });

        } else
        {

            this.roomService.create(dto).subscribe({
                next: () =>
                {
                    this.getAll();
                    this.clear();
                },
                error: err => console.log("CREATE ERROR:", err)
            });

        }
    }

    // ================= EDIT =================
    edit(room: Room): void
    {
        this.id = room.id;
        this.name = room.name;
        this.roomNumber = room.roomNumber;
        this.status = room.status;
        this.capacity = room.capacity;
    }

    // ================= DELETE =================
    delete(id: number): void
    {
        this.roomService.delete(id).subscribe({
            next: () =>
            {
                this.rooms = this.rooms.filter(r => r.id !== id);
            },
            error: err => console.log("DELETE ERROR:", err)
        });
    }

    // ================= CLEAR FORM =================
    clear(): void
    {
        this.id = null;
        this.name = '';
        this.roomNumber = 0;
        this.status = RoomStatus.Available;
        this.capacity = 0;
    }

    // ================= STATUS TEXT (UI helper) =================
    getStatusText(status: RoomStatus): string
    {
        switch (status)
        {
            case RoomStatus.Available: return 'Available';
            case RoomStatus.Full: return 'Full';
            case RoomStatus.UnderMaintenance: return 'Under Maintenance';
            case RoomStatus.Cleaning: return 'Cleaning';
            case RoomStatus.Closed: return 'Closed';
            case RoomStatus.Occupied: return 'Occupied';
            default: return 'Unknown';
        }
    }

    // ================= STATUS CLASS =================
    getStatusClass(status: RoomStatus): string
    {
        switch (status)
        {
            case RoomStatus.Available: return 'available';
            case RoomStatus.Full: return 'full';
            case RoomStatus.UnderMaintenance: return 'maintenance';
            case RoomStatus.Cleaning: return 'cleaning';
            case RoomStatus.Closed: return 'closed';
            case RoomStatus.Occupied: return 'occupied';
            default: return '';
        }
    }
}
