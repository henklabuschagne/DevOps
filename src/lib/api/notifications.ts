// ─── Notifications API Layer ───────────────────────────────

import { appStore } from '../appStore';
import { mockApiCall } from './config';
import type { ApiResult } from './types';
import type { AppNotification } from '../../types';

export async function getNotifications(userId?: string): Promise<ApiResult<AppNotification[]>> {
  return mockApiCall(() =>
    userId ? appStore.getNotificationsForUser(userId) : appStore.notifications
  );
}

export async function addNotification(data: Omit<AppNotification, 'id' | 'isRead' | 'timestamp'>): Promise<ApiResult<AppNotification>> {
  return mockApiCall(() => appStore.addNotification(data));
}

export async function markNotificationRead(id: string): Promise<ApiResult<AppNotification>> {
  return mockApiCall(() => {
    const result = appStore.markNotificationRead(id);
    if (!result) throw new Error(`Notification ${id} not found`);
    return result;
  });
}

export async function markAllRead(userId?: string): Promise<ApiResult<boolean>> {
  return mockApiCall(() => {
    appStore.markAllNotificationsRead(userId);
    return true;
  });
}

export async function dismissNotification(id: string): Promise<ApiResult<boolean>> {
  return mockApiCall(() => {
    const result = appStore.dismissNotification(id);
    if (!result) throw new Error(`Notification ${id} not found`);
    return result;
  });
}

export async function getUnreadCount(userId?: string): Promise<ApiResult<number>> {
  return mockApiCall(() => appStore.getUnreadNotificationCount(userId));
}
