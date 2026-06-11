import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Doctor } from '../../models/doctor.interface';
import { ToolService } from '../../core/environments/tool';

@Component({
  selector: 'app-doctor-detail',
  imports: [CommonModule, FormsModule],
  templateUrl: './doctor-detail.html',
  styleUrls: ['./doctor-detail.css'],
})
export class DoctorDetailComponent implements OnInit
{
  doctor: Doctor | null = null;
  constructor(private route: ActivatedRoute, 
    private toolsService: ToolService,
    private router: Router
  ) { }
  ngOnInit(): void
  {
}
  
}
