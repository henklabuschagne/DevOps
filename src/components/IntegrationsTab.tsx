import { useState } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Input } from './ui/input';
import { Label } from './ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from './ui/select';
import { Badge } from './ui/badge';
import { Switch } from './ui/switch';
import { Plus, Trash2, RefreshCw, Database, Globe, CheckCircle, AlertTriangle, Loader2 } from 'lucide-react';
import { toast } from 'sonner@2.0.3';

export function IntegrationsTab() {
  const { integrations, actions } = useAppStore('integrations');
  const [selectedId, setSelectedId] = useState('');
  const [isCreating, setIsCreating] = useState(false);
  const [testingId, setTestingId] = useState<string | null>(null);
  const [syncingId, setSyncingId] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);
  const [deletingIds, setDeletingIds] = useState<Set<string>>(new Set());

  // Form state
  const [name, setName] = useState('');
  const [type, setType] = useState<'api' | 'sql'>('api');

  const handleCreate = async () => {
    if (!name.trim()) { toast.error('Name is required'); return; }
    setSaving(true);
    const result = await actions.createIntegration({
      name, type, enabled: false, status: 'disconnected', config: {},
    });
    setSaving(false);
    if (result.success) {
      toast.success('Integration created');
      setIsCreating(false);
      setName('');
    } else toast.error(result.error.message);
  };

  const handleToggle = async (id: string, enabled: boolean) => {
    const result = await actions.updateIntegration(id, { enabled, status: enabled ? 'connected' : 'disconnected' });
    if (result.success) toast.success(enabled ? 'Integration enabled' : 'Integration disabled');
  };

  const handleTest = async (id: string) => {
    setTestingId(id);
    const result = await actions.testIntegrationConnection(id);
    setTestingId(null);
    if (result.success) {
      toast.success(result.data.message);
    } else toast.error(result.error.message);
  };

  const handleSync = async (id: string) => {
    setSyncingId(id);
    const result = await actions.syncIntegration(id);
    setSyncingId(null);
    if (result.success) {
      toast.success(`Synced ${result.data.recordsProcessed} records`);
    } else toast.error(result.error.message);
  };

  const handleDelete = async (id: string) => {
    if (!confirm('Delete this integration?')) return;
    setDeletingIds(prev => new Set(prev).add(id));
    const result = await actions.deleteIntegration(id);
    setDeletingIds(prev => { const next = new Set(prev); next.delete(id); return next; });
    if (result.success) toast.success('Integration deleted');
    else toast.error(result.error.message);
  };

  const getStatusIcon = (status: string) => {
    switch (status) {
      case 'connected': return <CheckCircle className="size-4 text-green-500" />;
      case 'error': return <AlertTriangle className="size-4 text-red-500" />;
      default: return <AlertTriangle className="size-4 text-gray-400" />;
    }
  };

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <p className="text-sm text-muted-foreground">Manage external system connections</p>
        <Button size="sm" onClick={() => setIsCreating(true)}>
          <Plus className="size-4 mr-2" />
          Add Integration
        </Button>
      </div>

      {isCreating && (
        <Card>
          <CardContent className="pt-4">
            <div className="flex items-end gap-4">
              <div className="flex-1 space-y-2">
                <Label>Name</Label>
                <Input value={name} onChange={(e) => setName(e.target.value)} placeholder="Integration name" />
              </div>
              <div className="w-40 space-y-2">
                <Label>Type</Label>
                <Select value={type} onValueChange={(v: any) => setType(v)}>
                  <SelectTrigger><SelectValue /></SelectTrigger>
                  <SelectContent>
                    <SelectItem value="api">API</SelectItem>
                    <SelectItem value="sql">SQL</SelectItem>
                  </SelectContent>
                </Select>
              </div>
              <Button onClick={handleCreate} disabled={saving}>
                {saving && <Loader2 className="size-4 mr-2 animate-spin" />}
                Create
              </Button>
              <Button variant="outline" onClick={() => setIsCreating(false)}>Cancel</Button>
            </div>
          </CardContent>
        </Card>
      )}

      <div className="space-y-3">
        {integrations.map(integration => (
          <Card key={integration.id}>
            <CardContent className="pt-4">
              <div className="flex items-center justify-between">
                <div className="flex items-center gap-4">
                  {integration.type === 'sql' || integration.type === 'sql-server' ? (
                    <Database className="size-5 text-blue-500" />
                  ) : (
                    <Globe className="size-5 text-green-500" />
                  )}
                  <div>
                    <div className="flex items-center gap-2">
                      <p>{integration.name}</p>
                      {getStatusIcon(integration.status)}
                      <Badge variant="outline">{integration.type}</Badge>
                    </div>
                    {integration.lastSync && (
                      <p className="text-xs text-muted-foreground">
                        Last sync: {new Date(integration.lastSync).toLocaleString()}
                      </p>
                    )}
                  </div>
                </div>
                <div className="flex items-center gap-2">
                  <Switch
                    checked={integration.enabled}
                    onCheckedChange={(checked) => handleToggle(integration.id, checked)}
                  />
                  <Button size="sm" variant="outline" onClick={() => handleTest(integration.id)}
                    disabled={testingId === integration.id}>
                    {testingId === integration.id ? <Loader2 className="size-4 animate-spin" /> : 'Test'}
                  </Button>
                  <Button size="sm" variant="outline" onClick={() => handleSync(integration.id)}
                    disabled={syncingId === integration.id || !integration.enabled}>
                    {syncingId === integration.id ? <Loader2 className="size-4 animate-spin" /> : <RefreshCw className="size-4" />}
                  </Button>
                  <Button size="sm" variant="ghost" onClick={() => handleDelete(integration.id)}
                    disabled={deletingIds.has(integration.id)}>
                    {deletingIds.has(integration.id) ? <Loader2 className="size-4 animate-spin" /> : <Trash2 className="size-4 text-destructive" />}
                  </Button>
                </div>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>
    </div>
  );
}
