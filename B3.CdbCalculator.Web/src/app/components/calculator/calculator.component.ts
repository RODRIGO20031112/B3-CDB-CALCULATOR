import { Component, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CdbService, CdbResponse } from '../../services/cdb.service';

@Component({
  selector: 'app-calculator',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './calculator.component.html',
  styleUrls: ['./calculator.component.css'],
})
export class CalculatorComponent {
  cdbForm: FormGroup;
  result: CdbResponse | null = null;
  errorMessage: string = '';

  constructor(
    private readonly fb: FormBuilder,
    private readonly cdbService: CdbService,
    private readonly cdr: ChangeDetectorRef,
  ) {
    this.cdbForm = this.fb.group({
      initialValue: ['', [Validators.required, Validators.min(0.01)]],
      months: ['', [Validators.required, Validators.min(2)]],
    });
  }

  onSubmit() {
    if (this.cdbForm.invalid) {
      this.cdbForm.markAllAsTouched();
      return;
    }

    this.errorMessage = '';
    this.result = null;

    this.cdbService.calculateCdb(this.cdbForm.value).subscribe({
      next: (response) => {
        this.result = response;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.errorMessage = 'Erro ao realizar o cálculo. Verifique se a API está rodando.';
        this.cdr.detectChanges();
        console.error(err);
      },
    });
  }
}
