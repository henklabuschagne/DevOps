import { useState } from 'react';
import { useNavigate } from 'react-router';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Tabs, TabsContent, TabsList, TabsTrigger } from './ui/tabs';
import { Badge } from './ui/badge';
import { LeaveCalendar } from './LeaveCalendar';
import { FeedbackModal } from './FeedbackModal';
import { DashboardLayout, getDevOpsNav } from './DashboardLayout';
import {
  Clock, AlertTriangle, MessageSquare,
  Ticket as TicketIcon, Loader2, CheckCircle2, BarChart3
} from 'lucide-react';
import type { Ticket } from '../types';

export function DevOpsDashboard() {
  const navigate = useNavigate();
  const { currentUser, tickets: allTickets, reads, actions } = useAppStore('currentUser', 'tickets');
  const [showFeedbackModal, setShowFeedbackModal] = useState(false);
  const [selectedTicketForFeedback, setSelectedTicketForFeedback] = useState<Ticket | null>(null);

  const tickets = currentUser ? reads.getTicketsByAssignee(currentUser.id) : [];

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

  const handleProvideFeedback = (e: React.MouseEvent, ticket: Ticket) => {
    e.stopPropagation();
    setSelectedTicketForFeedback(ticket);
    setShowFeedbackModal(true);
  };

  const openTickets = tickets.filter(t => t.status === 'open');
  const inProgressTickets = tickets.filter(t => t.status === 'in-progress');
  const resolvedTickets = tickets.filter(t => t.status === 'resolved');
  const totalHours = Math.round(tickets.reduce((acc, t) => acc + t.timeSpentDevOps, 0) / 60);

  if (!currentUser) return null;

  const renderTicketCard = (ticket: Ticket) => {
    const ticketType = reads.getTicketTypeById(ticket.type);
    const createdBy = reads.getUserById(ticket.createdBy);

    return (
      <div
        key={ticket.id}
        className="border rounded-lg p-4 hover:shadow-lg cursor-pointer transition-shadow hover:border-brand-primary"
        onClick={() => navigate(`/devops/ticket/${ticket.id}`)}
      >
        <div className="flex items-start justify-between mb-2">
          <div className="flex-1">
            <div className="flex items-center gap-2 mb-1">
              <span className="font-mono text-sm text-muted-foreground">{ticket.ticketNumber}</span>
              <Badge variant="outline" className={getPriorityColor(ticket.priority)}>
                {ticket.priority}
              </Badge>
              {ticket.status !== 'open' && (
                <Badge variant="outline" className={getStatusColor(ticket.status)}>
                  {ticket.status}
                </Badge>
              )}
            </div>
            <h3 className="mb-1">{ticket.title}</h3>
            <p className="text-sm text-muted-foreground">{ticket.description}</p>
          </div>
        </div>

        <div className="flex items-center justify-between gap-4 mt-3">
          <div className="flex items-center gap-4 text-sm text-muted-foreground">
            <span>Type: {ticketType?.name}</span>
            <span>*</span>
            <span>Created by: {createdBy?.name}</span>
            <span>*</span>
            {ticket.status !== 'open' ? (
              <div className="flex items-center gap-1">
                <Clock className="size-3" />
                <span>{ticket.timeSpentDevOps} min</span>
              </div>
            ) : (
              <span>{new Date(ticket.createdAt).toLocaleDateString()}</span>
            )}
          </div>

          {(ticket.status === 'resolved' || ticket.status === 'closed') && (
            <Button
              variant="outline"
              size="sm"
              onClick={(e) => handleProvideFeedback(e, ticket)}
            >
              <MessageSquare className="size-4 mr-2" />
              Feedback
            </Button>
          )}
        </div>
      </div>
    );
  };

  return (
    <DashboardLayout
      navSections={getDevOpsNav()}
      roleLabel="DevOps Team"
    >
      <div className="space-y-6">
        {/* Page Header */}
        <div>
          <h1 className="text-3xl mb-2">DevOps Queue</h1>
          <p className="text-muted-foreground">Welcome back, {currentUser.name}</p>
        </div>

        {/* KPI Cards */}
        <div className="grid grid-cols-1 md:grid-cols-4 gap-6">
          <Card>
            <CardContent className="p-6">
              <div className="flex items-center gap-4">
                <div className="p-3 bg-brand-primary-light rounded-lg">
                  <TicketIcon className="w-6 h-6 text-brand-primary" />
                </div>
                <div>
                  <p className="text-sm text-muted-foreground">Assigned to Me</p>
                  <p className="text-2xl font-bold">{tickets.length}</p>
                </div>
              </div>
            </CardContent>
          </Card>
          <Card>
            <CardContent className="p-6">
              <div className="flex items-center gap-4">
                <div className="p-3 bg-brand-primary-light rounded-lg">
                  <TicketIcon className="w-6 h-6 text-brand-primary" />
                </div>
                <div>
                  <p className="text-sm text-muted-foreground">Open</p>
                  <p className="text-2xl font-bold">{openTickets.length}</p>
                </div>
              </div>
            </CardContent>
          </Card>
          <Card>
            <CardContent className="p-6">
              <div className="flex items-center gap-4">
                <div className="p-3 bg-brand-warning-light rounded-lg">
                  <Loader2 className="w-6 h-6 text-brand-warning" />
                </div>
                <div>
                  <p className="text-sm text-muted-foreground">In Progress</p>
                  <p className="text-2xl font-bold">{inProgressTickets.length}</p>
                </div>
              </div>
            </CardContent>
          </Card>
          <Card>
            <CardContent className="p-6">
              <div className="flex items-center gap-4">
                <div className="p-3 bg-brand-secondary-light rounded-lg">
                  <BarChart3 className="w-6 h-6 text-brand-secondary" />
                </div>
                <div>
                  <p className="text-sm text-muted-foreground">Time Spent</p>
                  <p className="text-2xl font-bold">{totalHours}h</p>
                </div>
              </div>
            </CardContent>
          </Card>
        </div>

        {/* Critical Ticket Alert */}
        {tickets.some(t => t.priority === 'critical' && t.status !== 'resolved') && (
          <Card className="border-l-4 border-l-brand-error">
            <CardHeader>
              <div className="flex items-center gap-2">
                <AlertTriangle className="size-5 text-brand-error" />
                <CardTitle>Critical Tickets Require Attention</CardTitle>
              </div>
            </CardHeader>
            <CardContent>
              <div className="space-y-2">
                {tickets.filter(t => t.priority === 'critical' && t.status !== 'resolved').map(ticket => (
                  <div
                    key={ticket.id}
                    className="p-3 bg-brand-error-light rounded border border-brand-error-mid cursor-pointer hover:shadow-lg transition-shadow"
                    onClick={() => navigate(`/devops/ticket/${ticket.id}`)}
                  >
                    <div className="flex items-center justify-between">
                      <span className="font-mono text-sm">{ticket.ticketNumber}</span>
                      <Badge variant="outline" className={getStatusColor(ticket.status)}>
                        {ticket.status}
                      </Badge>
                    </div>
                    <p className="mt-1">{ticket.title}</p>
                  </div>
                ))}
              </div>
            </CardContent>
          </Card>
        )}

        {/* Main Content Tabs */}
        <Tabs defaultValue="tickets">
          <TabsList>
            <TabsTrigger value="tickets">My Tickets</TabsTrigger>
            <TabsTrigger value="leave">Leave Management</TabsTrigger>
          </TabsList>

          <TabsContent value="tickets">
            <Card>
              <CardHeader>
                <CardTitle>My Assigned Tickets</CardTitle>
                <CardDescription>Tickets assigned to you for action</CardDescription>
              </CardHeader>
              <CardContent>
                <Tabs defaultValue="open">
                  <TabsList className="mb-4">
                    <TabsTrigger value="open">Open ({openTickets.length})</TabsTrigger>
                    <TabsTrigger value="in-progress">In Progress ({inProgressTickets.length})</TabsTrigger>
                    <TabsTrigger value="resolved">Resolved ({resolvedTickets.length})</TabsTrigger>
                  </TabsList>

                  <TabsContent value="open">
                    {openTickets.length === 0 ? (
                      <div className="text-center py-8 text-muted-foreground">No open tickets</div>
                    ) : (
                      <div className="space-y-3">{openTickets.map(renderTicketCard)}</div>
                    )}
                  </TabsContent>
                  <TabsContent value="in-progress">
                    {inProgressTickets.length === 0 ? (
                      <div className="text-center py-8 text-muted-foreground">No tickets in progress</div>
                    ) : (
                      <div className="space-y-3">{inProgressTickets.map(renderTicketCard)}</div>
                    )}
                  </TabsContent>
                  <TabsContent value="resolved">
                    {resolvedTickets.length === 0 ? (
                      <div className="text-center py-8 text-muted-foreground">No resolved tickets</div>
                    ) : (
                      <div className="space-y-3">{resolvedTickets.map(renderTicketCard)}</div>
                    )}
                  </TabsContent>
                </Tabs>
              </CardContent>
            </Card>
          </TabsContent>

          <TabsContent value="leave">
            <LeaveCalendar userId={currentUser.id} />
          </TabsContent>
        </Tabs>
      </div>

      {/* Feedback Modal */}
      {showFeedbackModal && selectedTicketForFeedback && (
        <FeedbackModal
          ticketId={selectedTicketForFeedback.id}
          ticketNumber={selectedTicketForFeedback.ticketNumber}
          ticketTitle={selectedTicketForFeedback.title}
          userRole="devops"
          onClose={() => {
            setShowFeedbackModal(false);
            setSelectedTicketForFeedback(null);
          }}
        />
      )}
    </DashboardLayout>
  );
}