// ─── Feedback API Layer ────────────────────────────────────

import { appStore } from '../appStore';
import { mockApiCall, errorResponse } from './config';
import type { ApiResult } from './types';
import type { Feedback, FeedbackStats } from '../../types';

export async function getFeedback(): Promise<ApiResult<Feedback[]>> {
  return mockApiCall(() => appStore.feedback);
}

export async function submitFeedback(data: Omit<Feedback, 'id' | 'createdAt' | 'isRead'>): Promise<ApiResult<Feedback>> {
  if (!data.suggestion.trim()) return errorResponse('VALIDATION_ERROR', 'Suggestion is required');
  if (!data.ticketId) return errorResponse('VALIDATION_ERROR', 'Ticket ID is required');
  return mockApiCall(() => appStore.submitFeedback(data));
}

export async function markFeedbackRead(id: string): Promise<ApiResult<Feedback>> {
  return mockApiCall(() => {
    const result = appStore.markFeedbackRead(id);
    if (!result) throw new Error(`Feedback ${id} not found`);
    return result;
  });
}

export async function addFeedbackNotes(id: string, notes: string): Promise<ApiResult<Feedback>> {
  return mockApiCall(() => {
    const result = appStore.addFeedbackNotes(id, notes);
    if (!result) throw new Error(`Feedback ${id} not found`);
    return result;
  });
}

export async function deleteFeedback(id: string): Promise<ApiResult<boolean>> {
  return mockApiCall(() => {
    const result = appStore.deleteFeedback(id);
    if (!result) throw new Error(`Feedback ${id} not found`);
    return result;
  });
}

export async function getFeedbackStats(): Promise<ApiResult<FeedbackStats>> {
  return mockApiCall(() => appStore.getFeedbackStats());
}
