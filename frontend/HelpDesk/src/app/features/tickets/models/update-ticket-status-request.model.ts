import { TicketStatus } from '../enums/ticket-status.enum';

export interface UpdateTicketStatusRequest {
  status: TicketStatus;
}