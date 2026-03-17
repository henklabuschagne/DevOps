// ─── Integrations API Layer ────────────────────────────────

import { appStore } from '../appStore';
import { mockApiCall, errorResponse } from './config';
import type { ApiResult } from './types';
import type { Integration } from '../../types';

export async function getIntegrations(): Promise<ApiResult<Integration[]>> {
  return mockApiCall(() => appStore.integrations);
}

export async function createIntegration(data: Omit<Integration, 'id' | 'createdAt'>): Promise<ApiResult<Integration>> {
  if (!data.name.trim()) return errorResponse('VALIDATION_ERROR', 'Name is required');
  return mockApiCall(() => appStore.createIntegration(data));
}

export async function updateIntegration(id: string, data: Partial<Integration>): Promise<ApiResult<Integration>> {
  return mockApiCall(() => {
    const result = appStore.updateIntegration(id, data);
    if (!result) throw new Error(`Integration ${id} not found`);
    return result;
  });
}

export async function deleteIntegration(id: string): Promise<ApiResult<boolean>> {
  return mockApiCall(() => {
    const result = appStore.deleteIntegration(id);
    if (!result) throw new Error(`Integration ${id} not found`);
    return result;
  });
}

export async function testConnection(id: string): Promise<ApiResult<{ connected: boolean; message: string }>> {
  return mockApiCall(() => {
    const integration = appStore.integrations.find(i => i.id === id);
    if (!integration) throw new Error(`Integration ${id} not found`);
    // Simulate connection test
    return { connected: integration.enabled, message: integration.enabled ? 'Connection successful' : 'Integration is disabled' };
  });
}

export async function syncIntegration(id: string): Promise<ApiResult<{ synced: boolean; recordsProcessed: number }>> {
  return mockApiCall(() => {
    const integration = appStore.integrations.find(i => i.id === id);
    if (!integration) throw new Error(`Integration ${id} not found`);
    appStore.updateIntegration(id, { lastSync: new Date().toISOString() });
    return { synced: true, recordsProcessed: Math.floor(Math.random() * 50) + 5 };
  });
}
