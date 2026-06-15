import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { TicketsService } from '../../services/tickets.service';
import { Priority } from '../../enums/priority.enum';

@Component({
  selector: 'app-ticket-create-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './ticket-create-page.html',
  styleUrl: './ticket-create-page.scss'
})
export class TicketCreatePage {
  private readonly fb = inject(FormBuilder);
  private readonly ticketsService = inject(TicketsService);
  private readonly router = inject(Router);

  isSaving : boolean = false;
  errorMessage : string = '';

  priorities = [
    { value: Priority.Low, label: 'Baja' },
    { value: Priority.Medium, label: 'Media' },
    { value: Priority.High, label: 'Alta' },
    { value: Priority.Critical, label: 'Crítica' }
  ];

  form = this.fb.nonNullable.group({
    title: ['', [Validators.required, Validators.minLength(5), Validators.maxLength(120)]],
    description: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(2000)]],
    priority: [Priority.Medium, [Validators.required]]
  });

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving = true;
    this.errorMessage = '';

    this.ticketsService.createTicket(this.form.getRawValue()).subscribe({
      next: () => {
        this.router.navigate(['/']);
      },
      error: (error) => {
        this.errorMessage = error.message;
        this.isSaving = false;
      }
    });
  }
}