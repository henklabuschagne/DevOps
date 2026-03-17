import { useState } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Badge } from './ui/badge';
import { Card, CardContent, CardHeader, CardTitle } from './ui/card';
import { Bell, Check, CheckCheck, Trash2, X } from 'lucide-react';
import { toast } from 'sonner@2.0.3';

interface NotificationCenterProps {
  onClose: () => void;
}

export function NotificationCenter({ onClose }: NotificationCenterProps) {
  const { currentUser, notifications, unreadNotificationCount, reads, actions } = useAppStore('notifications', 'currentUser');

  const userNotifications = currentUser
    ? reads.getNotificationsForUser(currentUser.id)
    : notifications;

  const handleMarkRead = async (id: string) => {
    await actions.markNotificationRead(id);
  };

  const handleMarkAllRead = async () => {
    await actions.markAllNotificationsRead(currentUser?.id);
    toast.success('All notifications marked as read');
  };

  const handleDismiss = async (id: string) => {
    await actions.dismissNotification(id);
  };

  return (
    <div className="fixed inset-0 bg-black/50 z-50 flex justify-end">
      <div className="w-full max-w-md bg-white h-full overflow-y-auto shadow-xl">
        <div className="sticky top-0 bg-white border-b p-4 z-10">
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-2">
              <Bell className="size-5" />
              <h2>Notifications</h2>
              {unreadNotificationCount > 0 && (
                <Badge variant="destructive">{unreadNotificationCount}</Badge>
              )}
            </div>
            <div className="flex items-center gap-2">
              {unreadNotificationCount > 0 && (
                <Button variant="ghost" size="sm" onClick={handleMarkAllRead}>
                  <CheckCheck className="size-4 mr-1" />
                  Mark All Read
                </Button>
              )}
              <Button variant="ghost" size="sm" onClick={onClose}>
                <X className="size-4" />
              </Button>
            </div>
          </div>
        </div>

        <div className="p-4 space-y-3">
          {userNotifications.length === 0 ? (
            <div className="text-center py-12">
              <Bell className="size-8 mx-auto text-muted-foreground mb-2" />
              <p className="text-muted-foreground">No notifications</p>
            </div>
          ) : (
            userNotifications.map(notification => (
              <Card key={notification.id} className={!notification.isRead ? 'border-brand-secondary bg-brand-primary-light' : ''}>
                <CardContent className="p-4">
                  <div className="flex items-start justify-between gap-2">
                    <div className="flex-1">
                      <p className={!notification.isRead ? '' : 'text-muted-foreground'}>{notification.title}</p>
                      <p className="text-sm text-muted-foreground mt-1">{notification.message}</p>
                      <p className="text-xs text-muted-foreground mt-2">
                        {new Date(notification.timestamp).toLocaleString()}
                      </p>
                    </div>
                    <div className="flex flex-col gap-1">
                      {!notification.isRead && (
                        <Button variant="ghost" size="sm" onClick={() => handleMarkRead(notification.id)}>
                          <Check className="size-3" />
                        </Button>
                      )}
                      <Button variant="ghost" size="sm" onClick={() => handleDismiss(notification.id)}>
                        <Trash2 className="size-3" />
                      </Button>
                    </div>
                  </div>
                </CardContent>
              </Card>
            ))
          )}
        </div>
      </div>
    </div>
  );
}