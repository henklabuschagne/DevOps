// ─── Admin Section Page ─────────────────────────────────────
// Generic wrapper that renders admin sub-sections inside the
// shared DashboardLayout, driven by a `section` route param.

import { useParams } from 'react-router';
import { DashboardLayout, getAdminNav } from './DashboardLayout';
import { UserManagement } from './UserManagement';
import { ClientManagement } from './ClientManagement';
import { TicketTypeManagement } from './TicketTypeManagement';
import { TicketTimeAnalytics } from './TicketTimeAnalytics';
import { KBProcessing } from './KBProcessing';
import { KBAnalytics } from './KBAnalytics';
import { FeedbackManagement } from './FeedbackManagement';

const SECTION_MAP: Record<string, { title: string; description: string; Component: React.ComponentType }> = {
  users: {
    title: 'User Management',
    description: 'Manage system users and role assignments',
    Component: UserManagement,
  },
  clients: {
    title: 'Client Management',
    description: 'Manage client organizations and contacts',
    Component: ClientManagement,
  },
  'ticket-types': {
    title: 'Ticket Types',
    description: 'Configure ticket types, fields, and how-to guides',
    Component: TicketTypeManagement,
  },
  analytics: {
    title: 'Time Analytics',
    description: 'Review time tracking and performance metrics',
    Component: TicketTimeAnalytics,
  },
  'kb-processing': {
    title: 'KB Processing',
    description: 'Create knowledge base articles from resolved tickets',
    Component: KBProcessing,
  },
  'kb-analytics': {
    title: 'KB Analytics',
    description: 'Knowledge base usage and effectiveness metrics',
    Component: KBAnalytics,
  },
  feedback: {
    title: 'Feedback',
    description: 'Review and manage user feedback submissions',
    Component: FeedbackManagement,
  },
};

export function AdminSectionPage() {
  const { section } = useParams<{ section: string }>();
  const entry = section ? SECTION_MAP[section] : undefined;

  if (!entry) {
    return (
      <DashboardLayout navSections={getAdminNav()} roleLabel="Administrator">
        <div className="flex items-center justify-center py-20">
          <p className="text-muted-foreground">Section not found.</p>
        </div>
      </DashboardLayout>
    );
  }

  const { Component } = entry;

  return (
    <DashboardLayout navSections={getAdminNav()} roleLabel="Administrator">
      <Component />
    </DashboardLayout>
  );
}
