// ─── Settings API Layer ────────────────────────────────────

import { appStore } from '../appStore';
import { mockApiCall } from './config';
import type { ApiResult } from './types';
import type { AppSettings } from '../../types';

export async function getSettings(): Promise<ApiResult<AppSettings>> {
  return mockApiCall(() => appStore.settings);
}

export async function updateSettings(data: Partial<AppSettings>): Promise<ApiResult<AppSettings>> {
  return mockApiCall(() => appStore.updateSettings(data));
}

// POST /api/system/reset
export async function resetAllData(): Promise<ApiResult<boolean>> {
  return mockApiCall(() => {
    appStore.resetAllData();
    return true;
  });
}