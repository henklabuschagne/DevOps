import { useMemo } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Badge } from './ui/badge';
import { Clock, TrendingUp, BarChart3, CheckCircle2 } from 'lucide-react';
import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend,
  PieChart, Pie, Cell, ResponsiveContainer, LineChart, Line,
} from 'recharts';

// ── Brand chart palette (from chart-color-system.md) ──────
const BRAND = {
  primary:   '#456E92',
  secondary: '#7AA2C0',
  success:   '#5F966C',
  warning:   '#CEA569',
  error:     '#AB5A5C',
  main:      '#092E50',
};
const CATEGORICAL = [BRAND.primary, BRAND.success, BRAND.warning, BRAND.secondary, BRAND.error, BRAND.main];
const GRID  = '#e2e8f0';
const AXIS  = '#64748b';

export function TicketTimeAnalytics() {
  const { tickets, reads, users } = useAppStore('tickets', 'ticketTypes', 'users');

  const analytics = useMemo(() => {
    const resolvedTickets = tickets.filter(t => t.status === 'resolved' || t.status === 'closed');
    const totalDeliveryTime = tickets.reduce((acc, t) => acc + t.timeSpentDelivery, 0);
    const totalDevOpsTime   = tickets.reduce((acc, t) => acc + t.timeSpentDevOps, 0);

    // ── By ticket type ────────────────────────────────────
    const byTypeMap = new Map<string, { count: number; deliveryTime: number; devopsTime: number }>();
    tickets.forEach(t => {
      const e = byTypeMap.get(t.type) || { count: 0, deliveryTime: 0, devopsTime: 0 };
      e.count++;
      e.deliveryTime += t.timeSpentDelivery;
      e.devopsTime   += t.timeSpentDevOps;
      byTypeMap.set(t.type, e);
    });
    const byType = Array.from(byTypeMap.entries()).map(([id, d]) => ({
      name: reads.getTicketTypeById(id)?.name || id,
      delivery: Math.round(d.deliveryTime / 60 * 10) / 10,
      devops:   Math.round(d.devopsTime   / 60 * 10) / 10,
      count: d.count,
    }));

    // ── By assignee ───────────────────────────────────────
    const byAssigneeMap = new Map<string, { count: number; totalTime: number }>();
    tickets.forEach(t => {
      if (!t.assignedTo) return;
      const e = byAssigneeMap.get(t.assignedTo) || { count: 0, totalTime: 0 };
      e.count++;
      e.totalTime += t.timeSpentDevOps;
      byAssigneeMap.set(t.assignedTo, e);
    });
    const byAssignee = Array.from(byAssigneeMap.entries()).map(([uid, d]) => ({
      name: reads.getUserName(uid),
      hours: Math.round(d.totalTime / 60 * 10) / 10,
      tickets: d.count,
    }));

    // ── Status distribution (pie) ─────────────────────────
    const statusCounts: Record<string, number> = { open: 0, 'in-progress': 0, resolved: 0, closed: 0 };
    tickets.forEach(t => { statusCounts[t.status] = (statusCounts[t.status] || 0) + 1; });
    const statusData = [
      { name: 'Open',        value: statusCounts['open'],        color: BRAND.primary },
      { name: 'In Progress', value: statusCounts['in-progress'], color: BRAND.warning },
      { name: 'Resolved',    value: statusCounts['resolved'],    color: BRAND.success },
      { name: 'Closed',      value: statusCounts['closed'],      color: BRAND.secondary },
    ].filter(d => d.value > 0);

    // ── Priority distribution (pie) ───────────────────────
    const prioCounts: Record<string, number> = { low: 0, medium: 0, high: 0, critical: 0 };
    tickets.forEach(t => { prioCounts[t.priority] = (prioCounts[t.priority] || 0) + 1; });
    const priorityData = [
      { name: 'Low',      value: prioCounts['low'],      color: BRAND.success },
      { name: 'Medium',   value: prioCounts['medium'],   color: BRAND.warning },
      { name: 'High',     value: prioCounts['high'],     color: BRAND.primary },
      { name: 'Critical', value: prioCounts['critical'], color: BRAND.error },
    ].filter(d => d.value > 0);

    // ── Daily ticket volume (line chart) ──────────────────
    const dailyMap = new Map<string, { created: number; resolved: number }>();
    tickets.forEach(t => {
      const day = t.createdAt.slice(0, 10);
      const e = dailyMap.get(day) || { created: 0, resolved: 0 };
      e.created++;
      dailyMap.set(day, e);
    });
    resolvedTickets.forEach(t => {
      const day = t.updatedAt.slice(0, 10);
      const e = dailyMap.get(day) || { created: 0, resolved: 0 };
      e.resolved++;
      dailyMap.set(day, e);
    });
    const dailyVolume = Array.from(dailyMap.entries())
      .sort(([a], [b]) => a.localeCompare(b))
      .map(([date, d]) => ({
        date: new Date(date).toLocaleDateString('en-US', { month: 'short', day: 'numeric' }),
        created: d.created,
        resolved: d.resolved,
      }));

    return {
      totalTickets: tickets.length,
      resolvedTickets: resolvedTickets.length,
      totalDeliveryTime,
      totalDevOpsTime,
      avgDeliveryTime: tickets.length > 0 ? Math.round(totalDeliveryTime / tickets.length) : 0,
      avgDevOpsTime:   tickets.length > 0 ? Math.round(totalDevOpsTime   / tickets.length) : 0,
      byType,
      byAssignee,
      statusData,
      priorityData,
      dailyVolume,
    };
  }, [tickets, reads, users]);

  const CustomTooltip = ({ active, payload, label }: any) => {
    if (!active || !payload?.length) return null;
    return (
      <div className="bg-white border border-border rounded-lg shadow-lg p-3">
        <p className="text-sm mb-1">{label}</p>
        {payload.map((p: any, i: number) => (
          <p key={i} className="text-xs" style={{ color: p.color }}>
            {p.name}: {p.value}{typeof p.value === 'number' && p.name !== 'Tickets' ? 'h' : ''}
          </p>
        ))}
      </div>
    );
  };

  const PieLegend = ({ data }: { data: { name: string; value: number; color: string }[] }) => (
    <div className="flex flex-wrap gap-x-4 gap-y-1 mt-2 justify-center">
      {data.map(d => (
        <div key={d.name} className="flex items-center gap-1.5 text-xs">
          <span className="inline-block size-2.5 rounded-full" style={{ backgroundColor: d.color }} />
          {d.name} ({d.value})
        </div>
      ))}
    </div>
  );

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div>
        <h1 className="text-3xl mb-2">Time Analytics</h1>
        <p className="text-muted-foreground">Review time tracking and performance metrics across teams</p>
      </div>

      {/* KPI Cards */}
      <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm">Delivery Time</CardTitle>
            <Clock className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl">{Math.round(analytics.totalDeliveryTime / 60)}h</div>
            <p className="text-xs text-muted-foreground">Avg: {analytics.avgDeliveryTime} min/ticket</p>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm">DevOps Time</CardTitle>
            <Clock className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl">{Math.round(analytics.totalDevOpsTime / 60)}h</div>
            <p className="text-xs text-muted-foreground">Avg: {analytics.avgDevOpsTime} min/ticket</p>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm">Total Tickets</CardTitle>
            <BarChart3 className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent><div className="text-2xl">{analytics.totalTickets}</div></CardContent>
        </Card>
        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm">Resolved</CardTitle>
            <CheckCircle2 className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl">{analytics.resolvedTickets}</div>
            <p className="text-xs text-muted-foreground">
              {analytics.totalTickets > 0 ? Math.round(analytics.resolvedTickets / analytics.totalTickets * 100) : 0}% resolution rate
            </p>
          </CardContent>
        </Card>
      </div>

      {/* Row: Ticket Volume Trend */}
      {analytics.dailyVolume.length > 1 && (
        <Card>
          <CardHeader>
            <CardTitle>Ticket Volume Trend</CardTitle>
            <CardDescription>Daily created vs. resolved tickets</CardDescription>
          </CardHeader>
          <CardContent>
            <ResponsiveContainer width="100%" height={300}>
              <LineChart data={analytics.dailyVolume}>
                <CartesianGrid strokeDasharray="3 3" stroke={GRID} />
                <XAxis dataKey="date" tick={{ fontSize: 12 }} stroke={AXIS} />
                <YAxis tick={{ fontSize: 12 }} stroke={AXIS} allowDecimals={false} />
                <Tooltip content={<CustomTooltip />} />
                <Legend iconType="circle" />
                <Line type="monotone" dataKey="created"  name="Created"  stroke={BRAND.primary} strokeWidth={2} dot={{ r: 3 }} />
                <Line type="monotone" dataKey="resolved" name="Resolved" stroke={BRAND.success} strokeWidth={2} dot={{ r: 3 }} />
              </LineChart>
            </ResponsiveContainer>
          </CardContent>
        </Card>
      )}

      {/* Row: Time by Type (grouped bar) */}
      {analytics.byType.length > 0 && (
        <Card>
          <CardHeader>
            <CardTitle>Time by Ticket Type</CardTitle>
            <CardDescription>Hours spent by delivery vs. DevOps per ticket category</CardDescription>
          </CardHeader>
          <CardContent>
            <ResponsiveContainer width="100%" height={320}>
              <BarChart data={analytics.byType} barGap={4}>
                <CartesianGrid strokeDasharray="3 3" stroke={GRID} />
                <XAxis dataKey="name" tick={{ fontSize: 12 }} stroke={AXIS} />
                <YAxis tick={{ fontSize: 12 }} stroke={AXIS} label={{ value: 'Hours', angle: -90, position: 'insideLeft', style: { fontSize: 12, fill: AXIS } }} />
                <Tooltip content={<CustomTooltip />} />
                <Legend iconType="circle" />
                <Bar dataKey="delivery" name="Delivery" fill={BRAND.primary}   radius={[8, 8, 0, 0]} />
                <Bar dataKey="devops"   name="DevOps"   fill={BRAND.success}   radius={[8, 8, 0, 0]} />
              </BarChart>
            </ResponsiveContainer>
          </CardContent>
        </Card>
      )}

      {/* Row: Team Member Workload + Status/Priority pies */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Team Member bar chart */}
        {analytics.byAssignee.length > 0 && (
          <Card className="lg:col-span-1">
            <CardHeader>
              <CardTitle>DevOps Workload</CardTitle>
              <CardDescription>Hours per team member</CardDescription>
            </CardHeader>
            <CardContent>
              <ResponsiveContainer width="100%" height={280}>
                <BarChart data={analytics.byAssignee} layout="vertical" barSize={20}>
                  <CartesianGrid strokeDasharray="3 3" stroke={GRID} />
                  <XAxis type="number" tick={{ fontSize: 12 }} stroke={AXIS} />
                  <YAxis dataKey="name" type="category" tick={{ fontSize: 12 }} stroke={AXIS} width={90} />
                  <Tooltip content={<CustomTooltip />} />
                  <Bar dataKey="hours" name="Hours" fill={BRAND.primary} radius={[0, 8, 8, 0]} />
                </BarChart>
              </ResponsiveContainer>
            </CardContent>
          </Card>
        )}

        {/* Status Distribution pie */}
        {analytics.statusData.length > 0 && (
          <Card>
            <CardHeader>
              <CardTitle>Status Distribution</CardTitle>
              <CardDescription>Tickets by current status</CardDescription>
            </CardHeader>
            <CardContent className="flex flex-col items-center">
              <ResponsiveContainer width="100%" height={220}>
                <PieChart>
                  <Pie
                    data={analytics.statusData}
                    cx="50%" cy="50%"
                    innerRadius={50} outerRadius={85}
                    paddingAngle={3}
                    dataKey="value"
                  >
                    {analytics.statusData.map((entry, i) => (
                      <Cell key={i} fill={entry.color} />
                    ))}
                  </Pie>
                  <Tooltip formatter={(value: number, name: string) => [`${value} tickets`, name]} />
                </PieChart>
              </ResponsiveContainer>
              <PieLegend data={analytics.statusData} />
            </CardContent>
          </Card>
        )}

        {/* Priority Distribution pie */}
        {analytics.priorityData.length > 0 && (
          <Card>
            <CardHeader>
              <CardTitle>Priority Distribution</CardTitle>
              <CardDescription>Tickets by priority level</CardDescription>
            </CardHeader>
            <CardContent className="flex flex-col items-center">
              <ResponsiveContainer width="100%" height={220}>
                <PieChart>
                  <Pie
                    data={analytics.priorityData}
                    cx="50%" cy="50%"
                    innerRadius={50} outerRadius={85}
                    paddingAngle={3}
                    dataKey="value"
                  >
                    {analytics.priorityData.map((entry, i) => (
                      <Cell key={i} fill={entry.color} />
                    ))}
                  </Pie>
                  <Tooltip formatter={(value: number, name: string) => [`${value} tickets`, name]} />
                </PieChart>
              </ResponsiveContainer>
              <PieLegend data={analytics.priorityData} />
            </CardContent>
          </Card>
        )}
      </div>

      {/* Avg Time per Type – stacked bar showing delivery + devops contribution */}
      {analytics.byType.length > 0 && (
        <Card>
          <CardHeader>
            <CardTitle>Average Time per Ticket</CardTitle>
            <CardDescription>Average hours broken down by team contribution per ticket type</CardDescription>
          </CardHeader>
          <CardContent>
            <ResponsiveContainer width="100%" height={300}>
              <BarChart data={analytics.byType.map(t => ({
                name: t.name,
                delivery: t.count > 0 ? Math.round(t.delivery / t.count * 10) / 10 : 0,
                devops:   t.count > 0 ? Math.round(t.devops   / t.count * 10) / 10 : 0,
              }))}>
                <CartesianGrid strokeDasharray="3 3" stroke={GRID} />
                <XAxis dataKey="name" tick={{ fontSize: 12 }} stroke={AXIS} />
                <YAxis tick={{ fontSize: 12 }} stroke={AXIS} label={{ value: 'Avg Hours', angle: -90, position: 'insideLeft', style: { fontSize: 12, fill: AXIS } }} />
                <Tooltip content={<CustomTooltip />} />
                <Legend iconType="circle" />
                <Bar dataKey="delivery" name="Delivery Avg" fill={BRAND.primary}   stackId="a" radius={[0, 0, 0, 0]} />
                <Bar dataKey="devops"   name="DevOps Avg"   fill={BRAND.success}   stackId="a" radius={[8, 8, 0, 0]} />
              </BarChart>
            </ResponsiveContainer>
          </CardContent>
        </Card>
      )}
    </div>
  );
}
