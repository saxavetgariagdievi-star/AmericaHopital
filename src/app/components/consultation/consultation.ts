import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ConsultationService } from '../../gateway/consultation';
import { Consultation } from '../../models/consultation.model';
@Component({
  selector: 'app-consultation',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './consultation.html',
  styleUrl: './consultation.css',
})
export class ConsultationComponent implements OnInit
{
  consultations: Consultation[] = [];
  loading = false;
  consultationId: number | null = null;
  patientId: number | null = null;
  doctorId: number | null = null;
  appointmentId: number | null = null;
  complaint = '';
  diagnosis = '';
  prescription = '';
  doctorNotes = '';
  isVerified = false;
  isCompleted = false;
  isCancelled = false;
  otpCode = '';
  constructor(
    private consultationService: ConsultationService
  ) { }
  ngOnInit(): void
  {
    this.loadConsultations();
  }
  // ================= GET ALL =================

  loadConsultations(): void
  {
    this.loading = true;
    this.consultationService.getAll()
      .subscribe({

        next: (res: any) =>
        {
          this.consultations = res.data;
          this.loading = false;
        },
        error: (err) =>
        {
          console.log(
            "Consultation error:",
            err
          );
          this.loading = false;
        }
      });
  }
  // ================= CREATE =================
  save(): void
  {
    if (!this.patientId || !this.doctorId)
    {
      alert(
        "Patient ID və Doctor ID daxil edin"
      );
      return;
    }
    const data = {
      patientId: this.patientId,
      doctorId: this.doctorId,
      appointmentId: this.appointmentId,
      complaint: this.complaint
    };
    this.consultationService.create(data)
      .subscribe({
        next: () =>
        {
          alert(
            "Consultation yaradıldı"
          );
          this.clearForm();
          this.loadConsultations();
        },
        error: (err) =>
        {
          console.log(err);
        }
      });
  }
  // ================= GET BY ID =================

  getById(id: number)
  {
    this.consultationService
      .getById(id)
      .subscribe({
        next: (res) =>
        {
          console.log(res);
        },
        error: (err) =>
        {
          console.log(err);
        }
      });
  }
  // ================= EDIT =================

  edit(item: Consultation)
  {
    this.consultationId = item.id;
    this.diagnosis =
      item.diagnosis ?? '';
    this.prescription =
      item.prescription ?? '';
    this.doctorNotes =
      item.doctorNotes ?? '';
    this.isVerified =
      item.isVerified;
    this.isCompleted =
      item.isCompleted;
    this.isCancelled =
      item.isCancelled;

  }
  // ================= UPDATE =================
  update(): void
  {
    if (!this.consultationId)
      return;
    const data = {
      id: this.consultationId,
      diagnosis: this.diagnosis,
      prescription: this.prescription,
      doctorNotes: this.doctorNotes,
      isVerified: this.isVerified,
      isCompleted: this.isCompleted,
      isCancelled: this.isCancelled
    };
    this.consultationService
      .update(
        this.consultationId,
        data
      )
      .subscribe({
        next: () =>
        {
          alert(
            "Consultation yeniləndi"
          );
          this.loadConsultations();
        },
        error: (err) =>
        {
          console.log(err);
        }
      });
  }
  // ================= DELETE =================

  delete(id: number)
  {
    if (!confirm(
      "Consultation silinsin?"
    ))
      return;
    this.consultationService
      .delete(id)
      .subscribe({
        next: () =>
        {
          this.loadConsultations();
        },
        error: (err) =>
        {
          console.log(err);
        }
      });
  }

  // ================= STATUS =================
  changeStatus(
    id: number,
    status: number
  )
  {
    this.consultationService
      .changeStatus(id, status)
      .subscribe({
        next: () =>
        {
          this.loadConsultations();
        },
        error: (err) =>
        {
          console.log(err);
        }
      });
  }
  // ================= OTP GENERATE =================

  generateOtp(id: number)
  {
    this.consultationService
      .generateOtp({
        consultationId: id
      })
      .subscribe({
        next: (res) =>
        {
          console.log(
            "OTP:",
            res
          );
        },
        error: (err) =>
        {
          console.log(err);
        }
      });
  }
  // ================= OTP VERIFY =================

  verifyOtp(id: number)
  {
    this.consultationService
      .verifyOtp({
        consultationId: id,
        code: this.otpCode
      })
      .subscribe({
        next: () =>
        {
          alert(
            "OTP təsdiqləndi"
          );
          this.loadConsultations();
        },
        error: (err) =>
        {
          console.log(err);
        }
      });
  }
  // ================= CLEAR FORM =================
  clearForm()
  {
    this.patientId = null;
    this.doctorId = null;
    this.appointmentId = null;
    this.complaint = '';
  }
}
