import { Component, HostListener, OnInit, Renderer2 } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';

import { PatientService } from '../../gateway/patient';
import { Patient } from '../../models/patient.interface';
import { UpdatePatient } from '../../models/update-patient.interface';
import { Gender } from '../../models/gender';

@Component({
  selector: 'app-patient',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './patient.html',
  styleUrls: ['./patient.css']
})
export class PatientComponent implements OnInit
{
  // Dashboard stilində istifadə olunacaq əsas obyekt
  patient: Patient | null = null;

  loading = true;
  errorMessage = '';
  successMessage = '';

  // Menyu və Dropdown idarəetmə vəziyyətləri
  isDropdownOpen = false;
  mobileMenuOpen = false;
  menuOpen = false;
  isModalOpen = false;

  readonly Gender = Gender;

  // Redaktə formunun ilkin modeli
  editPatient: UpdatePatient = {
    firstName: '',
    lastName: '',
    phone: '',
    imgUrl: '',
    birthDate: '',
    personNumber: undefined,
    gender: undefined
  };

  constructor(
    private patientService: PatientService,
    private router: Router,
    private renderer: Renderer2
  ) { }

  ngOnInit(): void
  {
    // 🔥 1. TOKEN YOXlANIŞI (CRITICAL)
    const token = localStorage.getItem('token');

    if (!token)
    {
      console.log('TOKEN TAPILMADI -> Giriş səhifəsinə yönləndirilir');
      this.router.navigate(['/']);
      return;
    }

    // 🔥 2. PROFILE MƏLUMATLARININ YÜKLƏNMƏSİ
    this.loadPatient();
  }

  loadPatient(): void
  {
    this.loading = true;
    this.errorMessage = '';

    this.patientService.getMyProfile().subscribe({
      next: (res: any) =>
      {
        console.log('PATIENT RESPONSE:', res);
        this.patient = res.data;
        this.loading = false;

        // Əgər istifadəçi məlumatları içində rol gəlirsə, yaddaşı təzələyirik
        if (res.data?.role !== undefined)
        {
          localStorage.setItem('role', res.data.role.toString());
        }
      },
      error: (err) =>
      {
        console.error('PATIENT ERROR:', err);
        this.loading = false;

        // 🔥 3. TOKEN YANLIŞDIRSA AVTOMATİK ÇIXIŞ (401)
        if (err.status === 401)
        {
          console.log('TOKEN SƏLAHİYYƏTSİZDİR -> Çıxış edilir');
          this.clearSessionAndRedirect();
          return;
        }

        // 🔥 4. SƏLAHİYYƏT YOXDURSA (403 FORBIDDEN) - DÖVRƏDƏN ÇIXMAQ ÜÇÜN
        if (err.status === 403)
        {
          console.log('ROL SƏLAHIYYƏTİ ÇATMIR (403)');
          this.errorMessage = 'Giriş qadağandır. Sizin bu profil məlumatlarını görmək üçün rol səlahiyyətiniz yoxdur (Admin hesabı ilə Patient endpointinə müraciət edilir).';
          return;
        }

        if (err.status === 404)
        {
          this.errorMessage = 'Xəstə profili tapılmadı.';
          return;
        }

        this.errorMessage = err?.error?.message || 'Xəstə məlumatları yüklənə bilmədi.';
      }
    });
  }

  openEditModal(): void
  {
    if (!this.patient) return;

    this.editPatient = {
      firstName: this.patient.firstName ?? '',
      lastName: this.patient.lastName ?? '',
      phone: this.patient.phone ?? '',
      imgUrl: this.patient.imgUrl ?? '',
      birthDate: this.toDateInputValue(this.patient.birthDate),
      personNumber: this.patient.personNumber ?? undefined,
      gender: this.patient.gender ?? undefined
    };

    this.isModalOpen = true;
    this.renderer.setStyle(document.body, 'overflow', 'hidden');
  }

