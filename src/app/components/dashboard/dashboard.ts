import { Component, HostListener, OnInit, Renderer2 } from '@angular/core';
import { AuthService } from '../../gateway/auth';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { DomSanitizer } from '@angular/platform-browser';

@Component({
    selector: 'app-dashboard',
    standalone: true,
    imports: [CommonModule, FormsModule, RouterLink, RouterLinkActive],
    styleUrls: ['./dashboard.css'],
    templateUrl: './dashboard.html'
})
export class DashboardComponent implements OnInit
{

    user: any;

    isDropdownOpen: boolean = false;
    mobileMenuOpen = false;
    menuOpen = false;
    isModalOpen: boolean = false;

    constructor(
        private authService: AuthService,
        private router: Router,
        private sanitizer: DomSanitizer,
        private renderer: Renderer2
    ) { }

    ngOnInit(): void
    {

        // 🔥 1. TOKEN CHECK (CRITICAL)
        const token = this.authService.getToken();

        if (!token)
        {
            console.log('NO TOKEN → redirect login');
            this.router.navigate(['/']);
            return;
        }

        // 🔥 2. GET USER
        this.authService.getMe().subscribe({

            next: (res: any) =>
            {
                console.log('USER:', res);
                this.user = res.data;
            },

            error: (err) =>
            {

                console.log('ERROR:', err);

                // 🔥 3. AUTO LOGOUT ON 401
                if (err.status === 401)
                {
                    console.log('TOKEN INVALID → LOGOUT');

                    this.authService.logout();

                    this.router.navigate(['/']);
                }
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
    toggleMenu(): void
    {
        this.menuOpen = !this.menuOpen;
    }

    /* ================= DROPDOWN ================= */
    toggleDropdown(event: Event): void
    {
        event.stopPropagation();
        this.isDropdownOpen = !this.isDropdownOpen;
    }

    @HostListener('document:click', ['$event'])
    onDocumentClick(event: Event): void
    {
        const target = event.target as HTMLElement;

        if (!target.closest('.dropdown'))
        {
            this.isDropdownOpen = false;
            this.menuOpen = false;
        }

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
    }

    closeModal(): void
    {
        this.isModalOpen = false;
        document.body.style.overflow = 'auto';
    }

    closeAllMenus(): void
    {
        this.mobileMenuOpen = false;
        this.menuOpen = false;

        this.renderer.setStyle(document.body, 'overflow', 'auto');
    }

    goDashboard(): void
    {
        this.router.navigate(['/homes']);
    }
}

