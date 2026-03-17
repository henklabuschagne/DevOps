// ─── Centralized Data Store ────────────────────────────────
// Single source of truth for all application state.
// Only the API layer (/lib/api/) and the hook (/hooks/useAppStore.ts) may import this.
// Components NEVER import this file (except for type imports).

import type {
  Ticket, TicketType, TicketField, Comment, User, UserRole,
  Client, Team, DevOpsTeamMember, LeaveEntry, RotationConfig,
  KnowledgeBaseItem, KBInteraction, Feedback, FeedbackStats,
  AppNotification, AuditEntry, Integration, AppSettings, ActivityItem,
} from '../types';

// Re-export types for convenience
export type {
  Ticket, TicketType, TicketField, Comment, User, UserRole,
  Client, Team, DevOpsTeamMember, LeaveEntry, RotationConfig,
  KnowledgeBaseItem, KBInteraction, Feedback, FeedbackStats,
  AppNotification, AuditEntry, Integration, AppSettings, ActivityItem,
};

// ─── Import seed data from existing mockData ───────────────
import {
  mockUsers as seedUsers,
  mockTickets as seedTickets,
  mockTicketTypes as seedTicketTypes,
  mockClients as seedClients,
  mockTeams as seedTeams,
  mockKnowledgeBase as seedKnowledgeBase,
} from '../utils/mockData';

// ─── Subscriber System ─────────────────────────────────────

export type Slice =
  | 'tickets' | 'ticketTypes' | 'users' | 'currentUser'
  | 'clients' | 'teams' | 'teamMembers' | 'leaveEntries' | 'rotationConfig'
  | 'knowledgeBase' | 'kbInteractions'
  | 'feedback' | 'notifications' | 'audit'
  | 'integrations' | 'settings' | 'activity';

type Listener = () => void;

const ALL_SLICES: Slice[] = [
  'tickets', 'ticketTypes', 'users', 'currentUser',
  'clients', 'teams', 'teamMembers', 'leaveEntries', 'rotationConfig',
  'knowledgeBase', 'kbInteractions',
  'feedback', 'notifications', 'audit',
  'integrations', 'settings', 'activity',
];

const subscribers: Record<Slice, Set<Listener>> = {} as any;
ALL_SLICES.forEach(s => { subscribers[s] = new Set(); });

function notify(slice: Slice) {
  persist(slice);
  subscribers[slice].forEach(fn => fn());
}

// ─── localStorage Persistence ──────────────────────────────

const STORAGE_PREFIX = 'devops_store_';

function storageKey(slice: Slice): string {
  return `${STORAGE_PREFIX}${slice}`;
}

function persist(slice: Slice) {
  try {
    const data = getSliceData(slice);
    localStorage.setItem(storageKey(slice), JSON.stringify(data));
  } catch {
    // localStorage quota exceeded or unavailable
  }
}

function hydrateSlice<T>(slice: Slice, fallback: T): T {
  try {
    const raw = localStorage.getItem(storageKey(slice));
    if (!raw) return fallback;
    return JSON.parse(raw) as T;
  } catch {
    return fallback;
  }
}

function getSliceData(slice: Slice): any {
  switch (slice) {
    case 'tickets': return tickets;
    case 'ticketTypes': return ticketTypes;
    case 'users': return users;
    case 'currentUser': return currentUser;
    case 'clients': return clients;
    case 'teams': return teams;
    case 'teamMembers': return teamMembers;
    case 'leaveEntries': return leaveEntries;
    case 'rotationConfig': return rotationConfig;
    case 'knowledgeBase': return knowledgeBase;
    case 'kbInteractions': return kbInteractions;
    case 'feedback': return feedback;
    case 'notifications': return notifications;
    case 'audit': return auditLog;
    case 'integrations': return integrations;
    case 'settings': return settings;
    case 'activity': return activityFeed;
  }
}

// ─── ID Generator ──────────────────────────────────────────

function generateId(): string {
  return Date.now().toString(36) + Math.random().toString(36).slice(2, 8);
}

// ─── Seed Data for Notifications ───────────────────────────

const seedNotifications: AppNotification[] = [
  {
    id: 'n1', type: 'ticket_created', title: 'New Critical Ticket',
    message: 'API Server Slow Response Times (DVOPS-1003) has been created with critical priority.',
    isRead: false, timestamp: '2025-11-24T08:15:00Z', userId: '4', relatedTicketId: '3',
  },
  {
    id: 'n2', type: 'ticket_assigned', title: 'Ticket Assigned to You',
    message: 'You have been assigned DVOPS-1004: Mobile App Build Pipeline Failing.',
    isRead: false, timestamp: '2025-11-24T07:00:00Z', userId: '4', relatedTicketId: '4',
  },
  {
    id: 'n3', type: 'status_changed', title: 'Ticket Resolved',
    message: 'DVOPS-1002: Database Read Access for Analytics Team has been resolved.',
    isRead: true, timestamp: '2025-11-23T10:15:00Z', userId: '3', relatedTicketId: '2',
  },
  {
    id: 'n4', type: 'comment_added', title: 'New Comment on Your Ticket',
    message: 'Alex Rodriguez commented on DVOPS-1001: Deploy Customer Portal v2.1.0.',
    isRead: false, timestamp: '2025-11-23T14:20:00Z', userId: '2', relatedTicketId: '1',
  },
  {
    id: 'n5', type: 'ticket_created', title: 'SSL Certificate Expiring Soon',
    message: 'DVOPS-1005: SSL Certificate Renewal for main domain - expires in 15 days.',
    isRead: false, timestamp: '2025-11-24T10:00:00Z', userId: '301', relatedTicketId: '5',
  },
  {
    id: 'n6', type: 'system', title: 'System Maintenance Scheduled',
    message: 'Scheduled maintenance window on Dec 1, 2025 from 2:00 AM to 4:00 AM EST.',
    isRead: true, timestamp: '2025-11-22T09:00:00Z', userId: 'all',
  },
  {
    id: 'n7', type: 'feedback', title: 'New Feedback Received',
    message: 'Anonymous feedback has been submitted for ticket DVOPS-1000.',
    isRead: false, timestamp: '2025-11-20T14:00:00Z', userId: '1',
  },
];

