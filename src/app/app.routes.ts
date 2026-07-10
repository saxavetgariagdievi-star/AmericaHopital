import { Routes } from '@angular/router';
import { HomeComponent } from './components/home/home';
import { AppointmentComponent } from './components/appointment/appointment';
import { MedicalRecordComponent } from './components/medical-record/medical-record';
import { DepartmentComponent } from './components/department/department';
import { PaymentComponent } from './components/payment/payment';
import { DoctorListComponent } from './components/doctor-list/doctor-list';
import { DoctorDetailComponent } from './components/doctor-detail/doctor-detail';
import { LabResultComponent } from './components/lab-result/lab-result';
import { RegisterComponent } from './components/register/register';
import { LoginComponent } from './components/login/login';
import { AuthGuard } from './auth/auth-guard';
import { DiagnosisComponent } from './components/diagnosis/diagnosis';
import { VerifyComponent } from './components/verify/verify';
import { DashboardComponent } from './components/dashboard/dashboard';
import { PatientComponent } from './components/patient/patient';
import { verifyGuard } from './guards/verify.guard';
import { RoleGuard } from './auth/role-guard';
import { UserRole } from './models/user-role.enum';
import { ConsultationComponent } from './components/consultation/consultation';



export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'homes', component: HomeComponent },
  { path: 'doctors', component: DoctorListComponent },
  { path: 'departments', component: DepartmentComponent },
  { path: 'department/:id', component: DoctorListComponent },
  { path: 'doctor/:id', component: DoctorDetailComponent },
  { path: 'appointments', component: AppointmentComponent },
  { path: 'medicalRecords', component: MedicalRecordComponent },
  { path: 'diagnosis', component: DiagnosisComponent },
  { path: 'payments', component: PaymentComponent },
  { path: 'consultation', component: ConsultationComponent },
  { path: 'labresults', component: LabResultComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'dashboard', component: DashboardComponent, canActivate: [AuthGuard] },
  { path: 'login', component: LoginComponent },
  { path: 'verify', component: VerifyComponent },
  { path: 'patient', component: PatientComponent, canActivate: [AuthGuard, RoleGuard], data: { role: 3 } },
];

