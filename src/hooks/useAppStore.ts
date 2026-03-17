// ─── Reactive Hook Layer ───────────────────────────────────
// Bridge between components and the data/API layers.
// Components use this hook for all reads (reactive) and writes (async via API).

import { useState, useEffect, useMemo } from 'react';
import { appStore, type Slice } from '../lib/appStore';
import { api } from '../lib/api';

export function useAppStore(...subscribeTo: Slice[]) {
  // Force re-render when subscribed slices change
  const [, bump] = useState(0);

  useEffect(() => {
    const unsubscribes = subscribeTo.map(slice =>
      appStore.subscribe(slice, () => bump(v => v + 1))
    );
    return () => unsubscribes.forEach(unsub => unsub());
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [subscribeTo.join(',')]);

  // ─── Reactive State (re-renders on change) ───────────
  const state = {
    tickets: appStore.tickets,
    ticketTypes: appStore.ticketTypes,
    users: appStore.users,
    currentUser: appStore.currentUser,
    clients: appStore.clients,
    teams: appStore.teams,
    teamMembers: appStore.teamMembers,
    leaveEntries: appStore.leaveEntries,
    rotationConfig: appStore.rotationConfig,
    knowledgeBase: appStore.knowledgeBase,
    kbInteractions: appStore.kbInteractions,
    feedback: appStore.feedback,
    notifications: appStore.notifications,
    auditLog: appStore.auditLog,
    integrations: appStore.integrations,
    settings: appStore.settings,
    activityFeed: appStore.activityFeed,
    // Computed
    unreadNotificationCount: appStore.unreadNotificationCount,
    ticketMetrics: appStore.ticketMetrics,
    feedbackStats: appStore.feedbackStats,
    kbAnalytics: appStore.kbAnalytics,
  };

  // ─── Sync Read Helpers ───────────────────────────────
  const reads = useMemo(() => ({
    getUserName: (userId: string) => appStore.getUserName(userId),
    getTicketsByUser: (userId: string) => appStore.getTicketsByUser(userId),
    getTicketsByStatus: (status: string) => appStore.getTicketsByStatus(status),
    getTicketsByAssignee: (userId: string) => appStore.getTicketsByAssignee(userId),
    getTicketsByCreator: (userId: string) => appStore.getTicketsByCreator(userId),
    getTicketById: (id: string) => appStore.getTicketById(id),
    getTicketTypeById: (id: string) => appStore.getTicketTypeById(id),
    getUserById: (id: string) => appStore.getUserById(id),
    getClientById: (id: string) => appStore.getClientById(id),
    getTeamById: (id: string) => appStore.getTeamById(id),
    getTeamMemberByUserId: (userId: string) => appStore.getTeamMemberByUserId(userId),
    getNotificationsForUser: (userId: string) => appStore.getNotificationsForUser(userId),
    getUnreadNotificationCount: (userId?: string) => appStore.getUnreadNotificationCount(userId),
    getFeedbackStats: () => appStore.getFeedbackStats(),
    getTicketMetrics: () => appStore.getTicketMetrics(),
    getSimilarKBItems: (desc: string, typeId: string) => appStore.getSimilarKBItems(desc, typeId),
    detectTicketType: (desc: string) => appStore.detectTicketType(desc),
    isUserOnLeave: (userId: string, date?: Date) => appStore.isUserOnLeave(userId, date),
    getKBAnalytics: () => appStore.getKBAnalytics(),
    getNextAssignee: (ticketType?: string) => appStore.getNextAssignee(ticketType),
  }), []);

  // ─── Async Actions (routed through API layer) ───────
  const actions = useMemo(() => ({
    // Tickets
    createTicket: (data: Parameters<typeof api.tickets.createTicket>[0]) =>
      api.tickets.createTicket(data),
    updateTicket: (id: string, data: Parameters<typeof api.tickets.updateTicket>[1]) =>
      api.tickets.updateTicket(id, data),
    deleteTicket: (id: string) => api.tickets.deleteTicket(id),
    addComment: (ticketId: string, data: Parameters<typeof api.tickets.addComment>[1]) =>
      api.tickets.addComment(ticketId, data),
    updateKBStatus: (ticketId: string, status: 'pending' | 'completed' | 'not-needed', processedBy: string) =>
      api.tickets.updateKBStatus(ticketId, status, processedBy),

    // Ticket Types
    createTicketType: (data: Parameters<typeof api.ticketTypes.createTicketType>[0]) =>
      api.ticketTypes.createTicketType(data),
    updateTicketType: (id: string, data: Parameters<typeof api.ticketTypes.updateTicketType>[1]) =>
      api.ticketTypes.updateTicketType(id, data),
    deleteTicketType: (id: string) => api.ticketTypes.deleteTicketType(id),

    // Users / Auth
    login: (email: string) => api.users.login(email),
    loginById: (userId: string) => api.users.loginById(userId),
    logout: () => api.users.logout(),
    createUser: (data: Parameters<typeof api.users.createUser>[0]) =>
      api.users.createUser(data),
    updateUser: (id: string, data: Parameters<typeof api.users.updateUser>[1]) =>
      api.users.updateUser(id, data),
    deleteUser: (id: string) => api.users.deleteUser(id),

    // Clients
    createClient: (data: Parameters<typeof api.clients.createClient>[0]) =>
      api.clients.createClient(data),
    updateClient: (id: string, data: Parameters<typeof api.clients.updateClient>[1]) =>
      api.clients.updateClient(id, data),
    deleteClient: (id: string) => api.clients.deleteClient(id),

    // Teams
    createTeam: (data: Parameters<typeof api.teams.createTeam>[0]) =>
      api.teams.createTeam(data),
    updateTeam: (id: string, data: Parameters<typeof api.teams.updateTeam>[1]) =>
      api.teams.updateTeam(id, data),
    deleteTeam: (id: string) => api.teams.deleteTeam(id),

    // Team Members
    addTeamMember: (data: Parameters<typeof api.teams.addTeamMember>[0]) =>
      api.teams.addTeamMember(data),
    updateTeamMember: (id: string, data: Parameters<typeof api.teams.updateTeamMember>[1]) =>
      api.teams.updateTeamMember(id, data),
    deleteTeamMember: (id: string) => api.teams.deleteTeamMember(id),
    getNextAssignee: (ticketType?: string) => api.teams.getNextAssignee(ticketType),

    // Leave
    addLeaveEntry: (data: Parameters<typeof api.teams.addLeaveEntry>[0]) =>
      api.teams.addLeaveEntry(data),
    updateLeaveEntry: (id: string, data: Parameters<typeof api.teams.updateLeaveEntry>[1]) =>
      api.teams.updateLeaveEntry(id, data),
    deleteLeaveEntry: (id: string) => api.teams.deleteLeaveEntry(id),

    // Rotation
    updateRotationConfig: (data: Parameters<typeof api.teams.updateRotationConfig>[0]) =>
      api.teams.updateRotationConfig(data),

    // Knowledge Base
    addKBItem: (data: Parameters<typeof api.knowledgeBase.addKBItem>[0]) =>
      api.knowledgeBase.addKBItem(data),
    updateKBItem: (id: string, data: Parameters<typeof api.knowledgeBase.updateKBItem>[1]) =>
      api.knowledgeBase.updateKBItem(id, data),
    deleteKBItem: (id: string) => api.knowledgeBase.deleteKBItem(id),
    addKBInteraction: (data: Parameters<typeof api.knowledgeBase.addInteraction>[0]) =>
      api.knowledgeBase.addInteraction(data),
    updateKBInteraction: (id: string, data: Parameters<typeof api.knowledgeBase.updateInteraction>[1]) =>
      api.knowledgeBase.updateInteraction(id, data),

    // Feedback
    submitFeedback: (data: Parameters<typeof api.feedback.submitFeedback>[0]) =>
      api.feedback.submitFeedback(data),
    markFeedbackRead: (id: string) => api.feedback.markFeedbackRead(id),
    addFeedbackNotes: (id: string, notes: string) =>
      api.feedback.addFeedbackNotes(id, notes),
    deleteFeedback: (id: string) => api.feedback.deleteFeedback(id),

    // Notifications
    addNotification: (data: Parameters<typeof api.notifications.addNotification>[0]) =>
      api.notifications.addNotification(data),
    markNotificationRead: (id: string) => api.notifications.markNotificationRead(id),
    markAllNotificationsRead: (userId?: string) => api.notifications.markAllRead(userId),
    dismissNotification: (id: string) => api.notifications.dismissNotification(id),

    // Integrations
    createIntegration: (data: Parameters<typeof api.integrations.createIntegration>[0]) =>
      api.integrations.createIntegration(data),
    updateIntegration: (id: string, data: Parameters<typeof api.integrations.updateIntegration>[1]) =>
      api.integrations.updateIntegration(id, data),
    deleteIntegration: (id: string) => api.integrations.deleteIntegration(id),
    testIntegrationConnection: (id: string) => api.integrations.testConnection(id),
    syncIntegration: (id: string) => api.integrations.syncIntegration(id),

    // Settings
    updateSettings: (data: Parameters<typeof api.settings.updateSettings>[0]) =>
      api.settings.updateSettings(data),

    // Activity (fire-and-forget typically)
    addActivity: (data: Parameters<typeof api.activity.addActivity>[0]) =>
      api.activity.addActivity(data),

    // Audit (fire-and-forget typically)
    addAuditEntry: (data: Parameters<typeof api.audit.addAuditEntry>[0]) =>
      api.audit.addAuditEntry(data),

    // System
    resetAllData: () => api.settings.resetAllData(),
  }), []);

  return {
    ...state,
    reads,
    actions,
  };
}

// Re-export Slice type for convenience
export type { Slice } from '../lib/appStore';