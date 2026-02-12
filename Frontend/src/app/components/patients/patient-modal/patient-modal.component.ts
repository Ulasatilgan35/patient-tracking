import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';

@Component({
  selector: 'app-patient-modal',
  templateUrl: './patient-modal.component.html',
  styleUrls: ['./patient-modal.component.css'],
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
})
export class PatientModalComponent implements OnChanges {
  @Input() isVisible = false;
  @Input() editedPatient: any = null;

  @Output() closeModal = new EventEmitter<void>();
  @Output() onPatientSaved = new EventEmitter<any>();

  isEditMode = false;

  patientForm = this.fb.group({
    id: [0],
    name: ['', Validators.required],
    surname: ['', Validators.required],
    birthdate: ['', Validators.required], 
  });

  constructor(private fb: FormBuilder) {}

  ngOnChanges(changes: SimpleChanges) {
    
    if (changes['editedPatient'] && changes['editedPatient'].currentValue) {
      this.isEditMode = true;
      const p = changes['editedPatient'].currentValue;

      this.patientForm.reset({
        id: p.id ?? 0,
        name: p.name ?? '',
        surname: p.surname ?? '',
        birthdate: this.toDateInputValue(p.birthdate),
      });
      return;
    }

    if (changes['isVisible'] && changes['isVisible'].currentValue === true && !this.editedPatient) {
      this.isEditMode = false;
      this.resetForm();
    }
  }

  savePatient() {
    if (this.patientForm.invalid) {
      this.patientForm.markAllAsTouched();
      return;
    }

    const value = this.patientForm.getRawValue();

    this.onPatientSaved.emit({
      id: value.id ?? 0,
      name: value.name ?? '',
      surname: value.surname ?? '',
      birthdate: value.birthdate ?? '',
    });

    this.resetForm();
  }

  resetForm() {
    this.patientForm.reset({
      id: 0,
      name: '',
      surname: '',
      birthdate: '',
    });
  }

  close() {
    this.closeModal.emit();
  }

  private toDateInputValue(dateLike: any): string {
    if (!dateLike) return '';
    const d = new Date(dateLike);
    if (Number.isNaN(d.getTime())) return '';
    const yyyy = d.getFullYear();
    const mm = String(d.getMonth() + 1).padStart(2, '0');
    const dd = String(d.getDate()).padStart(2, '0');
    return `${yyyy}-${mm}-${dd}`;
  }

  get f() {
    return this.patientForm.controls;
  }
}