// ─── Seed Data for Feedback ────────────────────────────────

const seedFeedback: Feedback[] = [
  {
    id: 'fb1', ticketId: '8', ticketNumber: 'DVOPS-1000', ticketTitle: 'Deploy Payment Service v1.5.2',
    rating: 5, category: 'quality', suggestion: 'Excellent deployment process. Very thorough rollback plan.',
    submittedBy: 'delivery', createdAt: '2025-11-19T10:00:00Z', isRead: true, adminNotes: 'Great feedback, shared with team.',
  },
  {
    id: 'fb2', ticketId: '9', ticketNumber: 'DVOPS-999', ticketTitle: 'Database Connection Pool Exhaustion',
    rating: 4, category: 'speed', suggestion: 'Quick response to critical issue. Consider automated monitoring.',
    submittedBy: 'delivery', createdAt: '2025-11-17T09:00:00Z', isRead: true,
  },
  {
    id: 'fb3', ticketId: '7', ticketNumber: 'DVOPS-1007', ticketTitle: 'Firewall Rule for External API Integration',
    rating: 3, category: 'communication', suggestion: 'Would appreciate more updates during implementation.',
    submittedBy: 'delivery', createdAt: '2025-11-23T11:00:00Z', isRead: false,
  },
  {
    id: 'fb4', ticketId: '10', ticketNumber: 'DVOPS-998', ticketTitle: 'VPN Access for Remote Developer',
    rating: 5, category: 'speed', suggestion: 'Very fast turnaround on access request.',
    submittedBy: 'delivery', createdAt: '2025-11-11T10:00:00Z', isRead: true,
  },
  {
    id: 'fb5', ticketId: '2', ticketNumber: 'DVOPS-1002', ticketTitle: 'Database Read Access for Analytics Team',
    rating: 4, category: 'process', suggestion: 'Clear process. Documentation was helpful.',
    submittedBy: 'devops', createdAt: '2025-11-23T16:00:00Z', isRead: false,
  },
];

// ─── Seed Data for Audit Log ───────────────────────────────

const seedAuditLog: AuditEntry[] = [
  {
    id: 'a1', action: 'create', entityType: 'ticket', entityId: '3',
    userId: '2', userName: 'Sarah Johnson',
    details: 'Created ticket DVOPS-1003: API Server Slow Response Times',
    timestamp: '2025-11-24T08:15:00Z',
  },
  {
    id: 'a2', action: 'update', entityType: 'ticket', entityId: '1',
    userId: '4', userName: 'Alex Rodriguez',
    details: 'Updated status from open to in-progress on DVOPS-1001',
    timestamp: '2025-11-23T14:20:00Z', oldValue: 'open', newValue: 'in-progress',
  },
  {
    id: 'a3', action: 'resolve', entityType: 'ticket', entityId: '2',
    userId: '5', userName: 'Emma Williams',
    details: 'Resolved ticket DVOPS-1002: Database Read Access for Analytics Team',
    timestamp: '2025-11-23T10:15:00Z', oldValue: 'in-progress', newValue: 'resolved',
  },
  {
    id: 'a4', action: 'create', entityType: 'user', entityId: '206',
    userId: '1', userName: 'Admin User',
    details: 'Created user Tom Harris (delivery team)',
    timestamp: '2025-11-20T09:00:00Z',
  },
  {
    id: 'a5', action: 'update', entityType: 'settings', entityId: 'system',
    userId: '1', userName: 'Admin User',
    details: 'Updated auto-assign setting to enabled',
    timestamp: '2025-11-19T11:00:00Z',
  },
];

// ─── Seed Data for Integrations ────────────────────────────

const seedIntegrations: Integration[] = [
  {
    id: 'int1', name: 'Zoho Desk', type: 'zoho', enabled: true, status: 'connected',
    config: { apiUrl: 'https://desk.zoho.com/api/v1', orgId: 'YOUR_ORG_ID' },
    lastSync: '2025-11-24T08:00:00Z', createdAt: '2025-06-01T10:00:00Z',
  },
  {
    id: 'int2', name: 'Azure DevOps', type: 'azure-devops', enabled: true, status: 'connected',
    config: { organization: 'your-org', project: 'DevOps-Tickets', pat: 'YOUR_PAT_HERE' },
    lastSync: '2025-11-24T07:30:00Z', createdAt: '2025-07-15T10:00:00Z',
  },
  {
    id: 'int3', name: 'Client SQL Server', type: 'sql-server', enabled: false, status: 'disconnected',
    config: { server: 'client-sql.company.com', database: 'ClientDB', port: 1433 },
    createdAt: '2025-08-01T10:00:00Z',
  },
];

// ─── Seed Data for Activity Feed ───────────────────────────

const seedActivity: ActivityItem[] = [
  {
    id: 'act1', type: 'ticket_created', title: 'New Ticket Created',
    description: 'Sarah Johnson created DVOPS-1003: API Server Slow Response Times',
    userId: '2', userName: 'Sarah Johnson', timestamp: '2025-11-24T08:15:00Z',
  },
  {
    id: 'act2', type: 'status_changed', title: 'Ticket Status Updated',
    description: 'Alex Rodriguez changed DVOPS-1001 status to in-progress',
    userId: '4', userName: 'Alex Rodriguez', timestamp: '2025-11-23T14:20:00Z',
  },
  {
    id: 'act3', type: 'comment_added', title: 'Comment Added',
    description: 'Emma Williams commented on DVOPS-1002',
    userId: '5', userName: 'Emma Williams', timestamp: '2025-11-23T10:15:00Z',
  },
  {
    id: 'act4', type: 'ticket_created', title: 'New Ticket Created',
    description: 'Mike Chen created DVOPS-1004: Mobile App Build Pipeline Failing',
    userId: '3', userName: 'Mike Chen', timestamp: '2025-11-24T07:00:00Z',
  },
  {
    id: 'act5', type: 'ticket_created', title: 'New Ticket Created',
    description: 'Emily Davis created DVOPS-1005: SSL Certificate Renewal',
    userId: '201', userName: 'Emily Davis', timestamp: '2025-11-24T10:00:00Z',
  },
];

