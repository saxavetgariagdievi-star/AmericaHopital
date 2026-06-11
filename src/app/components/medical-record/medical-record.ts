import { CommonModule } from '@angular/common';
import { Component, OnInit, Renderer2 } from '@angular/core';
import { MedicalRecord } from '../../models/MedicalRecord';
import { MedicalRecordService } from '../../gateway/medical-record';
import { RouterLink } from "@angular/router";

@Component({
  selector: 'app-medical-record',
  imports: [CommonModule, RouterLink],
  templateUrl: './medical-record.html',
  styleUrl: './medical-record.css',
})
export class MedicalRecordComponent implements OnInit
{
  records: MedicalRecord[] = [];
  menuOpen = false;
  mobileMenuOpen = false;
  allRecords: MedicalRecord[] = [];
  constructor(private medicalService: MedicalRecordService,
    private renderer: Renderer2
  ) { }

  ngOnInit(): void
  {
    this.medicalService.getAll().subscribe(res =>
    {
      this.records = res.data;
      this.allRecords = res.data;
    });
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

  toggleMenu()
  {
    this.menuOpen = !this.menuOpen;
  }

  /* ================= CLOSE ALL ================= */
  closeAllMenus()
  {
    this.menuOpen = false;
    this.mobileMenuOpen = false;
    this.renderer.setStyle(document.body, 'overflow', 'auto');
  }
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
}
