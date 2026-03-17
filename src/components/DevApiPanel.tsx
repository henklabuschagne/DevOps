// ─── Developer API Panel ───────────────────────────────────
// Shows data persistence controls, API configuration toggles,
// latency/error-rate sliders, and store data counts.
// Visible in development mode via a floating toggle.

import { useState, useCallback } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { apiConfig } from '../lib/api';
import { Button } from './ui/button';
import { Card, CardContent, CardHeader, CardTitle } from './ui/card';
import { Badge } from './ui/badge';
import { Label } from './ui/label';
import { Input } from './ui/input';
import { Switch } from './ui/switch';
import { Slider } from './ui/slider';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from './ui/select';
import {
  Settings2, Database, RefreshCw, ChevronDown, Wifi, WifiOff,
  Zap, AlertTriangle, Download, Upload, Trash2, Copy, CheckCircle,
} from 'lucide-react';
import { toast } from 'sonner@2.0.3';

export function DevApiPanel() {
  const [isOpen, setIsOpen] = useState(false);
  const [isResetting, setIsResetting] = useState(false);
  const [showConfirm, setShowConfirm] = useState(false);
  const [copied, setCopied] = useState(false);

  // Force re-render when config changes (apiConfig is mutable)
  const [, setTick] = useState(0);
  const forceUpdate = useCallback(() => setTick(t => t + 1), []);

  const { tickets, users, clients, teams, ticketTypes, feedback, notifications, knowledgeBase, auditLog, integrations, activityFeed, teamMembers, leaveEntries, actions } = useAppStore(
    'tickets', 'users', 'clients', 'teams', 'ticketTypes', 'feedback', 'notifications', 'knowledgeBase', 'audit', 'integrations', 'activity', 'teamMembers', 'leaveEntries'
  );

  const handleReset = async () => {
    setIsResetting(true);
    await actions.resetAllData();
    setShowConfirm(false);
    setIsResetting(false);
    window.location.reload();
  };

  const toggleApiMode = (useReal: boolean) => {
    apiConfig.useRealApi = useReal;
    forceUpdate();
    toast.success(useReal ? 'Switched to Real API mode' : 'Switched to Mock Data mode');
  };

  const toggleLatency = (enabled: boolean) => {
    apiConfig.simulateLatency = enabled;
    forceUpdate();
  };

  const setLatencyRange = (values: number[]) => {
    apiConfig.minLatency = values[0];
    apiConfig.maxLatency = values[1];
    forceUpdate();
  };

  const setErrorRate = (values: number[]) => {
    apiConfig.errorRate = values[0] / 100;
    forceUpdate();
  };

  const setBaseUrl = (url: string) => {
    apiConfig.baseUrl = url;
    forceUpdate();
  };

  const handleExportStore = () => {
    const storeData: Record<string, any> = {};
    const prefix = 'devops_store_';
    for (let i = 0; i < localStorage.length; i++) {
      const key = localStorage.key(i);
      if (key?.startsWith(prefix)) {
        try {
          storeData[key.replace(prefix, '')] = JSON.parse(localStorage.getItem(key) || '');
        } catch { /* skip */ }
      }
    }
    const blob = new Blob([JSON.stringify(storeData, null, 2)], { type: 'application/json' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `devops-store-${new Date().toISOString().split('T')[0]}.json`;
    a.click();
    URL.revokeObjectURL(url);
    toast.success('Store data exported');
  };

  const handleCopyStoreStats = () => {
    const stats = [
      `Tickets: ${tickets.length}`,
      `Users: ${users.length}`,
      `Clients: ${clients.length}`,
      `Teams: ${teams.length}`,
      `Team Members: ${teamMembers.length}`,
      `Leave Entries: ${leaveEntries.length}`,
      `Ticket Types: ${ticketTypes.length}`,
      `KB Items: ${knowledgeBase.length}`,
      `Feedback: ${feedback.length}`,
      `Notifications: ${notifications.length}`,
      `Audit Entries: ${auditLog.length}`,
      `Integrations: ${integrations.length}`,
      `Activity Items: ${activityFeed.length}`,
      `---`,
      `API Mode: ${apiConfig.useRealApi ? 'Real' : 'Mock'}`,
      `Base URL: ${apiConfig.baseUrl}`,
      `Latency: ${apiConfig.simulateLatency ? `${apiConfig.minLatency}-${apiConfig.maxLatency}ms` : 'Off'}`,
      `Error Rate: ${(apiConfig.errorRate * 100).toFixed(0)}%`,
    ].join('\n');
    navigator.clipboard.writeText(stats);
    setCopied(true);
    setTimeout(() => setCopied(false), 2000);
    toast.success('Stats copied to clipboard');
  };

  const totalRecords = tickets.length + users.length + clients.length + teams.length
    + ticketTypes.length + knowledgeBase.length + feedback.length
    + notifications.length + auditLog.length + integrations.length
    + activityFeed.length + teamMembers.length + leaveEntries.length;

  if (!isOpen) {
    return (
      <button
        onClick={() => setIsOpen(true)}
        className="fixed bottom-4 right-4 z-50 bg-brand-main text-white p-3 rounded-full shadow-lg hover:bg-brand-main-light transition-colors"
        title="Developer Panel"
      >
        <Settings2 className="w-5 h-5" />
      </button>
    );
  }

  return (
    <div className="fixed bottom-4 right-4 z-50 w-96 max-h-[85vh] overflow-y-auto">
      <Card className="shadow-2xl border-gray-300">
        <CardHeader className="pb-2 sticky top-0 bg-white z-10 rounded-t-lg">
          <div className="flex items-center justify-between">
            <CardTitle className="flex items-center gap-2 text-sm">
              <Settings2 className="w-4 h-4" />
              Dev API Panel
              <Badge variant="outline" className="text-[10px] ml-1">
                {totalRecords} records
              </Badge>
            </CardTitle>
            <button onClick={() => setIsOpen(false)} className="text-gray-400 hover:text-gray-600">
              <ChevronDown className="w-4 h-4" />
            </button>
          </div>
        </CardHeader>
        <CardContent className="space-y-5 text-xs">

          {/* ── API Mode Toggle ─────────────────────────── */}
          <div className="space-y-3">
            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2">
                {apiConfig.useRealApi
                  ? <Wifi className="w-4 h-4 text-green-500" />
                  : <WifiOff className="w-4 h-4 text-orange-500" />}
                <span className="text-sm">API Mode</span>
              </div>
              <div className="flex items-center gap-2">
                <span className={`text-xs ${!apiConfig.useRealApi ? 'text-orange-600' : 'text-muted-foreground'}`}>Mock</span>
                <Switch
                  checked={apiConfig.useRealApi}
                  onCheckedChange={toggleApiMode}
                />
                <span className={`text-xs ${apiConfig.useRealApi ? 'text-brand-success' : 'text-muted-foreground'}`}>Live</span>
              </div>
            </div>

            {apiConfig.useRealApi && (
              <div className="space-y-1.5 pl-6">
                <Label className="text-xs text-muted-foreground">Base URL</Label>
                <Input
                  value={apiConfig.baseUrl}
                  onChange={(e) => setBaseUrl(e.target.value)}
                  className="h-7 text-xs font-mono"
                  placeholder="http://localhost:5000/api"
                />
              </div>
            )}
          </div>

          {/* ── Latency Simulation ──────────────────────── */}
          {!apiConfig.useRealApi && (
            <div className="space-y-3 border-t pt-3">
              <div className="flex items-center justify-between">
                <div className="flex items-center gap-2">
                  <Zap className="w-4 h-4 text-blue-500" />
                  <span className="text-sm">Simulated Latency</span>
                </div>
                <Switch
                  checked={apiConfig.simulateLatency}
                  onCheckedChange={toggleLatency}
                />
              </div>
              {apiConfig.simulateLatency && (
                <div className="space-y-2 pl-6">
                  <div className="flex items-center justify-between">
                    <Label className="text-xs text-muted-foreground">Range</Label>
                    <span className="text-xs font-mono text-muted-foreground">
                      {apiConfig.minLatency}–{apiConfig.maxLatency}ms
                    </span>
                  </div>
                  <div className="flex gap-2 items-center">
                    <span className="text-[10px] text-muted-foreground w-5">0</span>
                    <Slider
                      min={0}
                      max={2000}
                      step={50}
                      value={[apiConfig.minLatency, apiConfig.maxLatency]}
                      onValueChange={setLatencyRange}
                      className="flex-1"
                    />
                    <span className="text-[10px] text-muted-foreground w-6">2s</span>
                  </div>
                  <div className="flex gap-1">
                    {[
                      { label: 'Fast', min: 20, max: 80 },
                      { label: 'Normal', min: 80, max: 300 },
                      { label: 'Slow', min: 500, max: 1500 },
                      { label: 'Off', min: 0, max: 0 },
                    ].map(preset => (
                      <Button
                        key={preset.label}
                        variant="outline"
                        size="sm"
                        className="h-5 text-[10px] px-2 flex-1"
                        onClick={() => {
                          if (preset.label === 'Off') {
                            apiConfig.simulateLatency = false;
                          } else {
                            apiConfig.simulateLatency = true;
                            apiConfig.minLatency = preset.min;
                            apiConfig.maxLatency = preset.max;
                          }
                          forceUpdate();
                        }}
                      >
                        {preset.label}
                      </Button>
                    ))}
                  </div>
                </div>
              )}
            </div>
          )}

          {/* ── Error Rate ──────────────────────────────── */}
          {!apiConfig.useRealApi && (
            <div className="space-y-3 border-t pt-3">
              <div className="flex items-center justify-between">
                <div className="flex items-center gap-2">
                  <AlertTriangle className={`w-4 h-4 ${apiConfig.errorRate > 0 ? 'text-red-500' : 'text-gray-400'}`} />
                  <span className="text-sm">Error Rate</span>
                </div>
                <Badge
                  variant={apiConfig.errorRate > 0 ? 'destructive' : 'outline'}
                  className="text-[10px]"
                >
                  {(apiConfig.errorRate * 100).toFixed(0)}%
                </Badge>
              </div>
              <div className="space-y-2 pl-6">
                <Slider
                  min={0}
                  max={100}
                  step={5}
                  value={[apiConfig.errorRate * 100]}
                  onValueChange={setErrorRate}
                />
                <div className="flex gap-1">
                  {[
                    { label: 'None', rate: 0 },
                    { label: '10%', rate: 10 },
                    { label: '25%', rate: 25 },
                    { label: '50%', rate: 50 },
                  ].map(preset => (
                    <Button
                      key={preset.label}
                      variant="outline"
                      size="sm"
                      className="h-5 text-[10px] px-2 flex-1"
                      onClick={() => { apiConfig.errorRate = preset.rate / 100; forceUpdate(); }}
                    >
                      {preset.label}
                    </Button>
                  ))}
                </div>
              </div>
            </div>
          )}

          {/* ── Data Counts ─────────────────────────────── */}
          <div className="border-t pt-3">
            <div className="flex items-center justify-between mb-2">
              <div className="flex items-center gap-2">
                <Database className="w-4 h-4" />
                <span className="text-sm">Store Contents</span>
              </div>
              <button
                onClick={handleCopyStoreStats}
                className="text-muted-foreground hover:text-foreground transition-colors"
                title="Copy stats"
              >
                {copied ? <CheckCircle className="w-3.5 h-3.5 text-green-500" /> : <Copy className="w-3.5 h-3.5" />}
              </button>
            </div>
            <div className="grid grid-cols-3 gap-1">
              {[
                { label: 'Tickets', count: tickets.length },
                { label: 'Users', count: users.length },
                { label: 'Clients', count: clients.length },
                { label: 'Teams', count: teams.length },
                { label: 'Members', count: teamMembers.length },
                { label: 'Leave', count: leaveEntries.length },
                { label: 'Types', count: ticketTypes.length },
                { label: 'KB Items', count: knowledgeBase.length },
                { label: 'Feedback', count: feedback.length },
                { label: 'Alerts', count: notifications.length },
                { label: 'Audit', count: auditLog.length },
                { label: 'Integr.', count: integrations.length },
                { label: 'Activity', count: activityFeed.length },
              ].map(item => (
                <div key={item.label} className="flex justify-between px-2 py-1 bg-muted rounded">
                  <span className="text-muted-foreground">{item.label}</span>
                  <Badge variant="secondary" className="text-[10px] h-4 px-1">{item.count}</Badge>
                </div>
              ))}
            </div>
          </div>

          {/* ── Data Actions ────────────────────────────── */}
          <div className="border-t pt-3 space-y-2">
            <div className="flex items-center gap-2 mb-2">
              <Database className="w-3 h-3" />
              <span className="text-muted-foreground">Data Actions</span>
              <Badge variant="outline" className="text-[10px] text-brand-success">localStorage</Badge>
            </div>

            <Button
              variant="outline"
              size="sm"
              className="w-full text-xs justify-start"
              onClick={handleExportStore}
            >
              <Download className="w-3 h-3 mr-2" />
              Export Store Data (JSON)
            </Button>

            {!showConfirm ? (
              <Button
                variant="destructive"
                size="sm"
                className="w-full text-xs justify-start"
                onClick={() => setShowConfirm(true)}
              >
                <Trash2 className="w-3 h-3 mr-2" />
                Reset All Data to Defaults
              </Button>
            ) : (
              <div className="space-y-2 p-2 bg-red-50 rounded border border-red-200">
                <p className="text-brand-error text-xs">
                  This will clear ALL localStorage data and reload the app. Are you sure?
                </p>
                <div className="flex gap-2">
                  <Button
                    variant="destructive"
                    size="sm"
                    className="flex-1 text-xs"
                    onClick={handleReset}
                    disabled={isResetting}
                  >
                    {isResetting ? (
                      <><RefreshCw className="w-3 h-3 mr-1 animate-spin" />Resetting...</>
                    ) : 'Yes, Reset'}
                  </Button>
                  <Button
                    variant="outline"
                    size="sm"
                    className="flex-1 text-xs"
                    onClick={() => setShowConfirm(false)}
                  >
                    Cancel
                  </Button>
                </div>
              </div>
            )}
          </div>

        </CardContent>
      </Card>
    </div>
  );
}