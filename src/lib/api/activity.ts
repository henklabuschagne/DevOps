// ─── Activity Feed API Layer ───────────────────────────────

import { appStore } from '../appStore';
import { mockApiCall } from './config';
import type { ApiResult } from './types';
import type { ActivityItem } from '../../types';

export async function getActivity(limit?: number): Promise<ApiResult<ActivityItem[]>> {
  return mockApiCall(() => {
    const items = appStore.activityFeed;
    return limit ? items.slice(0, limit) : items;
  });
}

export async function addActivity(data: Omit<ActivityItem, 'id' | 'timestamp'>): Promise<ApiResult<ActivityItem>> {
  return mockApiCall(() => appStore.addActivity(data));
}
