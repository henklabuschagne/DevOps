import { useState } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Badge } from './ui/badge';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Textarea } from './ui/textarea';
import { Star, Check, Trash2, MessageSquare } from 'lucide-react';
import { toast } from 'sonner@2.0.3';

export function FeedbackManagement() {
  const { feedback, feedbackStats, actions } = useAppStore('feedback');
  const [expandedId, setExpandedId] = useState<string | null>(null);
  const [adminNotes, setAdminNotes] = useState('');

  const sortedFeedback = [...feedback].sort(
    (a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime()
  );

  const handleMarkRead = async (id: string) => {
    await actions.markFeedbackRead(id);
  };

  const handleSaveNotes = async (id: string) => {
    if (!adminNotes.trim()) return;
    const result = await actions.addFeedbackNotes(id, adminNotes.trim());
    if (result.success) {
      toast.success('Notes saved');
      setExpandedId(null);
      setAdminNotes('');
    }
  };

  const handleDelete = async (id: string) => {
    if (!confirm('Delete this feedback?')) return;
    const result = await actions.deleteFeedback(id);
    if (result.success) toast.success('Feedback deleted');
    else toast.error(result.error.message);
  };

  const renderStars = (rating: number) => (
    <div className="flex gap-0.5">
      {[1, 2, 3, 4, 5].map(s => (
        <Star key={s} className={`size-4 ${s <= rating ? 'fill-yellow-400 text-yellow-400' : 'text-gray-300'}`} />
      ))}
    </div>
  );

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div>
        <h1 className="text-3xl mb-2">Feedback</h1>
        <p className="text-muted-foreground">Review and manage user feedback submissions</p>
      </div>

      {/* Stats */}
      <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
        <Card>
          <CardHeader className="pb-2"><CardTitle className="text-sm">Total Feedback</CardTitle></CardHeader>
          <CardContent><div className="text-2xl">{feedbackStats.totalFeedback}</div></CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2"><CardTitle className="text-sm">Average Rating</CardTitle></CardHeader>
          <CardContent>
            <div className="text-2xl">{feedbackStats.averageRating.toFixed(1)}</div>
            {renderStars(Math.round(feedbackStats.averageRating))}
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2"><CardTitle className="text-sm">Unread</CardTitle></CardHeader>
          <CardContent><div className="text-2xl">{feedbackStats.unreadCount}</div></CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2"><CardTitle className="text-sm">From Delivery</CardTitle></CardHeader>
          <CardContent><div className="text-2xl">{feedbackStats.byRole.delivery}</div></CardContent>
        </Card>
      </div>

      {/* Feedback List */}
      <Card>
        <CardHeader>
          <CardTitle>All Feedback</CardTitle>
          <CardDescription>Review and respond to team feedback</CardDescription>
        </CardHeader>
        <CardContent>
          {sortedFeedback.length === 0 ? (
            <div className="text-center py-8 text-muted-foreground">
              No feedback received yet
            </div>
          ) : (
            <div className="space-y-3">
              {sortedFeedback.map(item => (
                <div key={item.id} className={`border rounded-lg p-4 ${!item.isRead ? 'border-brand-secondary bg-brand-primary-light' : ''}`}>
                  <div className="flex items-start justify-between">
                    <div className="flex-1">
                      <div className="flex items-center gap-2 mb-1">
                        {renderStars(item.rating)}
                        <Badge variant="outline" className="capitalize text-xs">{item.category}</Badge>
                        <Badge variant="secondary" className="capitalize text-xs">{item.submittedBy}</Badge>
                        {!item.isRead && <Badge className="bg-brand-primary-light text-brand-primary text-xs">New</Badge>}
                      </div>
                      <p className="text-sm text-muted-foreground mb-1">
                        Ticket: {item.ticketNumber} - {item.ticketTitle}
                      </p>
                      {item.suggestion && <p className="text-sm">{item.suggestion}</p>}
                      {item.adminNotes && (
                        <div className="mt-2 p-2 bg-muted rounded text-sm">
                          <p className="text-xs text-muted-foreground mb-1">Admin Notes:</p>
                          {item.adminNotes}
                        </div>
                      )}
                      <p className="text-xs text-muted-foreground mt-2">
                        {new Date(item.createdAt).toLocaleString()}
                      </p>
                    </div>
                    <div className="flex flex-col gap-1">
                      {!item.isRead && (
                        <Button variant="ghost" size="sm" onClick={() => handleMarkRead(item.id)}>
                          <Check className="size-3" />
                        </Button>
                      )}
                      <Button variant="ghost" size="sm" onClick={() => {
                        setExpandedId(expandedId === item.id ? null : item.id);
                        setAdminNotes(item.adminNotes || '');
                      }}>
                        <MessageSquare className="size-3" />
                      </Button>
                      <Button variant="ghost" size="sm" onClick={() => handleDelete(item.id)}>
                        <Trash2 className="size-3" />
                      </Button>
                    </div>
                  </div>
                  {expandedId === item.id && (
                    <div className="mt-3 pt-3 border-t space-y-2">
                      <Textarea
                        value={adminNotes}
                        onChange={(e) => setAdminNotes(e.target.value)}
                        placeholder="Add admin notes..."
                        rows={2}
                      />
                      <Button size="sm" onClick={() => handleSaveNotes(item.id)}>Save Notes</Button>
                    </div>
                  )}
                </div>
              ))}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}