// ─── Default Settings ──────────────────────────────────────

const defaultSettings: AppSettings = {
  ticketPrefix: 'DVOPS',
  defaultPriority: 'medium',
  autoAssignEnabled: true,
  emailNotifications: true,
  darkMode: false,
  language: 'en',
  timezone: 'America/New_York',
  ticketCounter: 1010,
};

const defaultRotation: RotationConfig = {
  enabled: true,
  algorithm: 'round-robin',
  respectCapacity: true,
  skipMembersOnLeave: true,
  lastAssignedIndex: -1,
};

// ─── Seed DevOps Team Members ──────────────────────────────

const seedTeamMembers: DevOpsTeamMember[] = [
  { id: 'tm1', userId: '4', name: 'Alex Rodriguez', email: 'alex@company.com', role: 'Senior DevOps Engineer', isActive: true, maxConcurrentTickets: 5, currentTicketCount: 2, specializations: ['AWS', 'Kubernetes', 'CI/CD'], addedAt: '2025-01-01T10:00:00Z' },
  { id: 'tm2', userId: '5', name: 'Emma Williams', email: 'emma@company.com', role: 'DevOps Engineer', isActive: true, maxConcurrentTickets: 4, currentTicketCount: 1, specializations: ['Azure', 'Database', 'Monitoring'], addedAt: '2025-01-01T10:00:00Z' },
  { id: 'tm3', userId: '6', name: 'James Smith', email: 'james@company.com', role: 'Infrastructure Engineer', isActive: true, maxConcurrentTickets: 4, currentTicketCount: 1, specializations: ['Networking', 'Security', 'Infrastructure'], addedAt: '2025-01-01T10:00:00Z' },
  { id: 'tm4', userId: '301', name: 'Chris Thompson', email: 'chris.thompson@company.com', role: 'DevOps Engineer', isActive: true, maxConcurrentTickets: 4, currentTicketCount: 1, specializations: ['SSL', 'DNS', 'Load Balancing'], addedAt: '2025-02-15T10:00:00Z' },
  { id: 'tm5', userId: '302', name: 'Amanda Lee', email: 'amanda.lee@company.com', role: 'DevOps Engineer', isActive: true, maxConcurrentTickets: 4, currentTicketCount: 1, specializations: ['Monitoring', 'Alerting', 'CloudWatch'], addedAt: '2025-02-15T10:00:00Z' },
  { id: 'tm6', userId: '303', name: 'Daniel Park', email: 'daniel.park@company.com', role: 'Network Engineer', isActive: true, maxConcurrentTickets: 3, currentTicketCount: 0, specializations: ['Firewall', 'VPN', 'Network Security'], addedAt: '2025-03-01T10:00:00Z' },
  { id: 'tm7', userId: '304', name: 'Sophia Garcia', email: 'sophia.garcia@company.com', role: 'Database Administrator', isActive: true, maxConcurrentTickets: 3, currentTicketCount: 0, specializations: ['MySQL', 'PostgreSQL', 'Database Migration'], addedAt: '2025-03-01T10:00:00Z' },
  { id: 'tm8', userId: '305', name: 'Ryan Mitchell', email: 'ryan.mitchell@company.com', role: 'Security Engineer', isActive: true, maxConcurrentTickets: 3, currentTicketCount: 0, specializations: ['Security', 'Compliance', 'Vulnerability Management'], addedAt: '2025-04-01T10:00:00Z' },
];

// ─── Seed Leave Entries ────────────────────────────────────

const seedLeaveEntries: LeaveEntry[] = [
  { id: 'le1', userId: '303', startDate: '2025-12-01', endDate: '2025-12-05', leaveType: 'vacation', reason: 'Year-end vacation', status: 'approved', createdAt: '2025-11-15T10:00:00Z', approvedBy: '1', approvedAt: '2025-11-15T11:00:00Z' },
  { id: 'le2', userId: '305', startDate: '2025-11-28', endDate: '2025-11-29', leaveType: 'personal', reason: 'Personal day', status: 'approved', createdAt: '2025-11-20T10:00:00Z', approvedBy: '1', approvedAt: '2025-11-20T11:00:00Z' },
  { id: 'le3', userId: '4', startDate: '2025-12-22', endDate: '2025-12-31', leaveType: 'vacation', reason: 'Holiday break', status: 'pending', createdAt: '2025-11-23T10:00:00Z' },
];

// ─── State ─────────────────────────────────────────────────

let tickets: Ticket[] = hydrateSlice('tickets', seedTickets);
let ticketTypes: TicketType[] = hydrateSlice('ticketTypes', seedTicketTypes);
let users: User[] = hydrateSlice('users', seedUsers);
let currentUser: User | null = hydrateSlice('currentUser', null);
let clients: Client[] = hydrateSlice('clients', seedClients);
let teams: Team[] = hydrateSlice('teams', seedTeams);
let teamMembers: DevOpsTeamMember[] = hydrateSlice('teamMembers', seedTeamMembers);
let leaveEntries: LeaveEntry[] = hydrateSlice('leaveEntries', seedLeaveEntries);
let rotationConfig: RotationConfig = hydrateSlice('rotationConfig', defaultRotation);
let knowledgeBase: KnowledgeBaseItem[] = hydrateSlice('knowledgeBase', seedKnowledgeBase);
let kbInteractions: KBInteraction[] = hydrateSlice('kbInteractions', []);
let feedback: Feedback[] = hydrateSlice('feedback', seedFeedback);
let notifications: AppNotification[] = hydrateSlice('notifications', seedNotifications);
let auditLog: AuditEntry[] = hydrateSlice('audit', seedAuditLog);
let integrations: Integration[] = hydrateSlice('integrations', seedIntegrations);
let settings: AppSettings = hydrateSlice('settings', defaultSettings);
let activityFeed: ActivityItem[] = hydrateSlice('activity', seedActivity);

