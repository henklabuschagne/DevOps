import { useState } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Input } from './ui/input';
import { Label } from './ui/label';
import { Badge } from './ui/badge';
import { Switch } from './ui/switch';
import { Alert, AlertDescription } from './ui/alert';
import { Tabs, TabsContent, TabsList, TabsTrigger } from './ui/tabs';
import { CheckCircle, AlertTriangle, Loader2, RefreshCw, ExternalLink } from 'lucide-react';
import { toast } from 'sonner@2.0.3';

export function DevOpsIntegrationTab() {
  const { integrations, actions } = useAppStore('integrations');
  const [testingId, setTestingId] = useState<string | null>(null);
  const [syncingId, setSyncingId] = useState<string | null>(null);

  const zohoIntegration = integrations.find(i => i.type === 'zoho');
  const azureIntegration = integrations.find(i => i.type === 'azure-devops');
  const sqlIntegration = integrations.find(i => i.type === 'sql-server');

  const handleToggle = async (id: string, enabled: boolean) => {
    const result = await actions.updateIntegration(id, {
      enabled,
      status: enabled ? 'connected' : 'disconnected',
    });
    if (result.success) toast.success(enabled ? 'Integration enabled' : 'Integration disabled');
    else toast.error(result.error.message);
  };

  const handleTest = async (id: string) => {
    setTestingId(id);
    const result = await actions.testIntegrationConnection(id);
    setTestingId(null);
    if (result.success) toast.success(result.data.message);
    else toast.error(result.error.message);
  };

  const handleSync = async (id: string) => {
    setSyncingId(id);
    const result = await actions.syncIntegration(id);
    setSyncingId(null);
    if (result.success) toast.success(`Synced ${result.data.recordsProcessed} records`);
    else toast.error(result.error.message);
  };

  const getStatusBadge = (status: string) => {
    switch (status) {
      case 'connected': return <Badge className="bg-brand-success-light text-brand-success"><CheckCircle className="size-3 mr-1" />Connected</Badge>;
      case 'error': return <Badge className="bg-brand-error-light text-brand-error"><AlertTriangle className="size-3 mr-1" />Error</Badge>;
      default: return <Badge variant="outline">Disconnected</Badge>;
    }
  };

  const renderIntegrationCard = (integration: typeof integrations[0] | undefined, title: string, description: string) => {
    if (!integration) return (
      <Card>
        <CardContent className="py-8 text-center text-muted-foreground">
          <p>{title} integration not configured</p>
        </CardContent>
      </Card>
    );

    return (
      <Card>
        <CardHeader>
          <div className="flex items-center justify-between">
            <div>
              <CardTitle className="text-base">{integration.name}</CardTitle>
              <CardDescription>{description}</CardDescription>
            </div>
            <div className="flex items-center gap-2">
              {getStatusBadge(integration.status)}
              <Switch
                checked={integration.enabled}
                onCheckedChange={(checked) => handleToggle(integration.id, checked)}
              />
            </div>
          </div>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="grid grid-cols-2 gap-4 text-sm">
            {Object.entries(integration.config).map(([key, value]) => (
              <div key={key}>
                <p className="text-muted-foreground">{key}</p>
                <p className="font-mono text-xs">{key.toLowerCase().includes('pat') || key.toLowerCase().includes('token') ? '••••••••' : String(value)}</p>
              </div>
            ))}
          </div>
          {integration.lastSync && (
            <p className="text-xs text-muted-foreground">
              Last sync: {new Date(integration.lastSync).toLocaleString()}
            </p>
          )}
          <div className="flex gap-2">
            <Button size="sm" variant="outline" onClick={() => handleTest(integration.id)}
              disabled={testingId === integration.id}>
              {testingId === integration.id ? <Loader2 className="size-4 mr-1 animate-spin" /> : <CheckCircle className="size-4 mr-1" />}
              Test Connection
            </Button>
            <Button size="sm" variant="outline" onClick={() => handleSync(integration.id)}
              disabled={syncingId === integration.id || !integration.enabled}>
              {syncingId === integration.id ? <Loader2 className="size-4 mr-1 animate-spin" /> : <RefreshCw className="size-4 mr-1" />}
              Sync Now
            </Button>
          </div>
        </CardContent>
      </Card>
    );
  };

  return (
    <Tabs defaultValue="zoho">
      <TabsList>
        <TabsTrigger value="zoho">Zoho Desk</TabsTrigger>
        <TabsTrigger value="azure">Azure DevOps</TabsTrigger>
        <TabsTrigger value="sql">Client SQL Server</TabsTrigger>
      </TabsList>

      <TabsContent value="zoho" className="space-y-4 mt-4">
        {renderIntegrationCard(zohoIntegration, 'Zoho Desk', 'Sync tickets with Zoho Desk helpdesk system')}
        <Alert>
          <AlertDescription className="text-sm">
            Zoho Desk integration enables bi-directional ticket sync, auto-creation of Zoho tickets, and status synchronization.
            Configure your API credentials in the connection settings.
          </AlertDescription>
        </Alert>
      </TabsContent>

      <TabsContent value="azure" className="space-y-4 mt-4">
        {renderIntegrationCard(azureIntegration, 'Azure DevOps', 'Create and sync work items with Azure DevOps')}
        <Alert>
          <AlertDescription className="text-sm">
            Azure DevOps integration enables automatic work item creation, status sync, and linking between tickets and work items.
          </AlertDescription>
        </Alert>
      </TabsContent>

      <TabsContent value="sql" className="space-y-4 mt-4">
        {renderIntegrationCard(sqlIntegration, 'Client SQL Server', 'Connect to client databases for data lookup')}
        <Alert>
          <AlertDescription className="text-sm">
            Client SQL Server integration allows querying client databases for context during ticket creation and troubleshooting.
          </AlertDescription>
        </Alert>
      </TabsContent>
    </Tabs>
  );
}