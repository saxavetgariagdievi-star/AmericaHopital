import { CommonModule } from '@angular/common';
import { Component, OnInit, Renderer2 } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { FormGroup, FormControl, Validators, ReactiveFormsModule } from '@angular/forms';

import { AppointmentService } from '../../gateway/appointment';
import { ApiResponse } from '../../models/api-response';
import { AppointmentStatus } from '../../models/appointment-status.enum';

@Component({
  selector: 'app-appointment',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    RouterLinkActive,
    ReactiveFormsModule
  ],
  templateUrl: './appointment.html',
  styleUrl: './appointment.css',
})
export class AppointmentComponent implements OnInit
{

  appointments: any[] = [];

  menuOpen = false;
  mobileMenuOpen = false;
  isModalOpen = false;

  appointmentStatus = AppointmentStatus;

  // ================= FORM =================
  appointmentForm = new FormGroup({
    patientId: new FormControl(0, Validators.required),
    doctorId: new FormControl(0, Validators.required),
    status: new FormControl(AppointmentStatus.Pending),
    appointmentDate: new FormControl(new Date().toISOString(), Validators.required),
    startTime: new FormControl('', Validators.required),
    endTime: new FormControl('', Validators.required),
    dateTime: new FormControl(new Date().toISOString())
  });

  constructor(
    private appointmentService: AppointmentService,
    private renderer: Renderer2
  ) { }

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

  // ================= CREATE (MODAL) =================
  openModal()
  {
    this.isModalOpen = true;
    document.body.style.overflow = "hidden";
  }

  closeModal()
  {
    this.isModalOpen = false;
    document.body.style.overflow = "auto";
    this.appointmentForm.reset();
  }

  submit()
  {
    if (this.appointmentForm.invalid) return;

    const data = this.appointmentForm.value;

    this.appointmentService.create(data).subscribe({
      next: () =>
      {
        this.getAll();
        this.closeModal();
      },
      error: err => console.log(err)
    });
  }

  // ================= STATUS =================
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
