import { useState } from 'react';
import { useNavigate } from 'react-router';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Input } from './ui/input';
import { Label } from './ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from './ui/select';
import { Badge } from './ui/badge';
import { Switch } from './ui/switch';
import { IntegrationsTab } from './IntegrationsTab';
import { DevOpsIntegrationTab } from './DevOpsIntegrationTab';
import { TeamManagementTab } from './TeamManagementTab';
import { LeaveCalendar } from './LeaveCalendar';
import { DashboardLayout, getAdminNav } from './DashboardLayout';
import { Settings as SettingsIcon, Plug, Users, Calendar, Shield, Globe } from 'lucide-react';
import { toast } from 'sonner@2.0.3';

export function SettingsPage() {
  const navigate = useNavigate();
  const { currentUser, settings, actions } = useAppStore('currentUser', 'settings');
  const [saving, setSaving] = useState(false);

  const handleUpdateSetting = async (key: string, value: any) => {
    setSaving(true);
    const result = await actions.updateSettings({ [key]: value });
    setSaving(false);
    if (result.success) toast.success('Setting updated');
    else toast.error(result.error.message);
  };

  if (!currentUser) return null;

  return (
    <DashboardLayout
      navSections={getAdminNav()}
      roleLabel="Administrator"
    >
      <div className="space-y-6">
        {/* Page Header */}
        <div>
          <h1 className="text-3xl mb-2">System Settings</h1>
          <p className="text-muted-foreground">Configure workflows, integrations, and team management</p>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
          {/* General Settings */}
          <Card className="border-l-4 border-l-brand-primary">
            <CardHeader>
              <CardTitle className="flex items-center gap-2">
                <SettingsIcon className="h-5 w-5 text-brand-primary" />
                General Settings
              </CardTitle>
              <CardDescription>Core system configuration</CardDescription>
            </CardHeader>
            <CardContent className="space-y-6">
              <div className="space-y-4">
                <div className="space-y-2">
                  <Label>Ticket Prefix</Label>
                  <Input
                    value={settings.ticketPrefix}
                    onChange={(e) => handleUpdateSetting('ticketPrefix', e.target.value)}
                  />
                  <p className="text-xs text-muted-foreground">Prefix for ticket numbers (e.g., DVOPS-1001)</p>
                </div>

                <div className="space-y-2">
                  <Label>Default Priority</Label>
                  <Select value={settings.defaultPriority} onValueChange={(v) => handleUpdateSetting('defaultPriority', v)}>
                    <SelectTrigger><SelectValue /></SelectTrigger>
                    <SelectContent>
                      <SelectItem value="low">Low</SelectItem>
                      <SelectItem value="medium">Medium</SelectItem>
                      <SelectItem value="high">High</SelectItem>
                      <SelectItem value="critical">Critical</SelectItem>
                    </SelectContent>
                  </Select>
                </div>
              </div>
            </CardContent>
          </Card>

          {/* Locale Settings */}
          <Card className="border-l-4 border-l-brand-secondary">
            <CardHeader>
              <CardTitle className="flex items-center gap-2">
                <Globe className="h-5 w-5 text-brand-secondary" />
                Locale Settings
              </CardTitle>
              <CardDescription>Language and timezone preferences</CardDescription>
            </CardHeader>
            <CardContent className="space-y-6">
              <div className="space-y-4">
                <div className="space-y-2">
                  <Label>Language</Label>
                  <Select value={settings.language} onValueChange={(v) => handleUpdateSetting('language', v)}>
                    <SelectTrigger><SelectValue /></SelectTrigger>
                    <SelectContent>
                      <SelectItem value="en">English</SelectItem>
                      <SelectItem value="es">Spanish</SelectItem>
                      <SelectItem value="fr">French</SelectItem>
                    </SelectContent>
                  </Select>
                </div>

                <div className="space-y-2">
                  <Label>Timezone</Label>
                  <Select value={settings.timezone} onValueChange={(v) => handleUpdateSetting('timezone', v)}>
                    <SelectTrigger><SelectValue /></SelectTrigger>
                    <SelectContent>
                      <SelectItem value="America/New_York">Eastern Time</SelectItem>
                      <SelectItem value="America/Chicago">Central Time</SelectItem>
                      <SelectItem value="America/Denver">Mountain Time</SelectItem>
                      <SelectItem value="America/Los_Angeles">Pacific Time</SelectItem>
                      <SelectItem value="UTC">UTC</SelectItem>
                    </SelectContent>
                  </Select>
                </div>
              </div>
            </CardContent>
          </Card>
        </div>

        {/* Toggle Settings */}
        <Card className="border-l-4 border-l-brand-success">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Shield className="h-5 w-5 text-brand-success" />
              Automation Settings
            </CardTitle>
            <CardDescription>Configure automatic behaviors</CardDescription>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="flex items-center justify-between p-3 border rounded-lg">
              <div>
                <p className="font-medium text-sm">Auto-Assign Tickets</p>
                <p className="text-xs text-muted-foreground">Automatically assign new tickets to DevOps team members</p>
              </div>
              <Switch
                checked={settings.autoAssignEnabled}
                onCheckedChange={(checked) => handleUpdateSetting('autoAssignEnabled', checked)}
              />
            </div>

            <div className="flex items-center justify-between p-3 border rounded-lg">
              <div>
                <p className="font-medium text-sm">Email Notifications</p>
                <p className="text-xs text-muted-foreground">Send email notifications for ticket updates</p>
              </div>
              <Switch
                checked={settings.emailNotifications}
                onCheckedChange={(checked) => handleUpdateSetting('emailNotifications', checked)}
              />
            </div>
          </CardContent>
        </Card>

        {/* Integrations */}
        <Card className="border-l-4 border-l-brand-primary">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Plug className="h-5 w-5 text-brand-primary" />
              Client Data Integrations
            </CardTitle>
            <CardDescription>Configure connections to external systems for client data</CardDescription>
          </CardHeader>
          <CardContent>
            <IntegrationsTab />
          </CardContent>
        </Card>

        <Card className="border-l-4 border-l-brand-warning">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Plug className="h-5 w-5 text-brand-warning" />
              Ticket Management Integrations
            </CardTitle>
            <CardDescription>Connect to Azure DevOps and Zoho Desk for ticket synchronization</CardDescription>
          </CardHeader>
          <CardContent>
            <DevOpsIntegrationTab />
          </CardContent>
        </Card>

        {/* Team Management */}
        <Card className="border-l-4 border-l-brand-primary">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Users className="h-5 w-5 text-brand-primary" />
              DevOps Team Management
            </CardTitle>
            <CardDescription>Manage team members, capacity, and rotation settings</CardDescription>
          </CardHeader>
          <CardContent>
            <TeamManagementTab />
          </CardContent>
        </Card>

        {/* Leave Calendar */}
        <Card className="border-l-4 border-l-brand-secondary">
          <CardHeader>
            <CardTitle className="flex items-center gap-2">
              <Calendar className="h-5 w-5 text-brand-secondary" />
              Team Leave Calendar
            </CardTitle>
            <CardDescription>Manage team member leave and review requests</CardDescription>
          </CardHeader>
          <CardContent>
            <LeaveCalendar isAdmin={true} />
          </CardContent>
        </Card>
      </div>
    </DashboardLayout>
  );
}
