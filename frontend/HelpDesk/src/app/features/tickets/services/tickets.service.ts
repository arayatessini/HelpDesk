import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../../environments/environment.development';

import { Ticket } from '../models/ticket.model';
import { Comment } from '../models/comment.model';
import { CreateTicketRequest } from '../models/create-ticket-request.model';
import { CreateCommentRequest } from '../models/create-comment-request.model';
import { UpdateTicketStatusRequest } from '../models/update-ticket-status-request.model';

@Injectable({
  providedIn: 'root'
})
export class TicketsService {

  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Tickets`;

  getTickets(page: number, pageSize: number, status?: number, priority?: number, search?: string): Observable<Ticket[]> {
    let params = `?page=${page}&pageSize=${pageSize}`;

    if (status) params += `&status=${status}`;
    if (priority) params += `&priority=${priority}`;
    if (search) params += `&search=${search}`;

    return this.http.get<Ticket[]>(`${this.apiUrl}${params}`);
  }

  getTicketById(id: string): Observable<Ticket> {
    return this.http.get<Ticket>(`${this.apiUrl}/${id}`);
  }

  createTicket(request: CreateTicketRequest): Observable<void> {
    return this.http.post<void>(this.apiUrl, request);
  }

  updateStatus(id: string, request: UpdateTicketStatusRequest): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/${id}/status`, request);
  }

  getComments(ticketId: string): Observable<Comment[]> {
    return this.http.get<Comment[]>(`${this.apiUrl}/${ticketId}/comments`);
  }

  addComment(ticketId: string, request: CreateCommentRequest): Observable<Comment> {
    return this.http.post<Comment>(`${this.apiUrl}/${ticketId}/comments`, request);
  }
}