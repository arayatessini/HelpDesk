import { Routes } from '@angular/router';
import { TicketListPage } from './features/tickets/pages/ticket-list-page/ticket-list-page';
import { TicketCreatePage } from './features/tickets/pages/ticket-create-page/ticket-create-page';
import { TicketDetailPage } from './features/tickets/pages/ticket-detail-page/ticket-detail-page';

export const routes: Routes = [
  {
    path: '',
    component: TicketListPage
  },
  {
    path: 'tickets/new',
    component: TicketCreatePage
  },
  {
    path: 'tickets/:id',
    component: TicketDetailPage
  },
  {
    path: '**',
    redirectTo: ''
  }
];
