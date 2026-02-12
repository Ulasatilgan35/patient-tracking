import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';

@Component({
  selector: 'app-diagnosis-modal',
  templateUrl: './diagnosis-modal.component.html',
  styleUrls: ['./diagnosis-modal.component.css'],
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
})
export class DiagnosisModalComponent {
  @Input() isVisible = false;

  @Output() closeModal = new EventEmitter<void>();
  @Output() onDiagnosisSaved = new EventEmitter<any>();

  
  diagnosisForm = this.fb.group({
    diagnosisDate: ['', Validators.required],        
    complaintOfPatient: ['', Validators.required],
    diagnosisOfDoctor: ['', Validators.required],
    doctorRemarks: ['', Validators.required],
  });

  constructor(private fb: FormBuilder) {}

  saveDiagnosis() {
    if (this.diagnosisForm.invalid) {
      this.diagnosisForm.markAllAsTouched();
      return;
    }

    const value = this.diagnosisForm.getRawValue();

    
    this.onDiagnosisSaved.emit({
      diagnosisDate: value.diagnosisDate ?? '',
      complaintOfPatient: value.complaintOfPatient ?? '',
      diagnosisOfDoctor: value.diagnosisOfDoctor ?? '',
      doctorRemarks: value.doctorRemarks ?? '',
    });

    this.resetForm();
  }

  resetForm() {
    this.diagnosisForm.reset({
      diagnosisDate: '',
      complaintOfPatient: '',
      diagnosisOfDoctor: '',
      doctorRemarks: '',
    });
  }

  close() {
    this.closeModal.emit();
  }

  
  get f() {
    return this.diagnosisForm.controls;
  }
}
