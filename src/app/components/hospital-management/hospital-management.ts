import { CommonModule } from '@angular/common';
import { Component, HostListener, OnInit, Renderer2 } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Room } from '../../models/room.interface';
import { ToolService } from '../../core/environments/tool';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-hospital-management',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, RouterLinkActive],
  templateUrl: './hospital-management.html',
  styleUrl: './hospital-management.css',
})
export class HospitalManagementComponent implements OnInit
{

  // ================== DATA ==================
  rooms: Room[] = [];
  loading = false;

  // ================== MENU STATES ==================
  mobileMenuOpen: boolean = false;
  menuOpen: boolean = false;
  isModalOpen: boolean = false;

  constructor(
    private toolsService: ToolService,
    private renderer: Renderer2
  ) { }

  // ================== INIT ==================
  ngOnInit(): void
  {
    this.getRooms();
  }

  // ================== ROOM STATUS MAP ==================
  roomStatusMap: any = {
    1: 'Available',
    2: 'Full',
    3: 'Under Maintenance',
    4: 'Cleaning',
    5: 'Closed',
    6: 'Occupied'
  };

  // ================== API CALL ==================
  getRooms(): void
  {
    this.loading = true;

    this.toolsService.getAllRoom().subscribe({
      next: (res: any) =>
      {
        console.log("API RESPONSE:", res);
        this.rooms = res.data || [];
        this.loading = false;
      },
      error: (err: any) =>
      {
        console.log("ERROR:", err.error || err);
        this.loading = false;
      }
    });
  }

  // ================== HELPERS ==================
  getRoomBeds(room: any)
  {
    return room.beds || [];
  }

  getStatusClass(status: number): string
  {
    switch (status)
    {
      case 1: return 'available';
      case 2: return 'full';
      case 3: return 'maintenance';
      case 4: return 'cleaning';
      case 5: return 'closed';
      case 6: return 'occupied';
      default: return '';
    }
  }

  // ================== MENU ACTIONS ==================

  // BURGER MENU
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

  // ================== ESC KEY ==================
  @HostListener('document:keydown.escape')
  onEscape(): void
  {
    this.closeAllMenus();
  }

  // ================== CLICK OUTSIDE ==================
  @HostListener('document:click', ['$event'])
  onDocumentClick(event: Event): void
  {

    const target = event.target as HTMLElement;

    const clickedInside =
      target.closest('.dropdown') ||
      target.closest('.burger') ||
      target.closest('.navbar');

    if (!clickedInside)
    {
      this.closeAllMenus();
    }
  }
}
