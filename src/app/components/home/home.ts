import { Component, CUSTOM_ELEMENTS_SCHEMA, AfterViewInit, Renderer2, OnInit, HostListener } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { trigger, transition, style, animate } from '@angular/animations';
import { FormsModule } from '@angular/forms';
import { Hospital } from '../../models/hospital.model';
import { HospitalService } from '../../gateway/hospital';


@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, RouterLinkActive],
  templateUrl: './home.html',
  styleUrls: ['./home.css'],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
  animations: [
    trigger('fadeModal', [
      transition(':enter', [
        style({ opacity: 0 }),
        animate('250ms ease-out', style({ opacity: 1 }))
      ]),
      transition(':leave', [
        animate('200ms ease-in', style({ opacity: 0 }))
      ])
    ])
  ]
})
export class HomeComponent implements AfterViewInit, OnInit
{
  isModalOpen = false;
  //============ video =============//
  safeVideoUrl!: SafeResourceUrl;

  //========== hospital============= //
  hospitals: Hospital[] = [];
  isLoading = false;
  //=================Menu==============//
  mobileMenuOpen = false;
  //===================================
  //============= Menu Open =====================//
  menuOpen = false;
  //=======================================

  // ============= Scroll =================//
  showScrollBtn = false;
  //====================== host ======================//

  constructor(private sanitizer: DomSanitizer,
    private renderer: Renderer2,
    private hospitalService: HospitalService
  ) { }

  ngOnInit(): void
  {
    this.loadHospitals();
  }


  ngAfterViewInit(): void
  {
    // Swiper element hazırdır
    console.log('Swiper ready');
  }

  onSlideChange(event: any)
  {
    console.log('slide changed', event?.detail);
  }

  onProgress(event: any)
  {
    console.log('progress', event?.detail);
  }

  openModal()
  {
    this.safeVideoUrl = this.sanitizer.bypassSecurityTrustResourceUrl(
      'https://www.youtube.com/embed/LtQXdbrsCnM'
    );
    this.isModalOpen = true;
    document.body.style.overflow = "hidden";
  }
  closeModal()
  {
    this.isModalOpen = false;
    document.body.style.overflow = "auto";
  }
  /* ================= DESKTOP MENU ================= */
  toggleMenu(): void
  {

    if (!this.mobileMenuOpen && window.innerWidth <= 992)
    {
      this.mobileMenuOpen = true;
    }

    this.menuOpen = !this.menuOpen;
  }

  /* ================= MOBILE MENU ================= */
  toggleMobileMenu(): void
  {

    this.mobileMenuOpen = !this.mobileMenuOpen;

    /* dropdown close */
    this.menuOpen = false;

    /* body scroll lock */
    if (this.mobileMenuOpen)
    {

      this.renderer.addClass(document.body, 'menu-open');

    } else
    {

      this.renderer.removeClass(document.body, 'menu-open');
    }
  }

  /* ================= CLOSE ALL ================= */
  closeAllMenus()
  {
    this.menuOpen = false;
    this.mobileMenuOpen = false;
    this.renderer.setStyle(document.body, 'overflow', 'auto');
  }

  /* ==================== Hospital ====================*/
  loadHospitals(): void
  {
    this.isLoading = true;

    this.hospitalService.getAll().subscribe({
      next: (response) =>
      {
        if (response.status)
        {
          this.hospitals = response.data ?? [];
        }
        this.isLoading = false;
      },
      error: (err) =>
      {
        console.log('Error loading hospitals:', err);
        this.isLoading = false;
      }
    });
  }

  /*=============== host =======================*/
  @HostListener('window:scroll', [])
  onWindowScroll()
  {
    this.showScrollBtn = window.scrollY > 300;
  }
  ScrollToTop()
  {
    window.scrollTo({
      top: 0,
      behavior: "smooth"
    });
  }
}

