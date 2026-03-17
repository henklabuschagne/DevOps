import { useState } from 'react';
import { useNavigate } from 'react-router';
import { Button } from './ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { useAppStore } from '../hooks/useAppStore';
import { Shield, Ticket, Code, Loader2 } from 'lucide-react';
import type { UserRole } from '../types';

const ROLE_CARDS: {
  role: UserRole;
  title: string;
  description: string;
  icon: React.ElementType;
  permissions: string[];
}[] = [
  {
    role: 'admin',
    title: 'Administrator',
    description: 'Full system access and configuration',
    icon: Shield,
    permissions: [
      'Manage ticket types and fields',
      'User & client management',
      'View all analytics and audit logs',
      'System settings and integrations',
    ],
  },
  {
    role: 'delivery',
    title: 'Delivery Team',
    description: 'Create and track tickets for DevOps support',
    icon: Ticket,
    permissions: [
      'Create support tickets',
      'AI-powered ticket categorization',
      'Track ticket status and history',
      'Knowledge base access',
    ],
  },
  {
    role: 'devops',
    title: 'DevOps Team',
    description: 'Manage and resolve incoming tickets',
    icon: Code,
    permissions: [
      'View and manage ticket queue',
      'Update ticket status and time tracking',
      'Leave calendar and rotation',
      'Knowledge base processing',
    ],
  },
];

export function LoginPage() {
  const navigate = useNavigate();
  const [loadingRole, setLoadingRole] = useState<UserRole | null>(null);
  const { users, actions } = useAppStore('users');

  const handleRoleLogin = async (role: UserRole) => {
    const user = users.find(u => u.role === role);
    if (!user) return;

    setLoadingRole(role);
    const result = await actions.loginById(user.id);
    setLoadingRole(null);

    if (result.success) {
      const r = result.data.role;
      if (r === 'admin') navigate('/admin');
      else if (r === 'delivery') navigate('/delivery');
      else if (r === 'devops') navigate('/devops');
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center p-4 bg-gradient-to-br from-brand-primary-light to-brand-secondary-light">
      <div className="max-w-5xl w-full">
        {/* Header */}
        <div className="text-center mb-8">
          <h1 className="text-4xl text-brand-main font-bold mb-2">DevOps Ticket Manager</h1>
          <p className="text-muted-foreground">
            Streamline ticket management between delivery and DevOps teams
          </p>
        </div>

        {/* Role Selection Grid */}
        <div className="grid md:grid-cols-3 gap-6">
          {ROLE_CARDS.map((card) => {
            const Icon = card.icon;
            const isLoading = loadingRole === card.role;

            return (
              <Card
                key={card.role}
                className="cursor-pointer hover:shadow-lg transition-shadow border-2 hover:border-brand-primary"
                onClick={() => !loadingRole && handleRoleLogin(card.role)}
              >
                <CardHeader className="text-center">
                  <div className="mx-auto mb-4 w-16 h-16 bg-brand-primary-light rounded-full flex items-center justify-center">
                    <Icon className="w-8 h-8 text-brand-primary" />
                  </div>
                  <CardTitle>{card.title}</CardTitle>
                  <CardDescription>{card.description}</CardDescription>
                </CardHeader>
                <CardContent>
                  <ul className="text-sm text-muted-foreground space-y-2 mb-6">
                    {card.permissions.map((perm, i) => (
                      <li key={i} className="flex items-start gap-2">
                        <span className="text-brand-success mt-0.5">*</span>
                        {perm}
                      </li>
                    ))}
                  </ul>
                  <Button
                    className="w-full"
                    disabled={!!loadingRole}
                    onClick={(e) => {
                      e.stopPropagation();
                      handleRoleLogin(card.role);
                    }}
                  >
                    {isLoading ? (
                      <>
                        <Loader2 className="size-4 mr-2 animate-spin" />
                        Logging in...
                      </>
                    ) : (
                      `Login as ${card.title}`
                    )}
                  </Button>
                </CardContent>
              </Card>
            );
          })}
        </div>

        {/* Info box */}
        <div className="mt-8 p-4 bg-brand-primary-light rounded-lg border border-brand-secondary max-w-2xl mx-auto">
          <p className="text-sm font-medium text-brand-main mb-2">Demo Environment:</p>
          <div className="text-xs text-brand-primary space-y-1">
            <p>All data is stored locally in your browser with mock API simulation.</p>
            <p>Use the Developer Panel (gear icon, bottom-right) to adjust latency, error rates, or reset data.</p>
          </div>
        </div>
      </div>
    </div>
  );
}
