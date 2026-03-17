// ─── Audit Trail API Layer ─────────────────────────────────

import { appStore } from '../appStore';
import { mockApiCall } from './config';
import type { ApiResult } from './types';
import type { AuditEntry } from '../../types';

export async function getAuditLog(): Promise<ApiResult<AuditEntry[]>> {
  return mockApiCall(() => appStore.auditLog);
}

export async function addAuditEntry(data: Omit<AuditEntry, 'id' | 'timestamp'>): Promise<ApiResult<AuditEntry>> {
  return mockApiCall(() => appStore.addAuditEntry(data));
}

export async function getAuditByEntity(entityType: string, entityId: string): Promise<ApiResult<AuditEntry[]>> {
  return mockApiCall(() =>
    appStore.auditLog.filter(a => a.entityType === entityType && a.entityId === entityId)
  );
}

export async function getAuditByUser(userId: string): Promise<ApiResult<AuditEntry[]>> {
  return mockApiCall(() => appStore.auditLog.filter(a => a.userId === userId));
}
