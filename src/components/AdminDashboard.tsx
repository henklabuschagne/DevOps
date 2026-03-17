import { useNavigate } from 'react-router';
import { Card, CardContent } from './ui/card';
import { Badge } from './ui/badge';
import { useAppStore } from '../hooks/useAppStore';
import { DashboardLayout, getAdminNav } from './DashboardLayout';
import {
  Ticket as TicketIcon, CheckCircle2, AlertTriangle, BarChart3,
  Loader2, Clock, Users, Briefcase, ArrowRight
} from 'lucide-react';
import { Button } from './ui/button';

export function AdminDashboard() {
  const navigate = useNavigate();
  const { currentUser, tickets, ticketTypes, users } = useAppStore('currentUser', 'tickets', 'ticketTypes', 'users');

  if (!currentUser) return null;

  const openCount = tickets.filter(t => t.status === 'open').length;
  const inProgressCount = tickets.filter(t => t.status === 'in-progress').length;
  const resolvedCount = tickets.filter(t => t.status === 'resolved').length;
  const criticalCount = tickets.filter(t => t.priority === 'critical' && t.status !== 'resolved' && t.status !== 'closed').length;
  const deliveryUsers = users.filter(u => u.role === 'delivery').length;
  const devopsUsers = users.filter(u => u.role === 'devops').length;

  return (
    <DashboardLayout
      navSections={getAdminNav()}
      roleLabel="Administrator"
    >
      <div className="space-y-8">
        {/* Page Header */}
        <div>
          <h1 className="text-3xl mb-2">Admin Overview</h1>
          <p className="text-muted-foreground">System-wide metrics and quick access to management tools</p>
        </div>

        {/* KPI Cards */}
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
          <Card>
            <CardContent className="p-6">
              <div className="flex items-center gap-4">
                <div className="p-3 bg-brand-primary-light rounded-lg">
                  <TicketIcon className="w-6 h-6 text-brand-primary" />
                </div>
                <div>
                  <p className="text-sm text-muted-foreground">Total Tickets</p>
                  <p className="text-2xl font-bold">{tickets.length}</p>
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
                  <p className="text-sm text-muted-foreground">Open / In Progress</p>
                  <p className="text-2xl font-bold">{openCount + inProgressCount}</p>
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
                <div className={`p-3 rounded-lg ${criticalCount > 0 ? 'bg-brand-error-light' : 'bg-brand-success-light'}`}>
                  {criticalCount > 0 ? (
                    <AlertTriangle className="w-6 h-6 text-brand-error" />
                  ) : (
                    <CheckCircle2 className="w-6 h-6 text-brand-success" />
                  )}
                </div>
                <div>
                  <p className="text-sm text-muted-foreground">Critical</p>
                  <p className="text-2xl font-bold">{criticalCount}</p>
                </div>
              </div>
            </CardContent>
          </Card>
        </div>

        {/* Quick Access Cards */}
        <div>
          <h2 className="text-xl mb-4">Quick Access</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            <QuickCard
              icon={Users}
              title="User Management"
              description={`${users.length} users (${deliveryUsers} delivery, ${devopsUsers} devops)`}
              onClick={() => navigate('/admin/section/users')}
            />
            <QuickCard
              icon={Briefcase}
              title="Client Management"
              description="Manage client organizations and contacts"
              onClick={() => navigate('/admin/section/clients')}
            />
            <QuickCard
              icon={BarChart3}
              title="Ticket Types"
              description={`${ticketTypes.length} ticket types configured`}
              onClick={() => navigate('/admin/section/ticket-types')}
            />
            <QuickCard
              icon={Clock}
              title="Time Analytics"
              description="Review time tracking and performance"
              onClick={() => navigate('/admin/section/analytics')}
            />
            <QuickCard
              icon={BarChart3}
              title="KB Analytics"
              description="Knowledge base usage metrics"
              onClick={() => navigate('/admin/section/kb-analytics')}
            />
            <QuickCard
              icon={TicketIcon}
              title="Ticket History"
              description="Browse and search all tickets"
              onClick={() => navigate('/admin/history')}
            />
          </div>
        </div>

        {/* Status Breakdown */}
        <div>
          <h2 className="text-xl mb-4">Ticket Breakdown</h2>
          <div className="grid grid-cols-2 md:grid-cols-4 gap-4">
            <StatusCard label="Open" count={openCount} color="bg-brand-primary-light text-brand-primary" />
            <StatusCard label="In Progress" count={inProgressCount} color="bg-brand-warning-light text-brand-warning" />
            <StatusCard label="Resolved" count={resolvedCount} color="bg-brand-success-light text-brand-success" />
            <StatusCard label="Critical" count={criticalCount} color={criticalCount > 0 ? 'bg-brand-error-light text-brand-error' : 'bg-muted text-muted-foreground'} />
          </div>
        </div>
      </div>
    </DashboardLayout>
  );
}

function QuickCard({ icon: Icon, title, description, onClick }: {
  icon: React.ElementType;
  title: string;
  description: string;
  onClick: () => void;
}) {
  return (
    <Card
      className="cursor-pointer hover:shadow-md transition-shadow group"
      onClick={onClick}
    >
      <CardContent className="p-5">
        <div className="flex items-start justify-between">
          <div className="flex items-start gap-3">
            <div className="p-2 bg-brand-primary-light rounded-lg mt-0.5">
              <Icon className="w-5 h-5 text-brand-primary" />
            </div>
            <div>
              <p className="font-medium">{title}</p>
              <p className="text-sm text-muted-foreground mt-1">{description}</p>
            </div>
          </div>
          <ArrowRight className="w-4 h-4 text-muted-foreground group-hover:text-brand-primary transition-colors mt-1" />
        </div>
      </CardContent>
    </Card>
  );
}

function StatusCard({ label, count, color }: { label: string; count: number; color: string }) {
  return (
    <Card>
      <CardContent className="p-4 text-center">
        <Badge className={`${color} mb-2`}>{label}</Badge>
        <p className="text-2xl font-bold">{count}</p>
      </CardContent>
    </Card>
  );
}
