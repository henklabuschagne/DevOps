// ─── API Barrel Export ─────────────────────────────────────

import * as tickets from './tickets';
import * as users from './users';
import * as clients from './clients';
import * as teams from './teams';
import * as ticketTypes from './ticketTypes';
import * as notifications from './notifications';
import * as knowledgeBase from './knowledgeBase';
import * as feedback from './feedback';
import * as audit from './audit';
import * as integrations from './integrations';
import * as settings from './settings';
import * as activity from './activity';

export const api = {
  tickets,
  users,
  clients,
  teams,
  ticketTypes,
  notifications,
  knowledgeBase,
  feedback,
  audit,
  integrations,
  settings,
  activity,
};

export type { ApiResult, ApiError, PaginatedResult } from './types';
export { apiConfig } from './config';