  savePatient(): void
  {
    if (!this.patient?.id)
    {
      this.errorMessage = 'Xəstə ID-si tapılmadı.';
      return;
    }

    this.successMessage = '';
    this.errorMessage = '';

    const dto: UpdatePatient = {
      ...this.editPatient,
      personNumber: this.editPatient.personNumber ? Number(this.editPatient.personNumber) : undefined,
      gender: this.editPatient.gender ? (Number(this.editPatient.gender) as Gender) : undefined
    };

    this.patientService.update(this.patient.id, dto).subscribe({
      next: (res) =>
      {
        this.patient = res.data;
        this.successMessage = 'Profil uğurla yeniləndi.';
        this.closeModal();
      },
      error: (err) =>
      {
        console.error('UPDATE PATIENT ERROR:', err);

        if (err.status === 401)
        {
          this.clearSessionAndRedirect();
          return;
        }

        if (err.status === 403)
        {
          this.errorMessage = 'Bu profili yeniləmək üçün icazəniz yoxdur (403 Forbidden).';
          return;
        }

        this.errorMessage = err?.error?.message || 'Profil yenilənmədi.';
      }
    });
  }

  deletePatient(): void
  {
    if (!this.patient?.id) return;

    if (!confirm('Xəstə profilini silmək istədiyinizdən əminsiniz?')) return;

    this.patientService.delete(this.patient.id).subscribe({
      next: () =>
      {
        this.clearSessionAndRedirect();
      },
      error: (err) =>
      {
        console.error('DELETE PATIENT ERROR:', err);
        this.errorMessage = err?.error?.message || 'Profil silinmədi.';
      }
    });
  }

  getGenderName(gender?: Gender): string
  {
    switch (Number(gender))
    {
      case Gender.Male: return 'Kişi';
      case Gender.Female: return 'Qadın';
      case Gender.Other: return 'Digər';
      default: return 'Seçilməyib';
    }
  }

  private toDateInputValue(date?: string): string
  {
    if (!date) return '';
    return date.substring(0, 10);
  }

  /* ================= MOBILE MENU INTERACTIONS ================= */
  toggleMobileMenu(): void
  {
    this.mobileMenuOpen = !this.mobileMenuOpen;
    this.renderer.setStyle(
      document.body,
      'overflow',
      this.mobileMenuOpen ? 'hidden' : 'auto'
    );
  }

  /* ================= DESKTOP MENU INTERACTIONS ================= */
  toggleMenu(): void
  {
    this.menuOpen = !this.menuOpen;
  }

  /* ================= NAVBAR DROPDOWN ================= */
  toggleDropdown(event: Event): void
  {
    event.stopPropagation();
    this.isDropdownOpen = !this.isDropdownOpen;
  }

  /* ================= EVENTS & HOST LISTENERS ================= */
  @HostListener('document:click', ['$event'])
  onDocumentClick(event: Event): void
  {
    const target = event.target as HTMLElement;

    // Əgər klik dropdown elementinin xaricinə edilirsə bağla
    if (!target.closest('.dropdown'))
    {
      this.isDropdownOpen = false;
      this.menuOpen = false;
    }

    // Burger menyudan kənara kliklədikdə bağla
    if (!target.closest('.burger') && !target.closest('.navbar'))
    {
      this.mobileMenuOpen = false;
      this.renderer.setStyle(document.body, 'overflow', 'auto');
    }
  }

  @HostListener('document:keydown.escape')
  onEscape(): void
  {
    this.closeAllMenus();
    this.closeModal();
  }

  closeModal(): void
  {
    this.isModalOpen = false;
    this.renderer.setStyle(document.body, 'overflow', 'auto');
  }

  closeAllMenus(): void
  {
    this.mobileMenuOpen = false;
    this.menuOpen = false;
    this.isDropdownOpen = false;
    this.renderer.setStyle(document.body, 'overflow', 'auto');
  }

  goDashboard(): void
  {
    // LocalStorage daxilindəki rolu yoxlayıb ağıllı yönləndirmə edirik
    const currentRole = localStorage.getItem('role');
    if (currentRole === '1')
    {
      this.router.navigate(['/homes']);
    } else
    {
      this.router.navigate(['/patient']);
    }
  }

  private clearSessionAndRedirect(): void
  {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    localStorage.removeItem('role');
    this.router.navigate(['/']);
  }
}
