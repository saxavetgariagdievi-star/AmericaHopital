import { Component, HostListener, Renderer2 } from '@angular/core';
import { ToolService } from '../../core/environments/tool';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-lab-result',
  templateUrl: './lab-result.html',
  imports:[CommonModule, FormsModule, RouterLink, RouterLinkActive],
  styleUrls: ['./lab-result.css']
})
export class LabResultComponent {

  results: any[] = [];   // 🔥 MUST BE ARRAY
  activeTestId: number = 1;
  mobileMenuOpen = false;
  menuOpen = false;
  isDropdownOpen: boolean = false;
  constructor(private service: ToolService,
    private renderer:Renderer2
  ) {
    this.loadResults();
  }

  loadResults() {
    this.service.getLabResultByTestId(this.activeTestId).subscribe({
      next: (data: any) => {

        console.log('API RESPONSE:', data);

        // 🔥 SAFE NORMALIZATION (fix all API types)
        if (Array.isArray(data)) {
          this.results = data;
        }
        else if (Array.isArray(data?.data)) {
          this.results = data.data;
        }
        else {
          this.results = data ? [data] : [];
        }

      },
      error: (err) => {
        console.log('ERROR:', err);
        this.results = [];
      }
    });
  }

  changeTest(id: number) {
    this.activeTestId = id;
    this.loadResults();
  }

    // ================= DROPDOWN =================
  toggleDropdown(event: Event): void {
    event.stopPropagation();
    this.isDropdownOpen = !this.isDropdownOpen;
  }

  @HostListener('document:click', ['$event'])
  closeDropdown(event: Event): void {
    const target = event.target as HTMLElement;
    if (!target.closest('.dropdown')) {
      this.isDropdownOpen = false;
    }
  }

  toogleMenu()
  {
    this.menuOpen = !this.menuOpen;
  }
   closeAllMenus() {
    this.menuOpen = false;
    this.mobileMenuOpen = false;
    this.renderer.setStyle(document.body, 'overflow', 'auto');
  }
}
