import { useAppStore } from '../hooks/useAppStore';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Badge } from './ui/badge';
import { Activity, Ticket, MessageSquare, User, Settings } from 'lucide-react';

export function ActivityFeed() {
  const { activityFeed } = useAppStore('activity');

  const sortedActivities = [...activityFeed].sort(
    (a, b) => new Date(b.timestamp).getTime() - new Date(a.timestamp).getTime()
  );

  const getActivityIcon = (type: string) => {
    switch (type) {
      case 'ticket_created': return <Ticket className="size-4 text-blue-500" />;
      case 'ticket_updated': case 'status_changed': return <Settings className="size-4 text-yellow-500" />;
      case 'comment_added': return <MessageSquare className="size-4 text-green-500" />;
      case 'user_login': return <User className="size-4 text-purple-500" />;
      default: return <Activity className="size-4 text-gray-500" />;
    }
  };

  return (
    <Card>
      <CardHeader>
        <div className="flex items-center gap-2">
          <Activity className="size-5" />
          <div>
            <CardTitle>Activity Feed</CardTitle>
            <CardDescription>Recent system activity</CardDescription>
          </div>
        </div>
      </CardHeader>
      <CardContent>
        {sortedActivities.length === 0 ? (
          <div className="text-center py-8 text-muted-foreground">
            No recent activity
          </div>
        ) : (
          <div className="space-y-4">
            {sortedActivities.slice(0, 50).map(item => (
              <div key={item.id} className="flex items-start gap-3 pb-4 border-b last:border-b-0">
                <div className="mt-1">{getActivityIcon(item.type)}</div>
                <div className="flex-1 min-w-0">
                  <div className="flex items-center gap-2">
                    <p className="text-sm">{item.title}</p>
                    <Badge variant="outline" className="text-xs capitalize">{item.type.replace(/_/g, ' ')}</Badge>
                  </div>
                  <p className="text-sm text-muted-foreground mt-1">{item.description}</p>
                  <div className="flex items-center gap-2 mt-1 text-xs text-muted-foreground">
                    <span>{item.userName}</span>
                    <span>•</span>
                    <span>{new Date(item.timestamp).toLocaleString()}</span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}
      </CardContent>
    </Card>
  );
}