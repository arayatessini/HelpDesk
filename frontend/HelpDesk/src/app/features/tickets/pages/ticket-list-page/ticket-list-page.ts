import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Ticket } from '../../models/ticket.model';
import { TicketsService } from '../../services/tickets.service';
import { Priority } from '../../enums/priority.enum';
import { TicketStatus } from '../../enums/ticket-status.enum';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-ticket-list-page',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './ticket-list-page.html',
  styleUrl: './ticket-list-page.scss'
})
export class TicketListPage implements OnInit {

  private readonly ticketsService = inject(TicketsService);

  tickets: Ticket[] = [];
  isLoading : boolean = false;
  errorMessage : string = '';

  // Filtros
  selectedStatus : string = '';
  selectedPriority : string = '';
  searchText : string = '';

  // Paginación
  currentPage : number = 1;
  pageSize : number = 5;

  ngOnInit(): void {
    this.loadTickets();
  }

  private loadTickets(): void {
    this.isLoading = true;
    this.errorMessage = '';

    const status = this.selectedStatus ? Number(this.selectedStatus) : undefined;
    const priority = this.selectedPriority ? Number(this.selectedPriority) : undefined;
    const search = this.searchText.trim() || undefined;

    this.ticketsService.getTickets(this.currentPage, this.pageSize, status, priority, search).subscribe({
        next: tickets => {
          this.tickets = tickets;
          this.isLoading = false;
          },
        error: error => {
          this.errorMessage = error.message;
          this.isLoading = false;
        }
      });
  }

  applyFilters(): void {
    this.currentPage = 1;  // Reiniciar a la primera página al aplicar filtros
    this.loadTickets();
  }

  nextPage(): void {
    if (this.tickets.length === this.pageSize) {
      this.currentPage++;
      this.loadTickets();
    }
  }

  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
      this.loadTickets();
    }
  }

  onPageSizeChange(): void {
    this.currentPage = 1;
    this.loadTickets();
  }

  getPriorityLabel(priority: Priority): string {
    switch (priority) {
      case Priority.Low:
        return 'Baja';
      case Priority.Medium:
        return 'Media';
      case Priority.High:
        return 'Alta';
      case Priority.Critical:
        return 'Crítica';
      default:
        return 'Sin prioridad';
    }
  }

  getStatusLabel(status: TicketStatus): string {
    switch (status) {
      case TicketStatus.Open:
        return 'Abierto';
      case TicketStatus.InProgress:
        return 'En progreso';
      case TicketStatus.Resolved:
        return 'Resuelto';
      case TicketStatus.Closed:
        return 'Cerrado';
      default:
        return 'Sin estado';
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