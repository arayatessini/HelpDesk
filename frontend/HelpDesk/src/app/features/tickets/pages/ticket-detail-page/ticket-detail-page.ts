import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { TicketsService } from '../../services/tickets.service';
import { Ticket } from '../../models/ticket.model';
import { Comment } from '../../models/comment.model';
import { Priority } from '../../enums/priority.enum';
import { TicketStatus } from '../../enums/ticket-status.enum';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

@Component({
  selector: 'app-ticket-detail-page',
  standalone: true,
  imports: [CommonModule, RouterLink, ReactiveFormsModule],
  templateUrl: './ticket-detail-page.html',
  styleUrl: './ticket-detail-page.scss'
})
export class TicketDetailPage implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly ticketsService = inject(TicketsService);
  private readonly fb = inject(FormBuilder);

  ticket?: Ticket;
  comments: Comment[] = [];

  isSavingComment : boolean = false;
  isUpdatingStatus : boolean = false;
  isLoading : boolean = false;

  errorMessage : string = '';

  commentForm = this.fb.nonNullable.group({
    text: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(1000)]]
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');

    if (!id) {
      this.errorMessage = 'No se encontró el identificador del ticket.';
      return;
    }

    this.loadDetail(id);
  }

  private loadDetail(id: string): void {
    this.isLoading = true;

    this.ticketsService.getTicketById(id).subscribe({
      next: ticket => {
        this.ticket = ticket;
        this.loadComments(id);
      },
      error: (error) => {
        this.errorMessage = error.message;
        this.isLoading = false;
      }
    });
  }

  private loadComments(ticketId: string): void {
    this.ticketsService.getComments(ticketId).subscribe({
      next: comments => {
        this.comments = comments;
        this.isLoading = false;
      },
      error: (error) => {
        this.errorMessage = error.message;
        this.isLoading = false;
      }
    });
  }

  addComment(): void {
    
    if (this.commentForm.invalid || !this.ticket) {
      this.commentForm.markAllAsTouched();
      return;
    }

    this.isSavingComment = true;

    this.ticketsService.addComment(this.ticket.id, this.commentForm.getRawValue()).subscribe({
      next: () => {
        this.commentForm.reset({text: ''});
        this.loadComments(this.ticket!.id);
        this.isSavingComment = false;
      },
      error: (error) => {
        this.errorMessage = error.message;
        this.isSavingComment = false;
      }
    });
  }

  changeStatus(): void {
    if (!this.ticket) {
      return;
    }

    const nextStatus = this.ticket.status + 1;
    this.isUpdatingStatus = true;

    this.ticketsService.updateStatus(this.ticket.id, { status: nextStatus }).subscribe({
      next: () => {
        this.ticket!.status = nextStatus;
        this.isUpdatingStatus = false;
      },
      error: (error) => {
        this.errorMessage = error.message;
        this.isUpdatingStatus = false;
      }
    });
  }


  getPriorityLabel(priority: Priority): string {
    switch (priority) {
      case Priority.Low: return 'Baja';
      case Priority.Medium: return 'Media';
      case Priority.High: return 'Alta';
      case Priority.Critical: return 'Crítica';
      default: return 'Sin prioridad';
    }
  }

  getStatusLabel(status: TicketStatus): string {
    switch (status) {
      case TicketStatus.Open: return 'Abierto';
      case TicketStatus.InProgress: return 'En progreso';
      case TicketStatus.Resolved: return 'Resuelto';
      case TicketStatus.Closed: return 'Cerrado';
      default: return 'Sin estado';
    }
  }

  // Visualización de estados y prioridades
  getPriorityBadgeClass(priority: Priority): string {
    switch (priority) {
      case Priority.Low:
        return 'bg-secondary';

      case Priority.Medium:
        return 'bg-primary';

      case Priority.High:
        return 'bg-warning text-dark';

      case Priority.Critical:
        return 'bg-danger';

      default:
        return 'bg-secondary';
    }
  }

  getStatusBadgeClass(status: TicketStatus): string {
    switch (status) {
      case TicketStatus.Open:
        return 'bg-primary';

      case TicketStatus.InProgress:
        return 'bg-warning text-dark';

      case TicketStatus.Resolved:
        return 'bg-success';

      case TicketStatus.Closed:
        return 'bg-secondary';

      default:
        return 'bg-secondary';
    }
  }
}