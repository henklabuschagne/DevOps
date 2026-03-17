// ─── Ticket Types API Layer ────────────────────────────────

import { appStore } from '../appStore';
import { mockApiCall, errorResponse } from './config';
import type { ApiResult } from './types';
import type { TicketType } from '../../types';

export async function getTicketTypes(): Promise<ApiResult<TicketType[]>> {
  return mockApiCall(() => appStore.ticketTypes);
}

export async function getTicketTypeById(id: string): Promise<ApiResult<TicketType>> {
  return mockApiCall(() => {
    const tt = appStore.getTicketTypeById(id);
    if (!tt) throw new Error(`Ticket type ${id} not found`);
    return tt;
  });
}

export async function createTicketType(data: Omit<TicketType, 'id'>): Promise<ApiResult<TicketType>> {
  if (!data.name.trim()) return errorResponse('VALIDATION_ERROR', 'Name is required');
  return mockApiCall(() => appStore.createTicketType(data));
}

export async function updateTicketType(id: string, data: Partial<TicketType>): Promise<ApiResult<TicketType>> {
  return mockApiCall(() => {
    const result = appStore.updateTicketType(id, data);
    if (!result) throw new Error(`Ticket type ${id} not found`);
    return result;
  });
}

export async function deleteTicketType(id: string): Promise<ApiResult<boolean>> {
  return mockApiCall(() => {
    const result = appStore.deleteTicketType(id);
    if (!result) throw new Error(`Ticket type ${id} not found`);
    return result;
  });
}

export async function detectTicketType(description: string): Promise<ApiResult<string>> {
  return mockApiCall(() => appStore.detectTicketType(description));
}
