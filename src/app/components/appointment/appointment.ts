import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

import { AppointmentService } from '../../gateway/appointment';
import { ApiResponse } from '../../models/api-response';
import { AppointmentStatus } from '../../models/appointment-status.enum';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-appointment',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    RouterLinkActive
  ],
  templateUrl: './appointment.html',
  styleUrl: './appointment.css',
})
export class AppointmentComponent implements OnInit
{

  // ================= DATA =================
  appointments: any[] = [];

  // ================= UI =================
  menuOpen = false;
  mobileMenuOpen = false;
  isModalOpen = false;

  appointmentStatus = AppointmentStatus;

  selectedAppointmentId: number | null = null;

  // ================= SIMPLE STATE (NO FORM GROUP) =================
  patientId = 0;
  doctorId = 0;
  status = AppointmentStatus.Pending;

  appointmentDate = '';
  startTime = '';
  endTime = '';

  constructor(private appointmentService: AppointmentService) { }

  ngOnInit(): void
  {
    this.getAll();
  }

  // ================= GET ALL =================
  getAll()
  {
    this.appointmentService.getAll().subscribe({
      next: (res: ApiResponse<any>) =>
      {
        this.appointments = res.data;
      },
      error: (err) => console.log(err)
    });
  }

  // ================= DELETE =================
  delete(id: number)
  {
    this.appointmentService.delete(id).subscribe({
      next: () => this.getAll(),
      error: (err) => console.log(err)
    });
  }

  // ================= OPEN MODAL =================
  openModal()
  {
    this.isModalOpen = true;
    document.body.style.overflow = "hidden";
  }

  closeModal()
  {
    this.isModalOpen = false;
    document.body.style.overflow = "auto";
    this.clear();
  }

  // ================= SUBMIT (CREATE + UPDATE) =================
  submit()
  {

    const dto = {
      patientId: Number(this.patientId),
      doctorId: Number(this.doctorId),
      status: Number(this.status),

      appointmentDate: this.appointmentDate
        ? new Date(this.appointmentDate + 'T00:00:00').toISOString()
        : null,

      startTime: this.startTime ? this.startTime + ":00" : "00:00:00",
      endTime: this.endTime ? this.endTime + ":00" : "00:00:00"
    };

    console.log("FINAL DTO:", dto);

    if (this.selectedAppointmentId)
    {

      this.appointmentService.update(this.selectedAppointmentId, dto)
        .subscribe({
          next: () => this.getAll(),
          error: err => console.log("UPDATE ERROR:", err.error)
        });

    } else
    {

      this.appointmentService.create(dto)
        .subscribe({
          next: () =>
          {
            this.getAll();
            this.closeModal();
            this.clear();
          },
          error: err => console.log("CREATE ERROR:", err.error)
        });

    }
  }

  // ================= EDIT =================
  edit(appointment: any)
  {
    this.openModal();

    this.selectedAppointmentId = appointment.id;

    this.patientId = appointment.patientId;
    this.doctorId = appointment.doctorId;
    this.status = appointment.status;

    this.appointmentDate = appointment.appointmentDate?.split('T')[0];
    this.startTime = appointment.startTime;
    this.endTime = appointment.endTime;
  }

  // ================= CLEAR =================
  clear()
  {
    this.patientId = 0;
    this.doctorId = 0;
    this.status = AppointmentStatus.Pending;

    this.appointmentDate = '';
    this.startTime = '';
    this.endTime = '';

    this.selectedAppointmentId = null;
  }

  // ================= STATUS TEXT =================
  getStatusText(status: AppointmentStatus): string
  {
    switch (status)
    {
      case AppointmentStatus.Pending:
        return 'Pending';
      case AppointmentStatus.Approved:
        return 'Approved';
      case AppointmentStatus.Cancelled:
        return 'Cancelled';
      case AppointmentStatus.Completed:
        return 'Completed';
      default:
        return 'Unknown';
    }
  }

  // ================= STATUS CLASS =================
  getStatusClass(status: AppointmentStatus)
  {
    switch (status)
    {
      case AppointmentStatus.Pending: return 'pending';
      case AppointmentStatus.Approved: return 'approved';
      case AppointmentStatus.Cancelled: return 'cancelled';
      case AppointmentStatus.Completed: return 'completed';
      default: return '';
    }
  }

  // ================= UI =================
  toggleMobileMenu(): void
  {
    this.mobileMenuOpen = !this.mobileMenuOpen;
  }

  toggleMenu(): void
  {
    this.menuOpen = !this.menuOpen;
  }

  closeAllMenus(): void
  {
    this.mobileMenuOpen = false;
    this.menuOpen = false;
  }
}
