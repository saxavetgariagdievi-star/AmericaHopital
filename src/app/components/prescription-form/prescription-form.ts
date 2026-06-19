import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { PrescriptionService } from '../../gateway/prescription';
import { Prescription } from '../../models/Prescription.interface';

@Component({
  selector: 'app-prescription-form',
  standalone: true,
  styleUrls: ['./prescription-form.css'],
  imports: [CommonModule, FormsModule,],
  templateUrl: './prescription-form.html',
})
export class PrescriptionFormComponent implements OnInit
{

  // ================= FORM MODEL =================
  id: number = 0;

  description = '';
  medicationName = '';
  dosage = '';
  durationDays = 0;

  instructions = '';
  quantity = 0;
  refillsAllowed = 0;

  status: string = 'Active'; // 🔥 FIX

  medicalRecordId = 0;
  doctorId = 0;

  // ================= LIST =================
  prescriptions: Prescription[] = [];
  selectedPatientId: number | null = null;

  loading = false;

  constructor(private prescriptionService: PrescriptionService) { }

  // ================= INIT =================
  ngOnInit(): void
  {
    this.getAll();
  }

  // ================= GET ALL =================
  getAll(): void
  {
    this.loading = true;

    this.prescriptionService.getAll().subscribe({
      next: (res: any) =>
      {
        this.prescriptions = res.data ?? res;
        this.loading = false;
      },
      error: (err) =>
      {
        console.error(err);
        this.loading = false;
      }
    });
  }

  // ================= GET BY PATIENT =================
  getByPatientId(): void
  {
    if (!this.selectedPatientId) return;

    this.prescriptionService.getByPatientId(this.selectedPatientId).subscribe({
      next: (res: any) =>
      {
        this.prescriptions = res.data ?? res;
      },
      error: (err) => console.error(err)
    });
  }

  // ================= CREATE =================
  create(): void
  {

    const payload: Prescription = {
      id: 0,
      description: this.description,
      medicationName: this.medicationName,
      dosage: this.dosage,
      durationDays: this.durationDays,

      instructions: this.instructions,
      quantity: this.quantity,
      refillsAllowed: this.refillsAllowed,

      status: this.status, // 🔥 IMPORTANT

      medicalRecordId: this.medicalRecordId,
      doctorId: this.doctorId
    };

    this.prescriptionService.create(payload).subscribe({
      next: () =>
      {
        alert('Created successfully');
        this.reset();
        this.getAll();
      },
      error: (err) => console.error(err.error)
    });
  }

  // ================= UPDATE =================
  update(): void
  {

    if (!this.id)
    {
      alert('ID yoxdur!');
      return;
    }

    const payload: Prescription = {
      id: this.id,
      description: this.description,
      medicationName: this.medicationName,
      dosage: this.dosage,
      durationDays: this.durationDays,

      instructions: this.instructions,
      quantity: this.quantity,
      refillsAllowed: this.refillsAllowed,

      status: this.status,

      medicalRecordId: this.medicalRecordId,
      doctorId: this.doctorId
    };

    this.prescriptionService.update(this.id, payload).subscribe({
      next: () =>
      {
        alert('Updated successfully');
        this.reset();
        this.getAll();
      },
      error: (err) => console.error(err.error)
    });
  }

  // ================= DELETE =================
  delete(id: number): void
  {

    if (!confirm('Silinsin?')) return;

    this.prescriptionService.delete(id).subscribe({
      next: () =>
      {
        alert('Deleted');
        this.getAll();
      },
      error: (err) => console.error(err.error)
    });
  }

  // ================= EDIT =================
  edit(p: Prescription): void
  {

    this.id = p.id!;

    this.description = p.description;
    this.medicationName = p.medicationName;
    this.dosage = p.dosage;
    this.durationDays = p.durationDays;

    this.instructions = p.instructions;
    this.quantity = p.quantity;
    this.refillsAllowed = p.refillsAllowed;

    this.status = p.status; // 🔥 FIX

    this.medicalRecordId = p.medicalRecordId;
    this.doctorId = p.doctorId;
  }

  // ================= RESET =================
  reset(): void
  {

    this.id = 0;

    this.description = '';
    this.medicationName = '';
    this.dosage = '';
    this.durationDays = 0;

    this.instructions = '';
    this.quantity = 0;
    this.refillsAllowed = 0;

    this.status = 'Active';

    this.medicalRecordId = 0;
    this.doctorId = 0;
  }
}
