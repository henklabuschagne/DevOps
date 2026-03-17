// ─── Client API Layer ──────────────────────────────────────

import { appStore } from '../appStore';
import { mockApiCall, errorResponse } from './config';
import type { ApiResult } from './types';
import type { Client } from '../../types';

export async function getClients(): Promise<ApiResult<Client[]>> {
  return mockApiCall(() => appStore.clients);
}

export async function getClientById(id: string): Promise<ApiResult<Client>> {
  return mockApiCall(() => {
    const client = appStore.getClientById(id);
    if (!client) throw new Error(`Client ${id} not found`);
    return client;
  });
}

export async function createClient(data: Omit<Client, 'id' | 'createdAt'>): Promise<ApiResult<Client>> {
  if (!data.name.trim()) return errorResponse('VALIDATION_ERROR', 'Client name is required');
  return mockApiCall(() => appStore.createClient(data));
}

export async function updateClient(id: string, data: Partial<Client>): Promise<ApiResult<Client>> {
  return mockApiCall(() => {
    const result = appStore.updateClient(id, data);
    if (!result) throw new Error(`Client ${id} not found`);
    return result;
  });
}

export async function deleteClient(id: string): Promise<ApiResult<boolean>> {
  return mockApiCall(() => {
    const result = appStore.deleteClient(id);
    if (!result) throw new Error(`Client ${id} not found`);
    return result;
  });
}
