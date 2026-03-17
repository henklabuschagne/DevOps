import { useState, useMemo } from 'react';
import { useNavigate } from 'react-router';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Badge } from './ui/badge';
import { Input } from './ui/input';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from './ui/select';
import { DashboardLayout, getAdminNav, getDeliveryNav, getDevOpsNav } from './DashboardLayout';
import { Search, Download, Clock, Ticket as TicketIcon, CheckCircle2, Loader2, BarChart3 } from 'lucide-react';

export function TicketHistory() {
  const navigate = useNavigate();
  const { currentUser, tickets: allTickets, ticketTypes, reads } = useAppStore('currentUser', 'tickets', 'ticketTypes');
  const [searchTerm, setSearchTerm] = useState('');
  const [statusFilter, setStatusFilter] = useState('all');
  const [typeFilter, setTypeFilter] = useState('all');

  if (!currentUser) return null;

  const baseTickets = useMemo(() => {
    if (currentUser.role === 'delivery') return allTickets.filter(t => t.createdBy === currentUser.id);
    if (currentUser.role === 'devops') return allTickets.filter(t => t.assignedTo === currentUser.id);
    return allTickets;
  }, [allTickets, currentUser]);

  const filteredTickets = useMemo(() => {
    let result = baseTickets;
    if (searchTerm) {
      const term = searchTerm.toLowerCase();
      result = result.filter(t =>
        t.title.toLowerCase().includes(term) ||
        t.description.toLowerCase().includes(term) ||
        t.ticketNumber.toLowerCase().includes(term)
      );
    }
    if (statusFilter !== 'all') result = result.filter(t => t.status === statusFilter);
    if (typeFilter !== 'all') result = result.filter(t => t.type === typeFilter);
    return result.sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime());
  }, [baseTickets, searchTerm, statusFilter, typeFilter]);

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

  const totalTime = filteredTickets.reduce((acc, t) => acc + t.timeSpentDelivery + t.timeSpentDevOps, 0);

  const handleTicketClick = (ticketId: string) => {
    if (currentUser.role === 'delivery') navigate(`/delivery/ticket/${ticketId}`);
    else navigate(`/devops/ticket/${ticketId}`);
  };

  const navSections = currentUser.role === 'admin'
    ? getAdminNav()
    : currentUser.role === 'delivery'
      ? getDeliveryNav(0)
      : getDevOpsNav();

  const roleLabel = currentUser.role === 'admin'
    ? 'Administrator'
    : currentUser.role === 'delivery'
      ? 'Delivery Team'
      : 'DevOps Team';

  return (
    <DashboardLayout navSections={navSections} roleLabel={roleLabel}>
      <div className="space-y-6">
        {/* Page Header */}
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl mb-2">Ticket History</h1>
            <p className="text-muted-foreground">
              View and search {currentUser.role === 'admin' ? 'all ' : 'your '}tickets
            </p>
          </div>
          <Button variant="outline">
            <Download className="h-4 w-4 mr-2" />
            Export
          </Button>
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
                  <p className="text-sm text-muted-foreground">Total Tickets</p>
                  <p className="text-2xl font-bold">{filteredTickets.length}</p>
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
                  <p className="text-2xl font-bold">{filteredTickets.filter(t => t.status === 'resolved').length}</p>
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
                  <p className="text-2xl font-bold">{filteredTickets.filter(t => t.status === 'in-progress').length}</p>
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
                  <p className="text-2xl font-bold">{Math.round(totalTime / 60)}h</p>
                </div>
              </div>
            </CardContent>
          </Card>
        </div>

        {/* Filters & Ticket List */}
        <Card>
          <CardHeader>
            <CardTitle>All Tickets</CardTitle>
          </CardHeader>
          <CardContent>
            {/* Filters */}
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4 mb-6">
              <div className="relative">
                <Search className="absolute left-3 top-1/2 -translate-y-1/2 size-4 text-muted-foreground" />
                <Input placeholder="Search tickets..." value={searchTerm} onChange={(e) => setSearchTerm(e.target.value)} className="pl-9" />
              </div>
              <Select value={statusFilter} onValueChange={setStatusFilter}>
                <SelectTrigger><SelectValue /></SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">All Statuses</SelectItem>
                  <SelectItem value="open">Open</SelectItem>
                  <SelectItem value="in-progress">In Progress</SelectItem>
                  <SelectItem value="resolved">Resolved</SelectItem>
                  <SelectItem value="closed">Closed</SelectItem>
                </SelectContent>
              </Select>
              <Select value={typeFilter} onValueChange={setTypeFilter}>
                <SelectTrigger><SelectValue /></SelectTrigger>
                <SelectContent>
                  <SelectItem value="all">All Types</SelectItem>
                  {ticketTypes.map(type => (
                    <SelectItem key={type.id} value={type.id}>{type.name}</SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>

            {/* Tickets */}
            <div className="space-y-3">
              {filteredTickets.length === 0 ? (
                <div className="text-center py-8 text-muted-foreground">No tickets found</div>
              ) : (
                filteredTickets.map(ticket => {
                  const ticketType = reads.getTicketTypeById(ticket.type);
                  return (
                    <div
                      key={ticket.id}
                      className="border rounded-lg p-4 hover:shadow-lg cursor-pointer transition-shadow hover:border-brand-primary"
                      onClick={() => handleTicketClick(ticket.id)}
                    >
                      <div className="flex items-start justify-between mb-2">
                        <div className="flex-1">
                          <div className="flex items-center gap-2 mb-1">
                            <span className="font-mono text-sm text-muted-foreground">{ticket.ticketNumber}</span>
                            <Badge variant="outline" className={getStatusColor(ticket.status)}>{ticket.status}</Badge>
                            <Badge variant="outline" className={getPriorityColor(ticket.priority)}>{ticket.priority}</Badge>
                          </div>
                          <h3 className="mb-1">{ticket.title}</h3>
                        </div>
                      </div>
                      <div className="flex items-center gap-4 text-sm text-muted-foreground">
                        <span>Type: {ticketType?.name}</span>
                        <span>*</span>
                        <span>Created by: {reads.getUserName(ticket.createdBy)}</span>
                        <span>*</span>
                        <span>Assigned to: {reads.getUserName(ticket.assignedTo)}</span>
                        <span>*</span>
                        <div className="flex items-center gap-1">
                          <Clock className="size-3" />
                          {ticket.timeSpentDelivery + ticket.timeSpentDevOps} min
                        </div>
                        <span>*</span>
                        <span>{new Date(ticket.createdAt).toLocaleDateString()}</span>
                      </div>
                    </div>
                  );
                })
              )}
            </div>
          </CardContent>
        </Card>
      </div>
    </DashboardLayout>
  );
}