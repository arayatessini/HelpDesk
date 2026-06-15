import { Priority } from '../enums/priority.enum';
import { TicketStatus } from '../enums/ticket-status.enum';

export interface Ticket {
  id: string;
  title: string;
  description: string;
  priority: Priority;
  status: TicketStatus;
  createdAt: string;
  createdBy: string;
}