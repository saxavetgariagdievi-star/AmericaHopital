import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { BedService } from '../../gateway/bed';
import { ApiResponse } from '../../models/api-response';
import { Bed } from '../../models/bed.interface';

import { CreateBedDto } from '../../gateway/create-bed.model';
import { UpdateBedDto } from '../../gateway/update-bed.model';

@Component({
  selector: 'app-bed',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './bed.html',
  styleUrl: './bed.css'
})
export class BedComponent implements OnInit
{

  // ================= DATA =================
  beds: Bed[] = [];

  // ================= FORM STATE =================
  id: number | null = null;

  bedNumber: string = '';
  roomId: number = 0;
  patientId: number | null = null;

  isOccupied: boolean = false;

  // ================= UI =================
  loading: boolean = false;

  constructor(private bedService: BedService) { }

  ngOnInit(): void
  {
    this.getAll();
  }

  // ================= GET ALL =================
  getAll(): void
  {
    this.loading = true;

    this.bedService.getAll().subscribe({
      next: (res: ApiResponse<Bed[]>) =>
      {
        this.beds = res.data;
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

    // FIX: type safety + number conversion
    const safeRoomId = Number(this.roomId);
    const safePatientId = this.patientId !== null ? Number(this.patientId) : null;

    if (this.id)
    {

      // ================= UPDATE =================
      const dto: UpdateBedDto = {
        bedNumber: this.bedNumber?.toString() ?? null,
        patientId: safePatientId,
        isOccupied: this.isOccupied
      };

      this.bedService.update(this.id, dto).subscribe({
        next: () =>
        {
          this.getAll();
          this.clear();
        },
        error: err => console.log("UPDATE ERROR:", err)
      });

    } else
    {

      // ================= CREATE =================
      const dto: CreateBedDto = {
        bedNumber: this.bedNumber?.toString() ?? null,
        roomId: safeRoomId,
        patientId: safePatientId
      };

      this.bedService.create(dto).subscribe({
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
  edit(bed: Bed): void
  {
    this.id = bed.id;
    this.patientId = bed.patientId ?? null;
    this.isOccupied = bed.isOccupied;
  }

  // ================= DELETE =================
  delete(id: number): void
  {
    this.bedService.delete(id).subscribe({
      next: () =>
      {
        this.beds = this.beds.filter(b => b.id !== id);
      },
      error: err => console.log("DELETE ERROR:", err)
    });
  }

  // ================= OCCUPY =================
  occupy(bedId: number, patientId: number): void
  {
    this.bedService.occupy(bedId, patientId).subscribe({
      next: () => this.getAll(),
      error: err => console.log("OCCUPY ERROR:", err)
    });
  }

  // ================= RELEASE =================
  release(bedId: number): void
  {
    this.bedService.release(bedId).subscribe({
      next: () => this.getAll(),
      error: err => console.log("RELEASE ERROR:", err)
    });
  }

  // ================= CLEAR =================
  clear(): void
  {
    this.id = null;
    this.bedNumber = '';
    this.roomId = 0;
    this.patientId = null;
    this.isOccupied = false;
  }
}
