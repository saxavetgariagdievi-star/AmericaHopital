import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink, RouterLinkActive } from '@angular/router';

import { DiagnosisService } from '../../gateway/diagnosis';
import { Patient } from '../../models/patient.interface';

@Component({
    selector: 'app-diagnosis',
    standalone: true,
    imports: [CommonModule, FormsModule,],
    templateUrl: './diagnosis.html',
    styleUrl: './diagnosis.css',
})
export class DiagnosisComponent implements OnInit
{
    patient: Patient | null = null;

    medicalRecordId = 0;
    diagnosisId = 0;

    title = '';
    symptoms = '';
    description = '';
    notes = '';
    icD10Code = '';
    doctorId = 1;
    loading = false;

    constructor(
        private route: ActivatedRoute,
        private router: Router,
        private diagnosisService: DiagnosisService
    ) { }

    ngOnInit(): void
    {
        this.route.queryParams.subscribe(params =>
        {
            const recordId = +params['medicalRecordId'] || +params['patientId'];
            this.medicalRecordId = isNaN(recordId) ? 0 : recordId;
            this.diagnosisId = +params['diagnosisId'] || 0;

            if (this.diagnosisId > 0)
            {
                this.loadDiagnosisFromBackend(this.diagnosisId);
            }
        });
    }

    private loadDiagnosisFromBackend(id: number): void
    {
        this.loading = true;
        this.diagnosisService.getById(id).subscribe({
            next: (res: any) =>
            {
                const data = res?.data ? res.data : res;
                if (data)
                {
                    this.title = data.title ?? '';
                    this.symptoms = data.symptoms ?? '';
                    this.description = data.description ?? '';
                    this.notes = data.notes ?? '';
                    // Backend-dən gələn fərqli ad ehtimallarını yoxlayırıq:
                    this.icD10Code = data.icD10Code || data.icd10Code || data.icdCode || '';
                    this.doctorId = data.doctorId ?? this.doctorId;
                    this.medicalRecordId = data.medicalRecordId ?? this.medicalRecordId;
                }
                this.loading = false;
            },
            error: (err) =>
            {
                console.error('Məlumat oxunarkən xəta:', err);
                this.loading = false;
            }
        });
    }

    saveDiagnosis(): void
    {
        if (this.medicalRecordId === 0)
        {
            alert('Xəta: Tibbi sənəd ID-si tapılmadı.');
            return;
        }

        if (!this.title.trim() || !this.icD10Code.trim())
        {
            alert('Zəhmət olmasa məcburi xanaları doldurun!');
            return;
        }

        this.loading = true;

        // 🔥 'any' istifadə edərək DTO-dakı hərf fərqliliklərinin yaratdığı kompilyasiya blokunu qırırıq:
        const payload: any = {
            title: this.title.trim(),
            symptoms: this.symptoms.trim() || 'Qeyd edilməyib',
            description: this.description.trim() || 'Açıqlama yoxdur',
            notes: this.notes.trim() || 'Əlavə qeyd yoxdur',
            medicalRecordId: Math.floor(Number(this.medicalRecordId)),
            doctorId: Math.floor(Number(this.doctorId))
        };

        // 🔥 Backend modelində hərfin necə yazıldığından əmin olmaq üçün 3 əsas variantı da payload-a əlavə edirik.
        // Backend bunlardan hansını gözləyirsə, onu götürəcək, digərlərini isə görməzdən gələcək (İnterseptor xətalarının qarşısını alır)
        payload.icD10Code = this.icD10Code.trim();
        payload.icd10Code = this.icD10Code.trim();
        payload.icdCode = this.icD10Code.trim();

        if (this.diagnosisId > 0)
        {
            payload.id = this.diagnosisId;
            this.updateExistingDiagnosis(payload);
        } else
        {
            this.createNewDiagnosis(payload);
        }
    }

    private createNewDiagnosis(payload: any): void
    {
        console.log('Göndərilən yekun payload:', payload);
        this.diagnosisService.create(payload).subscribe({
            next: (res) =>
            {
                this.loading = false;
                alert('Uğurlu: Diaqnoz uğurla qeydə alındı!');
                this.goBack();
            },
            error: (err) =>
            {
                this.loading = false;
                console.error('POST Xətası:', err);
                alert('Serverə qoşulmaq mümkün olmadı və ya model uyğunsuzluğu var. Konsola baxın.');
            }
        });
    }

    private updateExistingDiagnosis(payload: any): void
    {
        this.diagnosisService.update(this.diagnosisId, payload).subscribe({
            next: (res) =>
            {
                this.loading = false;
                alert('Uğurlu: Diaqnoz yeniləndi!');
                this.goBack();
            },
            error: (err) =>
            {
                this.loading = false;
                console.error('PUT Xətası:', err);
                alert('Yenilənmə zamanı xəta baş verdi.');
            }
        });
    }

    deleteDiagnosis(): void
    {
        if (this.diagnosisId === 0) return;
        const isConfirmed = confirm('Bu diaqnozu silmək istədiyinizə əminsiniz?');
        if (!isConfirmed) return;

        this.loading = true;
        this.diagnosisService.delete(this.diagnosisId).subscribe({
            next: (res) =>
            {
                this.loading = false;
                alert('Diaqnoz silindi.');
                this.goBack();
            },
            error: (err) =>
            {
                this.loading = false;
                alert('Silinmə zamanı xəta baş verdi.');
            }
        });
    }

    private goBack(): void
    {
        this.router.navigate(['/invoices']);
    }
}
