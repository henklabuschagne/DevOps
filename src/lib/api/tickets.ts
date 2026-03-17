// ─── Ticket API Layer ──────────────────────────────────────

import { appStore } from '../appStore';
import { mockApiCall, errorResponse } from './config';
import type { ApiResult } from './types';
import type { Ticket, Comment } from '../../types';

// POST /api/tickets
export async function createTicket(data: Omit<Ticket, 'id' | 'ticketNumber' | 'createdAt' | 'updatedAt' | 'comments' | 'timeSpentDelivery' | 'timeSpentDevOps'>): Promise<ApiResult<Ticket>> {
  if (!data.title.trim()) return errorResponse('VALIDATION_ERROR', 'Title is required');
  if (!data.type) return errorResponse('VALIDATION_ERROR', 'Ticket type is required');
  return mockApiCall(() => appStore.createTicket(data));
}

// PUT /api/tickets/:id
export async function updateTicket(id: string, data: Partial<Ticket>): Promise<ApiResult<Ticket>> {
  return mockApiCall(() => {
    const result = appStore.updateTicket(id, data);
    if (!result) throw new Error(`Ticket ${id} not found`);
    return result;
  });
}

// DELETE /api/tickets/:id
export async function deleteTicket(id: string): Promise<ApiResult<boolean>> {
  return mockApiCall(() => {
    const result = appStore.deleteTicket(id);
    if (!result) throw new Error(`Ticket ${id} not found`);
    return result;
  });
}

// GET /api/tickets
export async function getTickets(): Promise<ApiResult<Ticket[]>> {
  return mockApiCall(() => appStore.tickets);
}

// GET /api/tickets/:id
export async function getTicketById(id: string): Promise<ApiResult<Ticket>> {
  return mockApiCall(() => {
    const ticket = appStore.getTicketById(id);
    if (!ticket) throw new Error(`Ticket ${id} not found`);
    return ticket;
  });
}

// GET /api/tickets/user/:userId
export async function getTicketsByUser(userId: string): Promise<ApiResult<Ticket[]>> {
  return mockApiCall(() => appStore.getTicketsByUser(userId));
}

// GET /api/tickets/assignee/:userId
export async function getTicketsByAssignee(userId: string): Promise<ApiResult<Ticket[]>> {
  return mockApiCall(() => appStore.getTicketsByAssignee(userId));
}

// GET /api/tickets/creator/:userId
export async function getTicketsByCreator(userId: string): Promise<ApiResult<Ticket[]>> {
  return mockApiCall(() => appStore.getTicketsByCreator(userId));
}

// POST /api/tickets/:id/comments
export async function addComment(ticketId: string, data: Omit<Comment, 'id' | 'timestamp'>): Promise<ApiResult<Comment>> {
  if (!data.text.trim()) return errorResponse('VALIDATION_ERROR', 'Comment text is required');
  return mockApiCall(() => {
    const result = appStore.addComment(ticketId, data);
    if (!result) throw new Error(`Ticket ${ticketId} not found`);
    return result;
  });
}

// PUT /api/tickets/:id/kb-status
export async function updateKBStatus(ticketId: string, kbStatus: 'pending' | 'completed' | 'not-needed', processedBy: string): Promise<ApiResult<Ticket>> {
  return mockApiCall(() => {
    const result = appStore.updateTicketKBStatus(ticketId, kbStatus, processedBy);
    if (!result) throw new Error(`Ticket ${ticketId} not found`);
    return result;
  });
}

// GET /api/tickets/metrics
export async function getTicketMetrics(): Promise<ApiResult<ReturnType<typeof appStore.getTicketMetrics>>> {
  return mockApiCall(() => appStore.getTicketMetrics());
}
