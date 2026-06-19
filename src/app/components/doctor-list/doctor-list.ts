import { Component, HostListener, OnInit, Renderer2 } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { ToolService } from '../../core/environments/tool';
import { Doctor } from '../../models/doctor.interface';
import { Department } from '../../models/department.interface';

@Component({
  selector: 'app-doctor-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, RouterLinkActive],
  templateUrl: './doctor-list.html',
  styleUrls: ['./doctor-list.css']
})
export class DoctorListComponent implements OnInit
{

  doctors: Doctor[] = [];          // Ekranda gösterilen (filtlernmiş/aranmış) list
  allDoctors: Doctor[] = [];       // API'den gelen değişmeyen tam liste
  departments: Department[] = [];
  verifyingEmail = '';
  verifiedEmail: string = '';
  doctorLoadingId: string = '';
  menuOpen = false;
  searchText: string = '';
  loading: boolean = false;
  successMessage: string = '';
  errorMessage: string = '';

  selectedDepartmentId: number | null = null;
  isDropdownOpen: boolean = false;
  mobileMenuOpen = false;
  safeVideoUrl!: SafeResourceUrl;
  isModalOpen: boolean = false;

  constructor(
    private toolsService: ToolService,
    private router: Router,
    private sanitizer: DomSanitizer,
    private renderer: Renderer2
  ) { }

  ngOnInit(): void
  {
    this.getDoctors();
  }

  // ================= DOCTORS API FETCH =================
  getDoctors()
  {
    this.loading = true;

    // Sayfalama parametreleri olmadan doğrudan tüm doktorları çeken servis metodunu çağırıyoruz
    this.toolsService.getAllDoctors().subscribe({
      next: (res: any) =>
      {
        console.log("DOCTORS:", res);

        // Gelen yanıtın yapısına göre güvenli atama yapılıyor
        this.allDoctors = res?.data || (Array.isArray(res) ? res : []);
        this.doctors = [...this.allDoctors];

        this.loading = false;
      },
      error: (err: any) =>
      {
        console.error('Doctors error:', err);
        this.loading = false;
      }
    });
  }

  /* ================= MOBILE MENU ================= */
  toggleMobileMenu(): void
  {
    this.mobileMenuOpen = !this.mobileMenuOpen;

    this.renderer.setStyle(
      document.body,
      'overflow',
      this.mobileMenuOpen ? 'hidden' : 'auto'
    );
  }
  /* ================= DESKTOP MENU ================= */
  toggleMenu()
  {
    this.menuOpen = !this.menuOpen;
  }


  // ================= NAVIGATION =================
  goToDetail(id: number)
  {
    this.router.navigate(['/doctor', id]);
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

  // ================= SEARCH =================
  searchDoctors(keyword: string)
  {
    const value = keyword.toLowerCase().trim();

    if (!value)
    {
      this.doctors = [...this.allDoctors];
      return;
    }

    // Arama orijinal liste (allDoctors) üzerinden yapılarak doctors listesine aktarılır
    this.doctors = this.allDoctors.filter(doctor =>
      doctor.firstName?.toLowerCase().includes(value) ||
      doctor.lastName?.toLowerCase().includes(value) ||
      doctor.specialization?.toLowerCase().includes(value)
    );
  }

  // ================= MODAL =================
  openModal()
  {
    this.safeVideoUrl = this.sanitizer.bypassSecurityTrustResourceUrl(
      'https://www.youtube.com/embed/aLua0Wv2kSg?start=157'
    );
    this.isModalOpen = true;
    document.body.style.overflow = "hidden";
  }

  closeModal()
  {
    this.isModalOpen = false;
    document.body.style.overflow = "auto";
  }

  /* CLOSE ALL */
  closeAllMenus(): void
  {
    this.mobileMenuOpen = false;
    this.menuOpen = false;

    this.renderer.setStyle(
      document.body,
      'overflow',
      'auto'
    );
  }

  sendVerification(email: string): void
  {
    if (!email) return;

    this.doctorLoadingId = email;

    this.toolsService.sendDoctorVerification(email).subscribe({
      next: (res: any) =>
      {
        console.log('Verification sent:', res);

        // 👇 EMAIL BURADAN GƏLİR
        this.verifiedEmail = res?.data?.email;

        this.doctorLoadingId = '';
      },
      error: (err: any) =>
      {
        console.error('Verification error:', err);

        this.verifiedEmail = '';
        this.doctorLoadingId = '';
      }
    });
  }



}