// ─── CRUD: Tickets ─────────────────────────────────────────

function createTicket(data: Omit<Ticket, 'id' | 'ticketNumber' | 'createdAt' | 'updatedAt' | 'comments' | 'timeSpentDelivery' | 'timeSpentDevOps'>): Ticket {
  settings.ticketCounter++;
  persist('settings');
  const ticket: Ticket = {
    id: generateId(),
    ticketNumber: `${settings.ticketPrefix}-${settings.ticketCounter}`,
    ...data,
    createdAt: new Date().toISOString(),
    updatedAt: new Date().toISOString(),
    comments: [],
    timeSpentDelivery: 0,
    timeSpentDevOps: 0,
  };
  tickets = [...tickets, ticket];
  notify('tickets');

  // Cross-domain: add activity
  addActivity({
    type: 'ticket_created',
    title: 'New Ticket Created',
    description: `${getUserName(data.createdBy)} created ${ticket.ticketNumber}: ${ticket.title}`,
    userId: data.createdBy,
    userName: getUserName(data.createdBy),
  });

  return ticket;
}

function updateTicket(id: string, updates: Partial<Ticket>): Ticket | null {
  const index = tickets.findIndex(t => t.id === id);
  if (index === -1) return null;
  const old = tickets[index];
  tickets[index] = { ...old, ...updates, updatedAt: new Date().toISOString() };
  tickets = [...tickets];
  notify('tickets');

  if (updates.status && updates.status !== old.status) {
    addActivity({
      type: 'status_changed',
      title: 'Status Changed',
      description: `${old.ticketNumber} status changed from ${old.status} to ${updates.status}`,
      userId: currentUser?.id || 'system',
      userName: currentUser?.name || 'System',
    });
  }

  return tickets[index];
}

function deleteTicket(id: string): boolean {
  const before = tickets.length;
  const ticket = tickets.find(t => t.id === id);
  tickets = tickets.filter(t => t.id !== id);
  if (tickets.length < before) {
    // Cross-domain: clean up related notifications and feedback
    notifications = notifications.filter(n => n.relatedTicketId !== id);
    feedback = feedback.filter(f => f.ticketId !== id);
    notify('tickets');
    notify('notifications');
    notify('feedback');

    if (ticket) {
      addAuditEntry({
        action: 'delete', entityType: 'ticket', entityId: id,
        userId: currentUser?.id || 'system', userName: currentUser?.name || 'System',
        details: `Deleted ticket ${ticket.ticketNumber}: ${ticket.title}`,
      });
    }
    return true;
  }
  return false;
}

function addComment(ticketId: string, comment: Omit<Comment, 'id' | 'timestamp'>): Comment | null {
  const index = tickets.findIndex(t => t.id === ticketId);
  if (index === -1) return null;

  const newComment: Comment = {
    ...comment,
    id: generateId(),
    timestamp: new Date().toISOString(),
  };

  const ticket = tickets[index];
  ticket.comments = [...ticket.comments, newComment];
  ticket.updatedAt = new Date().toISOString();

  if (newComment.timeSpent) {
    if (newComment.role === 'delivery') {
      ticket.timeSpentDelivery += newComment.timeSpent;
    } else if (newComment.role === 'devops') {
      ticket.timeSpentDevOps += newComment.timeSpent;
    }
  }

  tickets = [...tickets];
  notify('tickets');

  addActivity({
    type: 'comment_added',
    title: 'Comment Added',
    description: `${newComment.author} commented on ${ticket.ticketNumber}`,
    userId: currentUser?.id || 'system',
    userName: newComment.author,
  });

  return newComment;
}

function updateTicketKBStatus(ticketId: string, kbStatus: 'pending' | 'completed' | 'not-needed', processedBy: string): Ticket | null {
  const index = tickets.findIndex(t => t.id === ticketId);
  if (index === -1) return null;
  tickets[index] = {
    ...tickets[index],
    kbStatus,
    kbProcessedBy: processedBy,
    kbProcessedAt: new Date().toISOString(),
    updatedAt: new Date().toISOString(),
  };
  tickets = [...tickets];
  notify('tickets');
  return tickets[index];
}

// ─── CRUD: Ticket Types ────────────────────────────────────

function createTicketType(data: Omit<TicketType, 'id'>): TicketType {
  const tt: TicketType = { id: generateId(), ...data };
  ticketTypes = [...ticketTypes, tt];
  notify('ticketTypes');
  addAuditEntry({
    action: 'create', entityType: 'ticketType', entityId: tt.id,
    userId: currentUser?.id || 'system', userName: currentUser?.name || 'System',
    details: `Created ticket type: ${tt.name}`,
  });
  return tt;
}

function updateTicketType(id: string, updates: Partial<TicketType>): TicketType | null {
  const index = ticketTypes.findIndex(t => t.id === id);
  if (index === -1) return null;
  ticketTypes[index] = { ...ticketTypes[index], ...updates };
  ticketTypes = [...ticketTypes];
  notify('ticketTypes');
  return ticketTypes[index];
}

function deleteTicketType(id: string): boolean {
  const before = ticketTypes.length;
  ticketTypes = ticketTypes.filter(t => t.id !== id);
  if (ticketTypes.length < before) {
    notify('ticketTypes');
    return true;
  }
  return false;
}

// ─── CRUD: Users ───────────────────────────────────────────

