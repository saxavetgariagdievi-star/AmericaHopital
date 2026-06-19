import { Component, HostListener, OnInit, Renderer2 } from '@angular/core';
import { PatientService } from '../../gateway/patient';
import { Patient } from '../../models/patient.interface';
import { Gender } from '../../models/gender';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-patient',
  templateUrl: './patient.html',
  imports: [FormsModule, CommonModule, RouterLink, RouterLinkActive],
  standalone: true,
  styleUrls: ['./patient.css']
})
export class PatientComponent implements OnInit
{

  patients: Patient[] = [];

  patient: Patient = this.initPatient();

  Gender = Gender; // template access
  menuOpen: boolean = false;
  mobileMenuOpen: boolean = false;
  isModalOpen: boolean = false;
  isDropdownOpen: boolean = false;
  loading = false;

  baseUrl = 'http://localhost:5031/';
  defaultImg = 'assets/foto/logo/logo1.jpg';

  constructor(private patientService: PatientService,
    private renderer: Renderer2,
    private route: ActivatedRoute
  ) { }

  ngOnInit(): void
  {
    this.loadPatients();
  }

  // INIT
  initPatient(): Patient
  {
    return {
      id: 0,
      firstName: '',
      lastName: '',
      phone: '',
      imgUrl: '',
      personNumber: 0,
      birthDate: '',
      gender: Gender.Male,
      appointments: [],
      consultations: []
    };
  }

  // GET ALL
  loadPatients(): void
  {
    this.loading = true;

    this.patientService.getAll().subscribe({
      next: (res) =>
      {
        this.patients = res.data;
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  // SAVE (POST / PUT)
  savePatient(): void
  {

    if (this.patient.id > 0)
    {

      this.patientService.update(this.patient.id, this.patient).subscribe({
        next: () =>
        {
          this.loadPatients();
          this.resetForm();
        }
      });

    } else
    {

      this.patientService.create(this.patient).subscribe({
        next: () =>
        {
          this.loadPatients();
          this.resetForm();
        }
      });

    }
  }

  // EDIT
  editPatient(p: Patient): void
  {
    this.patient = { ...p };
  }

  // DELETE
  deletePatient(id: number): void
  {
    if (!confirm('Delete this patient?')) return;

    this.patientService.delete(id).subscribe(() =>
    {
      this.loadPatients();
    });
  }

  // RESET
  resetForm(): void
  {
    this.patient = this.initPatient();
  }

  // IMAGE HANDLER
  getImage(url: string): string
  {
    if (!url) return this.defaultImg;
    return url.startsWith('http') ? url : this.baseUrl + url;
  }

  // ================= MODAL =================
  openModal()
  {

    this.isModalOpen = true;
    document.body.style.overflow = "hidden";
  }

  toggleMobileMenu(): void
  {
    this.mobileMenuOpen = !this.mobileMenuOpen;
  }

  /* DROPDOWN */
  toggleMenu(): void
  {
    this.menuOpen = !this.menuOpen;
  }

  /* CLOSE ALL */
  closeAllMenus(): void
  {
    this.mobileMenuOpen = false;
    this.menuOpen = false;
  }

  // ================= DROPDOWN =================
  toggleDropdown(event: Event): void
  {
    event.stopPropagation();
    this.isDropdownOpen = !this.isDropdownOpen;
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: Event): void
  {

    const target = event.target as HTMLElement;

    // dropdown xaricinə click
    if (!target.closest('.dropdown'))
    {
      this.isDropdownOpen = false;
      this.menuOpen = false;
    }

    // burger xaricinə click
    if (
      !target.closest('.burger') &&
      !target.closest('.navbar')
    )
    {
      this.mobileMenuOpen = false;

      this.renderer.setStyle(
        document.body,
        'overflow',
        'auto'
      );
    }
  }

  @HostListener('document:keydown.escape')
  onEscape(): void
  {
    this.closeAllMenus();
  }
  closeModal()
  {
    this.isModalOpen = false;
    document.body.style.overflow = "auto";
  }
}
