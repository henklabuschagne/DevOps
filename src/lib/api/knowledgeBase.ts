// ─── Knowledge Base API Layer ──────────────────────────────

import { appStore } from '../appStore';
import { mockApiCall, errorResponse } from './config';
import type { ApiResult } from './types';
import type { KnowledgeBaseItem, KBInteraction } from '../../types';

export async function getKBItems(): Promise<ApiResult<KnowledgeBaseItem[]>> {
  return mockApiCall(() => appStore.knowledgeBase);
}

export async function addKBItem(data: Omit<KnowledgeBaseItem, 'id'>): Promise<ApiResult<KnowledgeBaseItem>> {
  if (!data.title.trim()) return errorResponse('VALIDATION_ERROR', 'Title is required');
  return mockApiCall(() => appStore.addKBItem(data));
}

export async function updateKBItem(id: string, data: Partial<KnowledgeBaseItem>): Promise<ApiResult<KnowledgeBaseItem>> {
  return mockApiCall(() => {
    const result = appStore.updateKBItem(id, data);
    if (!result) throw new Error(`KB item ${id} not found`);
    return result;
  });
}

export async function deleteKBItem(id: string): Promise<ApiResult<boolean>> {
  return mockApiCall(() => {
    const result = appStore.deleteKBItem(id);
    if (!result) throw new Error(`KB item ${id} not found`);
    return result;
  });
}

export async function getSimilarItems(description: string, typeId: string): Promise<ApiResult<KnowledgeBaseItem[]>> {
  return mockApiCall(() => appStore.getSimilarKBItems(description, typeId));
}

// ── KB Interactions ──

export async function addInteraction(data: Omit<KBInteraction, 'id' | 'timestamp' | 'helpful'>): Promise<ApiResult<KBInteraction>> {
  return mockApiCall(() => appStore.addKBInteraction(data));
}

export async function updateInteraction(id: string, data: Partial<KBInteraction>): Promise<ApiResult<KBInteraction>> {
  return mockApiCall(() => {
    const result = appStore.updateKBInteraction(id, data);
    if (!result) throw new Error(`Interaction ${id} not found`);
    return result;
  });
}

export async function getKBAnalytics(): Promise<ApiResult<ReturnType<typeof appStore.getKBAnalytics>>> {
  return mockApiCall(() => appStore.getKBAnalytics());
}