function createUser(data: Omit<User, 'id'>): User {
  const user: User = { id: generateId(), ...data };
  users = [...users, user];
  notify('users');
  addAuditEntry({
    action: 'create', entityType: 'user', entityId: user.id,
    userId: currentUser?.id || 'system', userName: currentUser?.name || 'System',
    details: `Created user: ${user.name} (${user.role})`,
  });
  return user;
}

function updateUser(id: string, updates: Partial<User>): User | null {
  const index = users.findIndex(u => u.id === id);
  if (index === -1) return null;
  users[index] = { ...users[index], ...updates };
  users = [...users];
  notify('users');

  // If updating current user, update that too
  if (currentUser && currentUser.id === id) {
    currentUser = { ...currentUser, ...updates };
    notify('currentUser');
  }
  return users[index];
}

function deleteUser(id: string): boolean {
  const before = users.length;
  users = users.filter(u => u.id !== id);
  if (users.length < before) {
    notify('users');
    return true;
  }
  return false;
}

function setCurrentUser(user: User | null): void {
  currentUser = user;
  notify('currentUser');
}

// ─── CRUD: Clients ─────────────────────────────────────────

function createClient(data: Omit<Client, 'id' | 'createdAt'>): Client {
  const client: Client = {
    id: generateId(),
    ...data,
    createdAt: new Date().toISOString(),
  };
  clients = [...clients, client];
  notify('clients');
  addAuditEntry({
    action: 'create', entityType: 'client', entityId: client.id,
    userId: currentUser?.id || 'system', userName: currentUser?.name || 'System',
    details: `Created client: ${client.name}`,
  });
  return client;
}

function updateClient(id: string, updates: Partial<Client>): Client | null {
  const index = clients.findIndex(c => c.id === id);
  if (index === -1) return null;
  clients[index] = { ...clients[index], ...updates };
  clients = [...clients];
  notify('clients');
  return clients[index];
}

function deleteClient(id: string): boolean {
  const before = clients.length;
  clients = clients.filter(c => c.id !== id);
  if (clients.length < before) {
    notify('clients');
    return true;
  }
  return false;
}

// ─── CRUD: Teams ───────────────────────────────────────────

function createTeam(data: Omit<Team, 'id'>): Team {
  const team: Team = { id: generateId(), ...data };
  teams = [...teams, team];
  notify('teams');
  return team;
}

function updateTeam(id: string, updates: Partial<Team>): Team | null {
  const index = teams.findIndex(t => t.id === id);
  if (index === -1) return null;
  teams[index] = { ...teams[index], ...updates };
  teams = [...teams];
  notify('teams');
  return teams[index];
}

function deleteTeam(id: string): boolean {
  const before = teams.length;
  teams = teams.filter(t => t.id !== id);
  if (teams.length < before) { notify('teams'); return true; }
  return false;
}

// ─── CRUD: DevOps Team Members ─────────────────────────────

function addTeamMember(data: Omit<DevOpsTeamMember, 'id' | 'addedAt' | 'currentTicketCount'>): DevOpsTeamMember {
  const member: DevOpsTeamMember = {
    id: generateId(), ...data,
    addedAt: new Date().toISOString(), currentTicketCount: 0,
  };
  teamMembers = [...teamMembers, member];
  notify('teamMembers');
  return member;
}

function updateTeamMember(id: string, updates: Partial<DevOpsTeamMember>): DevOpsTeamMember | null {
  const index = teamMembers.findIndex(m => m.id === id);
  if (index === -1) return null;
  teamMembers[index] = { ...teamMembers[index], ...updates };
  teamMembers = [...teamMembers];
  notify('teamMembers');
  return teamMembers[index];
}

function deleteTeamMember(id: string): boolean {
  const before = teamMembers.length;
  teamMembers = teamMembers.filter(m => m.id !== id);
  if (teamMembers.length < before) { notify('teamMembers'); return true; }
  return false;
}

function incrementMemberTicketCount(userId: string): void {
  const index = teamMembers.findIndex(m => m.userId === userId);
  if (index !== -1) {
    teamMembers[index] = { ...teamMembers[index], currentTicketCount: teamMembers[index].currentTicketCount + 1 };
    teamMembers = [...teamMembers];
    notify('teamMembers');
  }
}

function decrementMemberTicketCount(userId: string): void {
  const index = teamMembers.findIndex(m => m.userId === userId);
  if (index !== -1 && teamMembers[index].currentTicketCount > 0) {
    teamMembers[index] = { ...teamMembers[index], currentTicketCount: teamMembers[index].currentTicketCount - 1 };
    teamMembers = [...teamMembers];
    notify('teamMembers');
  }
}

// ─── CRUD: Leave Entries ───────────────────────────────────

function addLeaveEntry(data: Omit<LeaveEntry, 'id' | 'createdAt' | 'status'>): LeaveEntry {
  const entry: LeaveEntry = {
    id: generateId(), ...data,
    createdAt: new Date().toISOString(), status: 'pending',
  };
  leaveEntries = [...leaveEntries, entry];
  notify('leaveEntries');
  return entry;
}

function updateLeaveEntry(id: string, updates: Partial<LeaveEntry>): LeaveEntry | null {
  const index = leaveEntries.findIndex(e => e.id === id);
  if (index === -1) return null;
  leaveEntries[index] = { ...leaveEntries[index], ...updates };
  leaveEntries = [...leaveEntries];
  notify('leaveEntries');
  return leaveEntries[index];
}

function deleteLeaveEntry(id: string): boolean {
  const before = leaveEntries.length;
  leaveEntries = leaveEntries.filter(e => e.id !== id);
  if (leaveEntries.length < before) { notify('leaveEntries'); return true; }
  return false;
}

// ─── Rotation Config ───────────────────────────────────────

function updateRotationConfig(updates: Partial<RotationConfig>): RotationConfig {
  rotationConfig = { ...rotationConfig, ...updates };
  notify('rotationConfig');
  return rotationConfig;
}

