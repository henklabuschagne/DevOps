import { useState } from 'react';
import { useNavigate } from 'react-router';
import { Button } from './ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Badge } from './ui/badge';
import { useAppStore } from '../hooks/useAppStore';
import { KnowledgeBaseChat } from './KnowledgeBaseChat';
import { FeedbackModal } from './FeedbackModal';
import { DashboardLayout, getDeliveryNav } from './DashboardLayout';
import type { Ticket } from '../types';
import {
  Plus, Clock, AlertCircle, HelpCircle, MessageSquare,
  Ticket as TicketIcon, CheckCircle2, Loader2, BarChart3
} from 'lucide-react';

export function DeliveryDashboard() {
  const navigate = useNavigate();
  const { currentUser, tickets: allTickets, actions, reads } = useAppStore('currentUser', 'tickets');
  const [showKBChat, setShowKBChat] = useState(false);
  const [showFeedbackModal, setShowFeedbackModal] = useState(false);
  const [selectedTicketForFeedback, setSelectedTicketForFeedback] = useState<Ticket | null>(null);

  const tickets = currentUser ? allTickets.filter(t => t.createdBy === currentUser.id) : [];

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

  if (!currentUser) return null;

  const openCount = tickets.filter(t => t.status === 'open').length;
  const inProgressCount = tickets.filter(t => t.status === 'in-progress').length;
  const resolvedCount = tickets.filter(t => t.status === 'resolved').length;
  const totalHours = Math.round(tickets.reduce((acc, t) => acc + t.timeSpentDelivery, 0) / 60);

  return (
    <DashboardLayout
      navSections={getDeliveryNav(0)}
      roleLabel="Delivery Team"
    >
      <div className="space-y-6">
        {/* Page Header */}
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl mb-2">Delivery Dashboard</h1>
            <p className="text-muted-foreground">Welcome back, {currentUser.name}</p>
          </div>
          <div className="flex gap-3">
            <Button variant="outline" onClick={() => setShowKBChat(true)}>
              <HelpCircle className="h-4 w-4 mr-2" />
              Ask for Help
            </Button>
            <Button onClick={() => navigate('/delivery/create')}>
              <Plus className="h-4 w-4 mr-2" />
              Create Ticket
            </Button>
          </div>
        </div>

        {/* KPI Cards - Pattern A */}
        <div className="grid grid-cols-1 md:grid-cols-4 gap-6">
          <Card>
            <CardContent className="p-6">
              <div className="flex items-center gap-4">
                <div className="p-3 bg-brand-primary-light rounded-lg">
                  <TicketIcon className="w-6 h-6 text-brand-primary" />
                </div>
                <div>
                  <p className="text-sm text-muted-foreground">Open Tickets</p>
                  <p className="text-2xl font-bold">{openCount}</p>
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
                  <p className="text-2xl font-bold">{inProgressCount}</p>
                </div>
              </div>
            </CardContent>
          </Card>
          <Card>
            <CardContent className="p-6">
              <div className="flex items-center gap-4">
                <div className="p-3 bg-brand-success-light rounded-lg">
                  <CheckCircle2 className="w-6 h-6 text-brand-success" />
                </div>
                <div>
                  <p className="text-sm text-muted-foreground">Resolved</p>
                  <p className="text-2xl font-bold">{resolvedCount}</p>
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
                  <p className="text-sm text-muted-foreground">Total Time</p>
                  <p className="text-2xl font-bold">{totalHours}h</p>
                </div>
              </div>
            </CardContent>
          </Card>
        </div>

        {/* Tickets List */}
        <Card>
          <CardHeader>
            <CardTitle>My Tickets</CardTitle>
            <CardDescription>Tickets you've created and their current status</CardDescription>
          </CardHeader>
          <CardContent>
            {tickets.length === 0 ? (
              <div className="text-center py-8 text-muted-foreground">
                <AlertCircle className="size-12 mx-auto mb-4 text-muted-foreground" />
                <p>No tickets yet. Create your first ticket to get started.</p>
              </div>
            ) : (
              <div className="space-y-3">
                {tickets.map(ticket => {
                  const ticketType = reads.getTicketTypeById(ticket.type);
                  const assignedUser = reads.getUserById(ticket.assignedTo);

                  return (
                    <div
                      key={ticket.id}
                      className="border rounded-lg p-4 hover:shadow-lg cursor-pointer transition-shadow hover:border-brand-primary"
                      onClick={() => navigate(`/delivery/ticket/${ticket.id}`)}
                    >
                      <div className="flex items-start justify-between mb-2">
                        <div className="flex-1">
                          <div className="flex items-center gap-2 mb-1">
                            <span className="font-mono text-sm text-muted-foreground">{ticket.ticketNumber}</span>
                            <Badge variant="outline" className={getStatusColor(ticket.status)}>
                              {ticket.status}
                            </Badge>
                            <Badge variant="outline" className={getPriorityColor(ticket.priority)}>
                              {ticket.priority}
                            </Badge>
                          </div>
                          <h3 className="mb-1">{ticket.title}</h3>
                          <p className="text-sm text-muted-foreground">{ticket.description}</p>
                        </div>
                      </div>

                      <div className="flex items-center justify-between gap-4 mt-3">
                        <div className="flex items-center gap-4 text-sm text-muted-foreground">
                          <span>Type: {ticketType?.name}</span>
                          <span>*</span>
                          <span>Assigned to: {assignedUser?.name}</span>
                          <span>*</span>
                          <div className="flex items-center gap-1">
                            <Clock className="size-3" />
                            <span>{ticket.timeSpentDelivery} min</span>
                          </div>
                          {ticket.zohoTicketId && (
                            <>
                              <span>*</span>
                              <span className="font-mono text-xs">{ticket.zohoTicketId}</span>
                            </>
                          )}
                        </div>

                        {(ticket.status === 'resolved' || ticket.status === 'closed') && (
                          <Button
                            variant="outline"
                            size="sm"
                            onClick={(e) => handleProvideFeedback(e, ticket)}
                          >
                            <MessageSquare className="size-4 mr-2" />
                            Provide Feedback
                          </Button>
                        )}
                      </div>
                    </div>
                  );
                })}
              </div>
            )}
          </CardContent>
        </Card>
      </div>

      {/* Knowledge Base Chat Modal */}
      {showKBChat && currentUser && (
        <KnowledgeBaseChat
          context="General help request from delivery dashboard"
          userRole="delivery"
          userId={currentUser.id}
          onClose={() => setShowKBChat(false)}
        />
      )}

      {/* Feedback Modal */}
      {showFeedbackModal && selectedTicketForFeedback && (
        <FeedbackModal
          ticketId={selectedTicketForFeedback.id}
          ticketNumber={selectedTicketForFeedback.ticketNumber}
          ticketTitle={selectedTicketForFeedback.title}
          userRole="delivery"
          onClose={() => {
            setShowFeedbackModal(false);
            setSelectedTicketForFeedback(null);
          }}
        />
      )}
    </DashboardLayout>
  );
}