import { CommonModule } from '@angular/common';
import { Component, HostListener, OnInit, Renderer2 } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute, RouterLinkActive, RouterLink } from '@angular/router';

import { MedicalRecordService } from '../../gateway/medical-record';
import { MedicalRecord } from '../../models/MedicalRecord';
import { DomSanitizer } from '@angular/platform-browser';

@Component({
  selector: 'app-medical-record',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLinkActive, RouterLink],
  templateUrl: './medical-record.html',
  styleUrl: './medical-record.css',
})
export class MedicalRecordComponent implements OnInit
{
  menuOpen = false;
  mobileMenuOpen = false;
  isDropdownOpen: boolean = false;
  isModalOpen: boolean = false;
  records: MedicalRecord[] = [];
  allRecords: MedicalRecord[] = [];
  // URL-dən oxunacaq cari tibbi sənədin ID-si (Məs: ?id=5)
  medicalRecordId: number | null = null;

  notes = '';
  diagnosis = '';
  symptoms = '';
  imageUrl = '';

  // İlkin olaraq null başlayır, input daxilində əllə yazılacaq
  patientId: number | null = null;
  doctorId: number | null = null;

  loading = false;

  constructor(
    private router: Router,
    private route: ActivatedRoute,
    private sanitizer: DomSanitizer,
    private renderer: Renderer2,

    private medicalRecordService: MedicalRecordService
  ) { }

  ngOnInit(): void
  {
    // URL-də 'id' parametri varsa, mövcud qeydi backend-dən yükləyirik
    this.route.queryParams.subscribe(params =>
    {
      if (params['id'])
      {
        this.medicalRecordId = +params['id'];
        this.loadRecordFromBackend(this.medicalRecordId);
      }
    });
  }

  // ================= GET DATA FROM API =================
  private loadRecordFromBackend(id: number): void
  {
    this.loading = true;
    this.medicalRecordService.getById(id).subscribe({
      next: (res: any) =>
      {
        if (res && res.status && Array.isArray(res.data) && res.data.length > 0)
        {
          const record = res.data[0];

          this.notes = record.notes ?? '';
          this.diagnosis = record.diagnosis ?? '';
          this.symptoms = record.symptoms ?? '';
          this.imageUrl = record.imageUrl ?? '';

          this.patientId = record.patientId !== undefined ? record.patientId : null;
          this.doctorId = record.doctorId !== undefined ? record.doctorId : null;
        }
        this.loading = false;
      },
      error: (err) =>
      {
        console.error('Backend-dən məlumat oxunarkən xəta:', err);
        this.loading = false;
      }
    });
  }

  // ================= SAVE (POST / PUT) =================
  saveAll(): void
  {
    if (this.patientId === null || this.doctorId === null)
    {
      alert('Zəhmət olmasa Patient ID və Doctor ID xanalarını mütləq rəqəmlə doldurun!');
      return;
    }

    this.loading = true;

    // Göndəriləcək data obyekti
    const payload = {
      id: this.medicalRecordId ?? 0,
      notes: this.notes,
      diagnosis: this.diagnosis,
      symptoms: this.symptoms,
      imageUrl: this.imageUrl,
      visitDate: new Date().toISOString(),
      patientId: Number(this.patientId),
      doctorId: Number(this.doctorId)
    } as MedicalRecord;

    // 🔥 Əgər medicalRecordId varsa PUT (Update), yoxdursa POST (Create) icra olunur
    if (this.medicalRecordId)
    {
      this.updateExistingRecord(payload);
    } else
    {
      this.createNewRecord(payload);
    }
  }

  // 🔥 YENİ: Mövcud sənədi yeniləmək üçün PUT sorğusu
  // ================= UPDATE EXISTING RECORD =================
  private updateExistingRecord(payload: MedicalRecord): void
  {
    // 🔥 Mühüm Təhlükəsizlik Yoxlaması: id-nin mütləq nömrə olduğundan əmin oluruq
    const id = this.medicalRecordId ?? payload.id;

    if (!id || id === 0)
    {
      alert('Xəta: Yenilənəcək sənədin ID-si tapılmadı!');
      this.loading = false;
      return;
    }

    // Servisiniz artıq 2 arqumenti (id və payload) xətasız qəbul edəcək
    this.medicalRecordService.update(id, payload).subscribe({
      next: (res) =>
      {
        this.loading = false;
        alert('Uğurlu: Tibbi sənəd məlumatları uğurla yeniləndi!');
        this.redirectToDashboard();
      },
      error: (err) =>
      {
        console.error('Backend-də yenilənmə zamanı xəta:', err);
        this.loading = false;
        alert('Xəta: Məlumatlar yenilənə bilmədi.');
      }
    });
  }

  // Yeni sənəd yaratmaq üçün POST sorğusu
  private createNewRecord(payload: MedicalRecord): void
  {
    this.medicalRecordService.create(payload).subscribe({
      next: (res) =>
      {
        this.loading = false;
        alert('Uğurlu: Yeni tibbi sənəd bazaya uğurla əlavə olundu!');
        this.redirectToDashboard();
      },
      error: (err) =>
      {
        console.error('Backend-ə yazıla bilmədi:', err);
        this.loading = false;
        alert('Backend xətası! Patient və ya Doctor ID-nin bazada mövcud olduğundan əmin olun.');
      }
    });
  }

  // ================= DELETE (API DELETE) =================
  deleteRecord(): void
  {
    const isConfirmed = confirm('Bu tibbi sənədi verilənlər bazasından birdəfəlik silməyə əminsiniz?');
    if (!isConfirmed) return;

    if (this.medicalRecordId)
    {
      this.loading = true;

      // 🔥 Servis üzərindən DELETE sorğusu göndərilir
      this.medicalRecordService.delete(this.medicalRecordId).subscribe({
        next: (res) =>
        {
          this.loading = false;
          alert('Sənəd backend bazasından uğurla silindi.');
          this.redirectToDashboard();
        },
        error: (err) =>
        {
          console.error('Silinmə zamanı xəta baş verdi:', err);
          this.loading = false;
          alert('Xəta: Sənəd bazadan silinə bilmədi.');
        }
      });
    } else
    {
      this.clearForm();
      alert('Sənəd hələ bazaya yazılmayıb, form sıfırlandı.');
    }
  }

  // Səhifə yönləndirməsini təkrar yazmamaq üçün köməkçi metod
  private redirectToDashboard(): void
  {
    this.router.navigate(['/diagnosis'], {
      queryParams: { patientId: this.patientId }
    });
  }

  private clearForm(): void
  {
    this.notes = '';
    this.diagnosis = '';
    this.symptoms = '';
    this.imageUrl = '';
    this.patientId = null;
    this.doctorId = null;
  }

  // ================= UI Menus =================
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

  search(keyword: string)
  {
    const value = keyword.toLowerCase().trim();

    // boşdursa hamısını göstər
    if (!value)
    {
      this.records = this.allRecords;
      return;
    }

    // frontend filter (instant search)
    this.records = this.allRecords.filter(record =>
      record.patientName?.toLowerCase().includes(value) ||
      record.diagnosis?.toLowerCase().includes(value) ||
      record.symptoms?.toLowerCase().includes(value)
    );
  }
}
