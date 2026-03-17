import { useState } from 'react';
import { useNavigate, useParams, useLocation } from 'react-router';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Badge } from './ui/badge';
import { Card, CardContent, CardHeader, CardTitle } from './ui/card';
import { Textarea } from './ui/textarea';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from './ui/select';
import { Tabs, TabsContent, TabsList, TabsTrigger } from './ui/tabs';
import { DashboardLayout, getAdminNav, getDeliveryNav, getDevOpsNav } from './DashboardLayout';
import { ArrowLeft, Clock, User, MessageSquare, History as HistoryIcon, Edit, Loader2 } from 'lucide-react';
import { toast } from 'sonner@2.0.3';

interface TicketDetailProps {
  userRole?: string;
  userId?: string;
}

export function TicketDetail({ userRole, userId }: TicketDetailProps) {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { currentUser, reads, actions } = useAppStore('tickets', 'currentUser');

  const ticket = id ? reads.getTicketById(id) : undefined;
  const ticketType = ticket ? reads.getTicketTypeById(ticket.type) : undefined;
  const assignedUser = ticket ? reads.getUserById(ticket.assignedTo) : undefined;
  const createdByUser = ticket ? reads.getUserById(ticket.createdBy) : undefined;

  const [newComment, setNewComment] = useState('');
  const [editMode, setEditMode] = useState(false);
  const [editStatus, setEditStatus] = useState(ticket?.status || 'open');
  const [editPriority, setEditPriority] = useState(ticket?.priority || 'medium');
  const [saving, setSaving] = useState(false);

  if (!ticket) {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <p>Ticket not found</p>
      </div>
    );
  }

  const canEdit = userRole === 'admin' || userRole === 'devops' || (userRole === 'delivery' && ticket.createdBy === userId);

  const handleAddComment = async () => {
    if (!newComment.trim()) return;
    setSaving(true);
    const result = await actions.addComment(ticket.id, {
      author: currentUser?.id || '',
      role: currentUser?.role || '',
      text: newComment.trim(),
    });
    setSaving(false);
    if (result.success) {
      toast.success('Comment added');
      setNewComment('');
    } else {
      toast.error(result.error.message);
    }
  };

  const handleUpdateTicket = async () => {
    setSaving(true);
    const result = await actions.updateTicket(ticket.id, {
      status: editStatus as any,
      priority: editPriority as any,
    });
    setSaving(false);
    if (result.success) {
      toast.success('Ticket updated');
      setEditMode(false);
    } else {
      toast.error(result.error.message);
    }
  };

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'open': return 'bg-brand-primary-light text-brand-primary';
      case 'in-progress': return 'bg-brand-warning-light text-brand-warning';
      case 'resolved': return 'bg-brand-success-light text-brand-success';
      case 'closed': return 'bg-gray-100 text-gray-800';
      default: return '';
    }
  };

  const getPriorityColor = (priority: string) => {
    switch (priority) {
      case 'critical': return 'bg-brand-error-light text-brand-error border-brand-error-mid';
      case 'high': return 'bg-orange-50 text-orange-700 border-orange-200';
      case 'medium': return 'bg-brand-warning-light text-brand-warning border-brand-warning-mid';
      case 'low': return 'bg-brand-success-light text-brand-success border-brand-success-mid';
      default: return '';
    }
  };

  const location = useLocation();
  const isDelivery = location.pathname.startsWith('/delivery');
  const isDevOps = location.pathname.startsWith('/devops');
  const role = isDelivery ? 'delivery' : isDevOps ? 'devops' : 'admin';
  const navSections = role === 'admin' ? getAdminNav() : role === 'delivery' ? getDeliveryNav(0) : getDevOpsNav();
  const roleLabel = role === 'admin' ? 'Administrator' : role === 'delivery' ? 'Delivery Team' : 'DevOps Team';

  return (
    <DashboardLayout navSections={navSections} roleLabel={roleLabel}>
    <div className="space-y-6 max-w-6xl mx-auto">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-4">
          <Button variant="ghost" onClick={() => navigate(-1)}>
            <ArrowLeft className="h-4 w-4 mr-2" />
            Back
          </Button>
          <div>
            <div className="flex items-center gap-2">
              <h1>{ticket.title}</h1>
              <Badge variant="outline">{ticket.ticketNumber}</Badge>
            </div>
            <p className="text-sm text-muted-foreground">
              Created {new Date(ticket.createdAt).toLocaleString()}
            </p>
          </div>
        </div>
        {canEdit && !editMode && (
          <Button variant="outline" onClick={() => { setEditStatus(ticket.status); setEditPriority(ticket.priority); setEditMode(true); }}>
            <Edit className="h-4 w-4 mr-2" />
            Edit
          </Button>
        )}
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Main Content */}
        <div className="lg:col-span-2 space-y-6">
          <Card>
            <CardHeader><CardTitle>Description</CardTitle></CardHeader>
            <CardContent>
              <p className="whitespace-pre-wrap">{ticket.description}</p>
            </CardContent>
          </Card>

          {/* How-To Guide */}
          {ticketType?.howTo && role === 'devops' && (
            <Card className="border-l-4 border-l-brand-primary">
              <CardHeader><CardTitle className="text-brand-main">How-To Guide</CardTitle></CardHeader>
              <CardContent>
                <p className="whitespace-pre-wrap text-sm text-brand-primary">{ticketType.howTo}</p>
              </CardContent>
            </Card>
          )}

          {/* Comments */}
          <Card>
            <CardContent className="pt-6">
              <Tabs defaultValue="comments">
                <TabsList>
                  <TabsTrigger value="comments">
                    <MessageSquare className="h-4 w-4 mr-2" />
                    Comments ({ticket.comments.length})
                  </TabsTrigger>
                </TabsList>
                <TabsContent value="comments" className="space-y-4">
                  <div className="space-y-2">
                    <Textarea
                      placeholder="Add a comment..."
                      value={newComment}
                      onChange={(e) => setNewComment(e.target.value)}
                      rows={3}
                    />
                    <div className="flex justify-end">
                      <Button onClick={handleAddComment} disabled={!newComment.trim() || saving}>
                        {saving && <Loader2 className="size-4 mr-2 animate-spin" />}
                        Add Comment
                      </Button>
                    </div>
                  </div>
                  <div className="space-y-4">
                    {ticket.comments.map(comment => (
                      <div key={comment.id} className="border rounded-lg p-4">
                        <div className="flex items-start justify-between mb-2">
                          <div className="flex items-center gap-2">
                            <User className="h-4 w-4" />
                            <span>{reads.getUserName(comment.author)}</span>
                            <Badge variant="secondary" className="text-xs capitalize">{comment.role}</Badge>
                          </div>
                          <span className="text-xs text-muted-foreground">
                            {new Date(comment.timestamp).toLocaleString()}
                          </span>
                        </div>
                        <p className="whitespace-pre-wrap">{comment.text}</p>
                        {comment.timeSpent && comment.timeSpent > 0 && (
                          <div className="flex items-center gap-1 mt-2 text-xs text-muted-foreground">
                            <Clock className="size-3" />
                            {comment.timeSpent} min
                          </div>
                        )}
                      </div>
                    ))}
                  </div>
                </TabsContent>
              </Tabs>
            </CardContent>
          </Card>
        </div>

        {/* Sidebar */}
        <div className="space-y-6">
          <Card>
            <CardHeader><CardTitle>Details</CardTitle></CardHeader>
            <CardContent className="space-y-4">
              {editMode ? (
                <>
                  <div className="space-y-2">
                    <label className="text-sm">Status</label>
                    <Select value={editStatus} onValueChange={setEditStatus}>
                      <SelectTrigger><SelectValue /></SelectTrigger>
                      <SelectContent>
                        <SelectItem value="open">Open</SelectItem>
                        <SelectItem value="in-progress">In Progress</SelectItem>
                        <SelectItem value="resolved">Resolved</SelectItem>
                        <SelectItem value="closed">Closed</SelectItem>
                      </SelectContent>
                    </Select>
                  </div>
                  <div className="space-y-2">
                    <label className="text-sm">Priority</label>
                    <Select value={editPriority} onValueChange={setEditPriority}>
                      <SelectTrigger><SelectValue /></SelectTrigger>
                      <SelectContent>
                        <SelectItem value="low">Low</SelectItem>
                        <SelectItem value="medium">Medium</SelectItem>
                        <SelectItem value="high">High</SelectItem>
                        <SelectItem value="critical">Critical</SelectItem>
                      </SelectContent>
                    </Select>
                  </div>
                  <div className="flex gap-2">
                    <Button size="sm" onClick={handleUpdateTicket} disabled={saving}>
                      {saving && <Loader2 className="size-4 mr-2 animate-spin" />}
                      Save
                    </Button>
                    <Button size="sm" variant="outline" onClick={() => setEditMode(false)}>Cancel</Button>
                  </div>
                </>
              ) : (
                <>
                  <div className="flex items-center justify-between">
                    <span className="text-sm text-muted-foreground">Status</span>
                    <Badge className={getStatusColor(ticket.status)}>{ticket.status}</Badge>
                  </div>
                  <div className="flex items-center justify-between">
                    <span className="text-sm text-muted-foreground">Priority</span>
                    <Badge className={getPriorityColor(ticket.priority)}>{ticket.priority}</Badge>
                  </div>
                </>
              )}

              <div className="flex items-center justify-between">
                <span className="text-sm text-muted-foreground">Type</span>
                <span className="text-sm">{ticketType?.name || 'N/A'}</span>
              </div>
              <div className="flex items-center justify-between">
                <span className="text-sm text-muted-foreground">Assigned To</span>
                <span className="text-sm">{assignedUser?.name || 'Unassigned'}</span>
              </div>
              <div className="flex items-center justify-between">
                <span className="text-sm text-muted-foreground">Created By</span>
                <span className="text-sm">{createdByUser?.name || 'Unknown'}</span>
              </div>

              {/* Time tracking */}
              <div className="pt-4 border-t space-y-2">
                <p className="text-sm text-muted-foreground">Time Tracking</p>
                <div className="flex items-center justify-between text-sm">
                  <span>Delivery</span>
                  <span className="flex items-center gap-1"><Clock className="size-3" />{ticket.timeSpentDelivery} min</span>
                </div>
                <div className="flex items-center justify-between text-sm">
                  <span>DevOps</span>
                  <span className="flex items-center gap-1"><Clock className="size-3" />{ticket.timeSpentDevOps} min</span>
                </div>
              </div>

              {ticket.zohoTicketId && (
                <div className="pt-4 border-t">
                  <p className="text-sm text-muted-foreground">Zoho Ticket</p>
                  <p className="text-sm font-mono">{ticket.zohoTicketId}</p>
                </div>
              )}

              {/* Custom fields */}
              {Object.keys(ticket.fieldData).length > 0 && (
                <div className="pt-4 border-t">
                  <p className="text-sm text-muted-foreground mb-2">Custom Fields</p>
                  {Object.entries(ticket.fieldData).map(([key, value]) => (
                    <div key={key} className="flex items-center justify-between text-sm py-1">
                      <span className="text-muted-foreground">{key}</span>
                      <span>{String(value)}</span>
                    </div>
                  ))}
                </div>
              )}
            </CardContent>
          </Card>
        </div>
      </div>
    </div>
    </DashboardLayout>
  );
}