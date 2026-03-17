// ─── User / Auth API Layer ─────────────────────────────────

import { appStore } from '../appStore';
import { mockApiCall, errorResponse } from './config';
import type { ApiResult } from './types';
import type { User } from '../../types';

// POST /api/auth/login
export async function login(email: string, password?: string): Promise<ApiResult<User>> {
  return mockApiCall(() => {
    const user = appStore.users.find(u => u.email === email);
    if (!user) throw new Error('User not found');
    appStore.setCurrentUser(user);
    return user;
  });
}

// POST /api/auth/login-by-id
export async function loginById(userId: string): Promise<ApiResult<User>> {
  return mockApiCall(() => {
    const user = appStore.getUserById(userId);
    if (!user) throw new Error('User not found');
    appStore.setCurrentUser(user);
    return user;
  });
}

// POST /api/auth/logout
export async function logout(): Promise<ApiResult<boolean>> {
  return mockApiCall(() => {
    appStore.setCurrentUser(null);
    return true;
  });
}

// GET /api/auth/me
export async function getCurrentUser(): Promise<ApiResult<User | null>> {
  return mockApiCall(() => appStore.currentUser);
}

// GET /api/users
export async function getUsers(): Promise<ApiResult<User[]>> {
  return mockApiCall(() => appStore.users);
}

// GET /api/users/:id
export async function getUserById(id: string): Promise<ApiResult<User>> {
  return mockApiCall(() => {
    const user = appStore.getUserById(id);
    if (!user) throw new Error(`User ${id} not found`);
    return user;
  });
}

// POST /api/users
export async function createUser(data: Omit<User, 'id'>): Promise<ApiResult<User>> {
  if (!data.name.trim()) return errorResponse('VALIDATION_ERROR', 'Name is required');
  if (!data.email.trim()) return errorResponse('VALIDATION_ERROR', 'Email is required');
  return mockApiCall(() => appStore.createUser(data));
}

// PUT /api/users/:id
export async function updateUser(id: string, data: Partial<User>): Promise<ApiResult<User>> {
  return mockApiCall(() => {
    const result = appStore.updateUser(id, data);
    if (!result) throw new Error(`User ${id} not found`);
    return result;
  });
}

// DELETE /api/users/:id
export async function deleteUser(id: string): Promise<ApiResult<boolean>> {
  return mockApiCall(() => {
    const result = appStore.deleteUser(id);
    if (!result) throw new Error(`User ${id} not found`);
    return result;
  });
}

// GET /api/users/role/:role
export async function getUsersByRole(role: string): Promise<ApiResult<User[]>> {
  return mockApiCall(() => appStore.users.filter(u => u.role === role));
}
