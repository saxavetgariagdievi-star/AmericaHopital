import { Component, OnInit, Renderer2 } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink, RouterLinkActive } from '@angular/router';
import { DepartmentService } from '../../gateway/department';
import { Department } from '../../models/department.interface';
import { Doctor } from '../../models/doctor.interface';
import { trigger, transition, style, animate } from '@angular/animations';
import { ToolService } from '../../core/environments/tool';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-department',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, RouterLinkActive],
  templateUrl: './department.html',
  styleUrls: ['./department.css'],
  animations: [
    trigger('hospitalFade', [
      transition(':enter', [
        style({ opacity: 0, transform: 'translateY(30px)' }),
        animate('800ms ease-out', style({ opacity: 1, transform: 'translateY(0)' }))
      ])
    ])
  ],
})
export class DepartmentComponent implements OnInit {

  departments: Department[] = [];    // Sol menyu üçün şöbələr siyahısı
  allDoctors: Doctor[] = [];         // Bazadan gələn dəyişməz tam siyahı
  filteredDoctors: Doctor[] = [];    // Ekranda render olunan (filtrlənmiş) siyahı
  menuOpen:boolean = false;
  loading = false;
  mobileMenuOpen: boolean = false;
  isModalOpen: boolean = false;
  selectedDepartmentId: number | null = null;

  constructor(
    private departmentService: DepartmentService,
    private toolService: ToolService,
    private renderer: Renderer2,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.getDepartments();
    this.getDoctors();
  }

  // ŞÖBƏLƏRİ AYRI GƏTİRİR
  getDepartments() {
    this.departmentService.getAll().subscribe({
      next: (res) => this.departments = res.data,
      error: (err) => console.log('Departments error:', err)
    });
  }

  // HƏKİMLƏRİ AYRI GƏTİRİR
 // HƏKİMLƏRİ AYRI GƏTİRİR
getDoctors() {

  this.loading = true;

  this.toolService.getAllDoctors().subscribe({

    next: (res: any) => {

      console.log("DOCTORS:", res);

      this.allDoctors = res?.data || [];
      this.filteredDoctors = [...this.allDoctors];

      this.loading = false;

      // Əgər URL-dən ID gəlirsə, avtomatik filtr et
      this.checkRouteParams();
    },

    error: (err: any) => {

      console.log('Doctors error:', err);

      this.loading = false;
    }

  });
}

  private checkRouteParams() {
    this.route.params.subscribe(params => {
      const id = Number(params['id']);
      if (!isNaN(id) && id !== 0) {
        this.filterByDepartment(id);
      }
    });
  }

  // FİLTR METODU
  filterByDepartment(id: number) {
    this.selectedDepartmentId = id;
    // Orijinal siyahıdan (allDoctors) filtr edib filteredDoctors-a yazırıq
    this.filteredDoctors = this.allDoctors.filter(d => d.departmentId === id);
  }

  // SIFIRLAMA (All Doctors)
  reset() {
    this.selectedDepartmentId = null;
    this.filteredDoctors = this.allDoctors;
  }

  /* ================= DESKTOP MENU ================= */
  
  showAllAndScroll(element: HTMLElement) {
    // 1. Öncə bütün filtrləri təmizləyirik
    this.reset();
    
    // 2. Səhifəni həkimlər bölməsinə rəvan sürüşdürürük
    setTimeout(() => {
      element.scrollIntoView({ 
        behavior: 'smooth', 
        block: 'start' 
      });
    }, 100); // Kiçik gecikmə Angular-ın DOM-u yeniləməsinə kömək edir
  }

    // ================= MODAL =================
  openModal() {

    this.isModalOpen = true;
    document.body.style.overflow = "hidden";
  }

  toggleMobileMenu(): void {
  this.mobileMenuOpen = !this.mobileMenuOpen;
}

/* DROPDOWN */
toggleMenu(): void {
  this.menuOpen = !this.menuOpen;
}

/* CLOSE ALL */
closeAllMenus(): void {
  this.mobileMenuOpen = false;
  this.menuOpen = false;
}
}
  
