// ─── Shared Type Definitions ───────────────────────────────
// All entity interfaces used across the application

// ─── Ticket System ─────────────────────────────────────────

export interface TicketField {
  id: string;
  name: string;
  type: 'text' | 'textarea' | 'select' | 'number' | 'date';
  required: boolean;
  options?: string[];
}

export interface TicketType {
  id: string;
  name: string;
  description: string;
  fields: TicketField[];
  howTo: string;
}

export interface Comment {
  id: string;
  author: string;
  role: string;
  text: string;
  timestamp: string;
  timeSpent?: number;
}

export interface Ticket {
  id: string;
  ticketNumber: string;
  type: string;
  title: string;
  description: string;
  status: 'open' | 'in-progress' | 'resolved' | 'closed';
  priority: 'low' | 'medium' | 'high' | 'critical';
  createdBy: string;
  assignedTo: string;
  createdAt: string;
  updatedAt: string;
  fieldData: Record<string, any>;
  timeSpentDelivery: number;
  timeSpentDevOps: number;
  comments: Comment[];
  zohoTicketId?: string;
  kbStatus?: 'pending' | 'completed' | 'not-needed';
  kbProcessedBy?: string;
  kbProcessedAt?: string;
}

// ─── Users & Auth ──────────────────────────────────────────

export type UserRole = 'admin' | 'delivery' | 'devops';

export interface User {
  id: string;
  name: string;
  email: string;
  role: UserRole;
}

// ─── Clients ───────────────────────────────────────────────

export interface Client {
  id: string;
  name: string;
  contactPerson: string;
  email: string;
  phone: string;
  status: 'active' | 'inactive';
  createdAt: string;
}

// ─── Teams ─────────────────────────────────────────────────

export interface Team {
  id: string;
  name: string;
  members: string[];
  lead: string;
  availability: string;
}

export interface DevOpsTeamMember {
  id: string;
  userId: string;
  name: string;
  email: string;
  role: string;
  isActive: boolean;
  maxConcurrentTickets: number;
  currentTicketCount: number;
  specializations: string[];
  addedAt: string;
}

export interface LeaveEntry {
  id: string;
  userId: string;
  startDate: string;
  endDate: string;
  leaveType: 'vacation' | 'sick' | 'personal' | 'other';
  reason?: string;
  status: 'pending' | 'approved' | 'rejected';
  createdAt: string;
  approvedBy?: string;
  approvedAt?: string;
}

export interface RotationConfig {
  enabled: boolean;
  algorithm: 'round-robin' | 'least-loaded' | 'specialized';
  respectCapacity: boolean;
  skipMembersOnLeave: boolean;
  lastAssignedIndex: number;
  lastAssignedAt?: string;
}

// ─── Knowledge Base ────────────────────────────────────────

export interface KnowledgeBaseItem {
  id: string;
  title: string;
  solution: string;
  ticketType: string;
  similarity: number;
}

export interface KBInteraction {
  id: string;
  userId: string;
  userRole: 'delivery' | 'devops';
  context: string;
  query: string;
  timestamp: string;
  ticketType?: string;
  ticketId?: string;
  preventedTicket: boolean;
  helpful: boolean | null;
}

// ─── Feedback ──────────────────────────────────────────────

export interface Feedback {
  id: string;
  ticketId: string;
  ticketNumber: string;
  ticketTitle: string;
  rating: 1 | 2 | 3 | 4 | 5;
  category: 'process' | 'communication' | 'speed' | 'quality' | 'other';
  suggestion: string;
  submittedBy: 'delivery' | 'devops';
  createdAt: string;
  isRead: boolean;
  adminNotes?: string;
}

export interface FeedbackStats {
  totalFeedback: number;
  averageRating: number;
  byRole: { delivery: number; devops: number };
  byCategory: Record<string, number>;
  ratingDistribution: Record<number, number>;
  unreadCount: number;
}

// ─── Notifications ─────────────────────────────────────────

export interface AppNotification {
  id: string;
  type: 'ticket_created' | 'ticket_updated' | 'ticket_assigned' | 'comment_added' | 'status_changed' | 'system' | 'feedback';
  title: string;
  message: string;
  isRead: boolean;
  timestamp: string;
  userId: string;
  relatedTicketId?: string;
  relatedEntityType?: string;
  relatedEntityId?: string;
}

// ─── Audit Trail ───────────────────────────────────────────

export interface AuditEntry {
  id: string;
  action: string;
  entityType: 'ticket' | 'user' | 'client' | 'team' | 'ticketType' | 'knowledgeBase' | 'settings' | 'integration' | 'feedback';
  entityId: string;
  userId: string;
  userName: string;
  details: string;
  timestamp: string;
  oldValue?: string;
  newValue?: string;
}

// ─── Integrations ──────────────────────────────────────────

export interface Integration {
  id: string;
  name: string;
  type: 'zoho' | 'azure-devops' | 'sql-server' | 'api' | 'sql';
  enabled: boolean;
  status: 'connected' | 'disconnected' | 'error';
  config: Record<string, any>;
  lastSync?: string;
  createdAt: string;
}

// ─── Settings / Preferences ────────────────────────────────

export interface AppSettings {
  ticketPrefix: string;
  defaultPriority: string;
  autoAssignEnabled: boolean;
  emailNotifications: boolean;
  darkMode: boolean;
  language: string;
  timezone: string;
  ticketCounter: number;
}

// ─── Activity Feed ─────────────────────────────────────────

export interface ActivityItem {
  id: string;
  type: 'ticket_created' | 'ticket_updated' | 'comment_added' | 'status_changed' | 'user_login' | 'system';
  title: string;
  description: string;
  userId: string;
  userName: string;
  timestamp: string;
  metadata?: Record<string, any>;
}