function getNextAssignee(ticketType?: string): string | null {
  const available = teamMembers.filter(m => {
    if (!m.isActive) return false;
    if (rotationConfig.skipMembersOnLeave) {
      const dateStr = new Date().toISOString().split('T')[0];
      const onLeave = leaveEntries.some(e => {
        if (e.userId !== m.userId || e.status !== 'approved') return false;
        return dateStr >= e.startDate.split('T')[0] && dateStr <= e.endDate.split('T')[0];
      });
      if (onLeave) return false;
    }
    if (rotationConfig.respectCapacity && m.currentTicketCount >= m.maxConcurrentTickets) return false;
    return true;
  });

  if (available.length === 0) {
    const active = teamMembers.filter(m => m.isActive);
    return active.length > 0 ? active[0].userId : null;
  }

  if (rotationConfig.algorithm === 'least-loaded') {
    const sorted = [...available].sort((a, b) => a.currentTicketCount - b.currentTicketCount);
    return sorted[0].userId;
  }

  if (rotationConfig.algorithm === 'specialized' && ticketType) {
    const specialized = available.filter(m =>
      m.specializations.some(s =>
        s.toLowerCase().includes(ticketType.toLowerCase()) ||
        ticketType.toLowerCase().includes(s.toLowerCase())
      )
    );
    if (specialized.length > 0) {
      const sorted = [...specialized].sort((a, b) => a.currentTicketCount - b.currentTicketCount);
      return sorted[0].userId;
    }
  }

  // round-robin
  const nextIndex = (rotationConfig.lastAssignedIndex + 1) % available.length;
  rotationConfig.lastAssignedIndex = nextIndex;
  rotationConfig.lastAssignedAt = new Date().toISOString();
  persist('rotationConfig');
  return available[nextIndex].userId;
}

// ─── CRUD: Knowledge Base ──────────────────────────────────

function addKBItem(data: Omit<KnowledgeBaseItem, 'id'>): KnowledgeBaseItem {
  const item: KnowledgeBaseItem = { id: generateId(), ...data };
  knowledgeBase = [...knowledgeBase, item];
  notify('knowledgeBase');
  return item;
}

function updateKBItem(id: string, updates: Partial<KnowledgeBaseItem>): KnowledgeBaseItem | null {
  const index = knowledgeBase.findIndex(k => k.id === id);
  if (index === -1) return null;
  knowledgeBase[index] = { ...knowledgeBase[index], ...updates };
  knowledgeBase = [...knowledgeBase];
  notify('knowledgeBase');
  return knowledgeBase[index];
}

function deleteKBItem(id: string): boolean {
  const before = knowledgeBase.length;
  knowledgeBase = knowledgeBase.filter(k => k.id !== id);
  if (knowledgeBase.length < before) { notify('knowledgeBase'); return true; }
  return false;
}

// ─── CRUD: KB Interactions ─────────────────────────────────

function addKBInteraction(data: Omit<KBInteraction, 'id' | 'timestamp' | 'helpful'>): KBInteraction {
  const interaction: KBInteraction = {
    id: generateId(), ...data,
    timestamp: new Date().toISOString(), helpful: null,
  };
  kbInteractions = [...kbInteractions, interaction];
  notify('kbInteractions');
  return interaction;
}

function updateKBInteraction(id: string, updates: Partial<KBInteraction>): KBInteraction | null {
  const index = kbInteractions.findIndex(i => i.id === id);
  if (index === -1) return null;
  kbInteractions[index] = { ...kbInteractions[index], ...updates };
  kbInteractions = [...kbInteractions];
  notify('kbInteractions');
  return kbInteractions[index];
}

// ─── CRUD: Feedback ────────────────────────────────────────

function submitFeedback(data: Omit<Feedback, 'id' | 'createdAt' | 'isRead'>): Feedback {
  const fb: Feedback = {
    id: generateId(), ...data,
    createdAt: new Date().toISOString(), isRead: false,
  };
  feedback = [...feedback, fb];
  notify('feedback');

  // Cross-domain: add notification for admins
  addNotification({
    type: 'feedback', title: 'New Feedback Received',
    message: `Anonymous feedback submitted for ${fb.ticketNumber}`,
    userId: 'admin', // all admins
  });

  return fb;
}

function markFeedbackRead(id: string): Feedback | null {
  const index = feedback.findIndex(f => f.id === id);
  if (index === -1) return null;
  feedback[index] = { ...feedback[index], isRead: true };
  feedback = [...feedback];
  notify('feedback');
  return feedback[index];
}

function addFeedbackNotes(id: string, notes: string): Feedback | null {
  const index = feedback.findIndex(f => f.id === id);
  if (index === -1) return null;
  feedback[index] = { ...feedback[index], adminNotes: notes };
  feedback = [...feedback];
  notify('feedback');
  return feedback[index];
}

function deleteFeedback(id: string): boolean {
  const before = feedback.length;
  feedback = feedback.filter(f => f.id !== id);
  if (feedback.length < before) { notify('feedback'); return true; }
  return false;
}

// ─── CRUD: Notifications ───────────────────────────────────

function addNotification(data: Omit<AppNotification, 'id' | 'isRead' | 'timestamp'>): AppNotification {
  const n: AppNotification = {
    id: generateId(), ...data,
    isRead: false, timestamp: new Date().toISOString(),
  };
  notifications = [n, ...notifications];
  notify('notifications');
  return n;
}

function markNotificationRead(id: string): AppNotification | null {
  const index = notifications.findIndex(n => n.id === id);
  if (index === -1) return null;
  notifications[index] = { ...notifications[index], isRead: true };
  notifications = [...notifications];
  notify('notifications');
  return notifications[index];
}

function markAllNotificationsRead(userId?: string): void {
  notifications = notifications.map(n => {
    if (userId && n.userId !== userId && n.userId !== 'all') return n;
    return { ...n, isRead: true };
  });
  notify('notifications');
}

function dismissNotification(id: string): boolean {
  const before = notifications.length;
  notifications = notifications.filter(n => n.id !== id);
  if (notifications.length < before) { notify('notifications'); return true; }
  return false;
}

