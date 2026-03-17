// ─── Teams & DevOps Team Management API Layer ─────────────

import { appStore } from '../appStore';
import { mockApiCall, errorResponse } from './config';
import type { ApiResult } from './types';
import type { Team, DevOpsTeamMember, LeaveEntry, RotationConfig } from '../../types';

// ── Teams ──

export async function getTeams(): Promise<ApiResult<Team[]>> {
  return mockApiCall(() => appStore.teams);
}

export async function createTeam(data: Omit<Team, 'id'>): Promise<ApiResult<Team>> {
  if (!data.name.trim()) return errorResponse('VALIDATION_ERROR', 'Team name is required');
  return mockApiCall(() => appStore.createTeam(data));
}

export async function updateTeam(id: string, data: Partial<Team>): Promise<ApiResult<Team>> {
  return mockApiCall(() => {
    const result = appStore.updateTeam(id, data);
    if (!result) throw new Error(`Team ${id} not found`);
    return result;
  });
}

export async function deleteTeam(id: string): Promise<ApiResult<boolean>> {
  return mockApiCall(() => {
    const result = appStore.deleteTeam(id);
    if (!result) throw new Error(`Team ${id} not found`);
    return result;
  });
}

// ── DevOps Team Members ──

export async function getTeamMembers(): Promise<ApiResult<DevOpsTeamMember[]>> {
  return mockApiCall(() => appStore.teamMembers);
}

export async function addTeamMember(data: Omit<DevOpsTeamMember, 'id' | 'addedAt' | 'currentTicketCount'>): Promise<ApiResult<DevOpsTeamMember>> {
  if (!data.name.trim()) return errorResponse('VALIDATION_ERROR', 'Name is required');
  return mockApiCall(() => appStore.addTeamMember(data));
}

export async function updateTeamMember(id: string, data: Partial<DevOpsTeamMember>): Promise<ApiResult<DevOpsTeamMember>> {
  return mockApiCall(() => {
    const result = appStore.updateTeamMember(id, data);
    if (!result) throw new Error(`Team member ${id} not found`);
    return result;
  });
}

export async function deleteTeamMember(id: string): Promise<ApiResult<boolean>> {
  return mockApiCall(() => {
    const result = appStore.deleteTeamMember(id);
    if (!result) throw new Error(`Team member ${id} not found`);
    return result;
  });
}

export async function getNextAssignee(ticketType?: string): Promise<ApiResult<string | null>> {
  return mockApiCall(() => appStore.getNextAssignee(ticketType));
}

// ── Leave Entries ──

export async function getLeaveEntries(): Promise<ApiResult<LeaveEntry[]>> {
  return mockApiCall(() => appStore.leaveEntries);
}

export async function addLeaveEntry(data: Omit<LeaveEntry, 'id' | 'createdAt' | 'status'>): Promise<ApiResult<LeaveEntry>> {
  return mockApiCall(() => appStore.addLeaveEntry(data));
}

export async function updateLeaveEntry(id: string, data: Partial<LeaveEntry>): Promise<ApiResult<LeaveEntry>> {
  return mockApiCall(() => {
    const result = appStore.updateLeaveEntry(id, data);
    if (!result) throw new Error(`Leave entry ${id} not found`);
    return result;
  });
}

export async function deleteLeaveEntry(id: string): Promise<ApiResult<boolean>> {
  return mockApiCall(() => {
    const result = appStore.deleteLeaveEntry(id);
    if (!result) throw new Error(`Leave entry ${id} not found`);
    return result;
  });
}

// ── Rotation Config ──

export async function getRotationConfig(): Promise<ApiResult<RotationConfig>> {
  return mockApiCall(() => appStore.rotationConfig);
}

export async function updateRotationConfig(data: Partial<RotationConfig>): Promise<ApiResult<RotationConfig>> {
  return mockApiCall(() => appStore.updateRotationConfig(data));
}
