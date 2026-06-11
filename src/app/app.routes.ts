import { Routes } from '@angular/router';
import { HomeComponent } from './components/home/home';
import { AppointmentComponent } from './components/appointment/appointment';
import { MedicalRecordComponent } from './components/medical-record/medical-record';
import { DepartmentComponent } from './components/department/department';
import { PaymentComponent } from './components/payment/payment';
import { DoctorListComponent } from './components/doctor-list/doctor-list';
import { DoctorDetailComponent } from './components/doctor-detail/doctor-detail';
import { LabResultComponent } from './components/lab-result/lab-result';
import { HospitalManagementComponent } from './components/hospital-management/hospital-management';
import { RegisterComponent } from './components/register/register';
import { DashboardComponent } from './components/dashboard/dashboard';
import { LoginComponent } from './components/login/login';
import { AuthGuard } from './auth/auth-guard';


export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'homes', component: HomeComponent },
  { path: 'doctors', component: DoctorListComponent },
  { path: 'departments', component: DepartmentComponent },
  { path: 'department/:id', component: DoctorListComponent },
  { path: 'doctor/:id', component: DoctorDetailComponent },
  { path: 'appointments', component: AppointmentComponent },
  { path: 'medicalRecords', component: MedicalRecordComponent },
  { path: 'payments', component: PaymentComponent },
  { path: 'labresults', component: LabResultComponent },
  { path: 'hospitalMengment', component: HospitalManagementComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'dashboard', component: DashboardComponent, canActivate: [AuthGuard] },
  { path: 'login', component: LoginComponent }
];