// ─── CRUD: Audit Log ───────────────────────────────────────

function addAuditEntry(data: Omit<AuditEntry, 'id' | 'timestamp'>): AuditEntry {
  const entry: AuditEntry = {
    id: generateId(), ...data,
    timestamp: new Date().toISOString(),
  };
  auditLog = [entry, ...auditLog];
  notify('audit');
  return entry;
}

// ─── CRUD: Integrations ────────────────────────────────────

function createIntegration(data: Omit<Integration, 'id' | 'createdAt'>): Integration {
  const int: Integration = {
    id: generateId(), ...data,
    createdAt: new Date().toISOString(),
  };
  integrations = [...integrations, int];
  notify('integrations');
  return int;
}

function updateIntegration(id: string, updates: Partial<Integration>): Integration | null {
  const index = integrations.findIndex(i => i.id === id);
  if (index === -1) return null;
  integrations[index] = { ...integrations[index], ...updates };
  integrations = [...integrations];
  notify('integrations');
  return integrations[index];
}

function deleteIntegration(id: string): boolean {
  const before = integrations.length;
  integrations = integrations.filter(i => i.id !== id);
  if (integrations.length < before) { notify('integrations'); return true; }
  return false;
}

// ─── CRUD: Settings ────────────────────────────────────────

function updateSettings(updates: Partial<AppSettings>): AppSettings {
  settings = { ...settings, ...updates };
  notify('settings');
  addAuditEntry({
    action: 'update', entityType: 'settings', entityId: 'system',
    userId: currentUser?.id || 'system', userName: currentUser?.name || 'System',
    details: `Updated settings: ${Object.keys(updates).join(', ')}`,
  });
  return settings;
}

// ─── CRUD: Activity Feed ───────────────────────────────────

function addActivity(data: Omit<ActivityItem, 'id' | 'timestamp'>): ActivityItem {
  const item: ActivityItem = {
    id: generateId(), ...data,
    timestamp: new Date().toISOString(),
  };
  activityFeed = [item, ...activityFeed].slice(0, 100); // keep last 100
  notify('activity');
  return item;
}

// ─── Computed Getters ──────────────────────────────────────

function getUserName(userId: string): string {
  return users.find(u => u.id === userId)?.name || 'Unknown';
}

function getTicketsByUser(userId: string): Ticket[] {
  return tickets.filter(t => t.createdBy === userId || t.assignedTo === userId);
}

function getTicketsByStatus(status: string): Ticket[] {
  return tickets.filter(t => t.status === status);
}

function getTicketsByAssignee(userId: string): Ticket[] {
  return tickets.filter(t => t.assignedTo === userId);
}

function getTicketsByCreator(userId: string): Ticket[] {
  return tickets.filter(t => t.createdBy === userId);
}

function getTicketById(id: string): Ticket | undefined {
  return tickets.find(t => t.id === id);
}

function getTicketTypeById(id: string): TicketType | undefined {
  return ticketTypes.find(t => t.id === id);
}

function getUserById(id: string): User | undefined {
  return users.find(u => u.id === id);
}

function getClientById(id: string): Client | undefined {
  return clients.find(c => c.id === id);
}

function getTeamById(id: string): Team | undefined {
  return teams.find(t => t.id === id);
}

function getTeamMemberByUserId(userId: string): DevOpsTeamMember | undefined {
  return teamMembers.find(m => m.userId === userId);
}

function getNotificationsForUser(userId: string): AppNotification[] {
  return notifications.filter(n => n.userId === userId || n.userId === 'all' || n.userId === 'admin');
}

function getUnreadNotificationCount(userId?: string): number {
  if (!userId) return notifications.filter(n => !n.isRead).length;
  return notifications.filter(n =>
    !n.isRead && (n.userId === userId || n.userId === 'all' || (n.userId === 'admin' && currentUser?.role === 'admin'))
  ).length;
}

function getFeedbackStats(): FeedbackStats {
  if (feedback.length === 0) {
    return { totalFeedback: 0, averageRating: 0, byRole: { delivery: 0, devops: 0 }, byCategory: {}, ratingDistribution: {}, unreadCount: 0 };
  }
  const byRole = {
    delivery: feedback.filter(f => f.submittedBy === 'delivery').length,
    devops: feedback.filter(f => f.submittedBy === 'devops').length,
  };
  const byCategory: Record<string, number> = {};
  feedback.forEach(f => { byCategory[f.category] = (byCategory[f.category] || 0) + 1; });
  const ratingDistribution: Record<number, number> = {};
  feedback.forEach(f => { ratingDistribution[f.rating] = (ratingDistribution[f.rating] || 0) + 1; });
  const totalRating = feedback.reduce((sum, f) => sum + f.rating, 0);
  return {
    totalFeedback: feedback.length,
    averageRating: Math.round((totalRating / feedback.length) * 10) / 10,
    byRole, byCategory, ratingDistribution,
    unreadCount: feedback.filter(f => !f.isRead).length,
  };
}

function getTicketMetrics() {
  const total = tickets.length;
  const open = tickets.filter(t => t.status === 'open').length;
  const inProgress = tickets.filter(t => t.status === 'in-progress').length;
  const resolved = tickets.filter(t => t.status === 'resolved').length;
  const closed = tickets.filter(t => t.status === 'closed').length;
  const avgTimeSpent = total > 0 ? Math.round(tickets.reduce((a, t) => a + t.timeSpentDelivery + t.timeSpentDevOps, 0) / total) : 0;
  return { total, open, inProgress, resolved, closed, avgTimeSpent };
}

function getSimilarKBItems(description: string, typeId: string): KnowledgeBaseItem[] {
  return knowledgeBase
    .filter(kb => kb.ticketType === typeId)
    .sort((a, b) => b.similarity - a.similarity)
    .slice(0, 3);
}

