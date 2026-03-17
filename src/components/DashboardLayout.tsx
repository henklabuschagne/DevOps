// ─── Shared Dashboard Layout (Sidebar + Main) ─────────────
// Implements UI.md Section 7: Layout Architecture
// Sidebar (w-64, white, left) + scrollable main content (p-8)

import { useState, type ReactNode } from 'react';
import { useNavigate, useLocation } from 'react-router';
import { useAppStore } from '../hooks/useAppStore';
import { Badge } from './ui/badge';
import { UserProfileSwitcher } from './UserProfileSwitcher';
import { NotificationCenter } from './NotificationCenter';
import {
  LayoutDashboard, Ticket, History, Plus, Settings, LogOut,
  Users, Briefcase, FileText, BarChart3, MessageSquare,
  Bell, Activity, Shield, Code, Clock, CheckCircle2,
  Calendar, BookOpen, Plug, ClipboardList
} from 'lucide-react';

export interface NavItem {
  label: string;
  icon: React.ElementType;
  path: string;
  badge?: number;
}

export interface NavSection {
  title?: string;
  items: NavItem[];
}

interface DashboardLayoutProps {
  children: ReactNode;
  navSections: NavSection[];
  roleLabel: string;
}

export function DashboardLayout({ children, navSections, roleLabel }: DashboardLayoutProps) {
  const navigate = useNavigate();
  const location = useLocation();
  const { currentUser, unreadNotificationCount, actions } = useAppStore('currentUser', 'notifications');
  const [showNotifications, setShowNotifications] = useState(false);

  const handleLogout = async () => {
    await actions.logout();
    navigate('/login');
  };

  const isActive = (path: string) => {
    if (path === location.pathname) return true;
    // Match exact for index routes, prefix for sub-routes
    if (path !== '/' && location.pathname.startsWith(path) && path.length > 1) return true;
    return false;
  };

  if (!currentUser) return null;

  return (
    <div className="flex h-screen bg-background">
      {/* ── Sidebar ────────────────────────────────────── */}
      <aside className="w-64 bg-white h-screen flex flex-col border-r border-border shrink-0">
        {/* Brand Header */}
        <div className="p-6 border-b border-border">
          <h1 className="text-xl text-brand-main font-semibold">DevOps Tickets</h1>
          <p className="text-sm text-muted-foreground mt-1">{currentUser.name}</p>
          <Badge variant="outline" className="mt-2 text-xs capitalize">
            {roleLabel}
          </Badge>
        </div>

        {/* Navigation */}
        <nav className="flex-1 p-4 overflow-y-auto space-y-1">
          {navSections.map((section, sIdx) => (
            <div key={sIdx}>
              {sIdx > 0 && <div className="my-4 border-t border-border" />}
              {section.title && (
                <p className="text-xs text-muted-foreground px-4 py-2 uppercase tracking-wider font-medium">
                  {section.title}
                </p>
              )}
              <div className="space-y-1">
                {section.items.map((item) => {
                  const Icon = item.icon;
                  const active = isActive(item.path);
                  return (
                    <button
                      key={item.path}
                      onClick={() => navigate(item.path)}
                      className={`w-full flex items-center gap-3 px-4 py-3 rounded-lg text-sm transition-colors ${
                        active
                          ? 'bg-brand-primary-light text-brand-primary font-medium'
                          : 'text-foreground/80 hover:bg-muted hover:text-foreground'
                      }`}
                    >
                      <Icon className={`w-5 h-5 ${active ? 'text-brand-primary' : 'text-muted-foreground'}`} />
                      <span className="flex-1 text-left">{item.label}</span>
                      {item.badge !== undefined && item.badge > 0 && (
                        <Badge variant="destructive" className="text-[10px] h-5 px-1.5">
                          {item.badge}
                        </Badge>
                      )}
                    </button>
                  );
                })}
              </div>
            </div>
          ))}
        </nav>

        {/* Bottom Actions */}
        <div className="p-4 border-t border-border space-y-1">
          <button
            onClick={() => setShowNotifications(true)}
            className="w-full flex items-center gap-3 px-4 py-3 rounded-lg text-sm text-foreground/80 hover:bg-muted hover:text-foreground transition-colors"
          >
            <Bell className="w-5 h-5 text-muted-foreground" />
            <span className="flex-1 text-left">Notifications</span>
            {unreadNotificationCount > 0 && (
              <Badge variant="destructive" className="text-[10px] h-5 px-1.5">
                {unreadNotificationCount}
              </Badge>
            )}
          </button>
          <div className="px-2 py-1">
            <UserProfileSwitcher />
          </div>
          <button
            onClick={handleLogout}
            className="w-full flex items-center gap-3 px-4 py-3 rounded-lg text-sm text-foreground/80 hover:text-foreground hover:bg-muted transition-colors"
          >
            <LogOut className="w-5 h-5 text-muted-foreground" />
            <span className="flex-1 text-left">Logout</span>
          </button>
        </div>
      </aside>

      {/* ── Main Content ───────────────────────────────── */}
      <main className="flex-1 overflow-y-auto">
        <div className="p-8">
          {children}
        </div>
      </main>

      {/* Notification Panel (overlay) */}
      {showNotifications && (
        <div className="fixed inset-0 z-50 flex justify-end">
          <div className="absolute inset-0 bg-black/20" onClick={() => setShowNotifications(false)} />
          <div className="relative w-full max-w-md bg-background shadow-xl border-l border-border overflow-y-auto">
            <NotificationCenter onClose={() => setShowNotifications(false)} />
          </div>
        </div>
      )}
    </div>
  );
}

// ─── Nav config helpers per role ──────────────────────────

export function getDeliveryNav(unreadCount: number): NavSection[] {
  return [
    {
      title: 'Dashboard',
      items: [
        { label: 'My Dashboard', icon: LayoutDashboard, path: '/delivery' },
        { label: 'Create Ticket', icon: Plus, path: '/delivery/create' },
        { label: 'Ticket History', icon: History, path: '/delivery/history' },
      ],
    },
  ];
}

export function getDevOpsNav(): NavSection[] {
  return [
    {
      title: 'Dashboard',
      items: [
        { label: 'My Queue', icon: LayoutDashboard, path: '/devops' },
        { label: 'Ticket History', icon: History, path: '/devops/history' },
      ],
    },
  ];
}

export function getAdminNav(): NavSection[] {
  return [
    {
      title: 'Dashboard',
      items: [
        { label: 'Overview', icon: LayoutDashboard, path: '/admin' },
        { label: 'Ticket History', icon: History, path: '/admin/history' },
      ],
    },
    {
      title: 'Management',
      items: [
        { label: 'Users', icon: Users, path: '/admin/section/users' },
        { label: 'Clients', icon: Briefcase, path: '/admin/section/clients' },
        { label: 'Ticket Types', icon: ClipboardList, path: '/admin/section/ticket-types' },
      ],
    },
    {
      title: 'Knowledge Base',
      items: [
        { label: 'KB Processing', icon: BookOpen, path: '/admin/section/kb-processing' },
        { label: 'KB Analytics', icon: BarChart3, path: '/admin/section/kb-analytics' },
      ],
    },
    {
      title: 'Insights',
      items: [
        { label: 'Time Analytics', icon: Clock, path: '/admin/section/analytics' },
        { label: 'Feedback', icon: MessageSquare, path: '/admin/section/feedback' },
      ],
    },
    {
      title: 'System',
      items: [
        { label: 'Settings', icon: Settings, path: '/admin/settings' },
      ],
    },
  ];
}