function detectTicketType(description: string): string {
  const lowerDesc = description.toLowerCase();
  const scores = ticketTypes.map(type => {
    const typeKeywords = [...type.description.toLowerCase().split(' '), ...type.name.toLowerCase().split(' ')];
    let score = 0;
    typeKeywords.forEach(kw => { if (lowerDesc.includes(kw)) score++; });
    return { typeId: type.id, score };
  });
  scores.sort((a, b) => b.score - a.score);
  return scores[0]?.score > 0 ? scores[0].typeId : ticketTypes[0]?.id || '1';
}

function isUserOnLeave(userId: string, date: Date = new Date()): boolean {
  const dateStr = date.toISOString().split('T')[0];
  return leaveEntries.some(e => {
    if (e.userId !== userId || e.status !== 'approved') return false;
    return dateStr >= e.startDate.split('T')[0] && dateStr <= e.endDate.split('T')[0];
  });
}

function getKBAnalytics() {
  const total = kbInteractions.length;
  const byRole = {
    delivery: kbInteractions.filter(i => i.userRole === 'delivery').length,
    devops: kbInteractions.filter(i => i.userRole === 'devops').length,
  };
  const preventedTickets = kbInteractions.filter(i => i.preventedTicket).length;
  const helpfulResponses = kbInteractions.filter(i => i.helpful === true).length;
  return { totalQueries: total, queriesByRole: byRole, preventedTickets, helpfulResponses };
}

// ─── Reset to Defaults ─────────────────────────────────────

function resetAllData(): void {
  // Clear all localStorage keys
  ALL_SLICES.forEach(slice => {
    localStorage.removeItem(storageKey(slice));
  });
  // Also clear legacy keys
  ['devops_tickets', 'devops_ticket_types', 'devops_current_user', 'devops_ticket_counter',
   'devops_feedback', 'devops_kb_interactions', 'devops_team_members', 'devops_leave_entries',
   'devops_rotation_config', 'USE_API_MODE', 'accessToken', 'refreshToken'].forEach(key => {
    localStorage.removeItem(key);
  });

  // Reset all state
  tickets = seedTickets;
  ticketTypes = seedTicketTypes;
  users = seedUsers;
  currentUser = null;
  clients = seedClients;
  teams = seedTeams;
  teamMembers = seedTeamMembers;
  leaveEntries = seedLeaveEntries;
  rotationConfig = defaultRotation;
  knowledgeBase = seedKnowledgeBase;
  kbInteractions = [];
  feedback = seedFeedback;
  notifications = seedNotifications;
  auditLog = seedAuditLog;
  integrations = seedIntegrations;
  settings = defaultSettings;
  activityFeed = seedActivity;

  // Notify all slices
  ALL_SLICES.forEach(slice => notify(slice));
}

// ─── Public API ────────────────────────────────────────────

export const appStore = {
  // ── Reactive state (read by hooks) ──
  get tickets() { return tickets; },
  get ticketTypes() { return ticketTypes; },
  get users() { return users; },
  get currentUser() { return currentUser; },
  get clients() { return clients; },
  get teams() { return teams; },
  get teamMembers() { return teamMembers; },
  get leaveEntries() { return leaveEntries; },
  get rotationConfig() { return rotationConfig; },
  get knowledgeBase() { return knowledgeBase; },
  get kbInteractions() { return kbInteractions; },
  get feedback() { return feedback; },
  get notifications() { return notifications; },
  get auditLog() { return auditLog; },
  get integrations() { return integrations; },
  get settings() { return settings; },
  get activityFeed() { return activityFeed; },

  // ── Computed ──
  get unreadNotificationCount() { return notifications.filter(n => !n.isRead).length; },
  get ticketMetrics() { return getTicketMetrics(); },
  get feedbackStats() { return getFeedbackStats(); },
  get kbAnalytics() { return getKBAnalytics(); },
  getUserName,
  getTicketsByUser,
  getTicketsByStatus,
  getTicketsByAssignee,
  getTicketsByCreator,
  getTicketById,
  getTicketTypeById,
  getUserById,
  getClientById,
  getTeamById,
  getTeamMemberByUserId,
  getNotificationsForUser,
  getUnreadNotificationCount,
  getFeedbackStats,
  getTicketMetrics,
  getSimilarKBItems,
  detectTicketType,
  isUserOnLeave,
  getKBAnalytics,
  getNextAssignee,

  // ── Mutations (called by API layer only) ──
  // Tickets
  createTicket,
  updateTicket,
  deleteTicket,
  addComment,
  updateTicketKBStatus,
  // Ticket Types
  createTicketType,
  updateTicketType,
  deleteTicketType,
  // Users
  createUser,
  updateUser,
  deleteUser,
  setCurrentUser,
  // Clients
  createClient,
  updateClient,
  deleteClient,
  // Teams
  createTeam,
  updateTeam,
  deleteTeam,
  // Team Members
  addTeamMember,
  updateTeamMember,
  deleteTeamMember,
  incrementMemberTicketCount,
  decrementMemberTicketCount,
  // Leave
  addLeaveEntry,
  updateLeaveEntry,
  deleteLeaveEntry,
  // Rotation
  updateRotationConfig,
  // KB
  addKBItem,
  updateKBItem,
  deleteKBItem,
  addKBInteraction,
  updateKBInteraction,
  // Feedback
  submitFeedback,
  markFeedbackRead,
  addFeedbackNotes,
  deleteFeedback,
  // Notifications
  addNotification,
  markNotificationRead,
  markAllNotificationsRead,
  dismissNotification,
  // Audit
  addAuditEntry,
  // Integrations
  createIntegration,
  updateIntegration,
  deleteIntegration,
  // Settings
  updateSettings,
  // Activity
  addActivity,
  // Reset
  resetAllData,

  // ── Pub/Sub ──
  subscribe(slice: Slice, listener: Listener): () => void {
    subscribers[slice].add(listener);
    return () => { subscribers[slice].delete(listener); };
  },
};
