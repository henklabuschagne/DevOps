import { useMemo } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Badge } from './ui/badge';
import { BarChart3, TrendingUp, BookOpen, ThumbsUp, ShieldCheck } from 'lucide-react';
import {
  BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, Legend,
  PieChart, Pie, Cell, ResponsiveContainer, LineChart, Line, AreaChart, Area,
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

export function KBAnalytics() {
  const { kbInteractions, knowledgeBase, reads, kbAnalytics } = useAppStore('kbInteractions', 'knowledgeBase');

  const analytics = kbAnalytics;

  const charts = useMemo(() => {
    // ── Articles by ticket type (bar) ────────────────────
    const articlesByTypeMap = new Map<string, number>();
    knowledgeBase.forEach(kb => {
      const typeName = reads.getTicketTypeById(kb.ticketType)?.name || kb.ticketType;
      articlesByTypeMap.set(typeName, (articlesByTypeMap.get(typeName) || 0) + 1);
    });
    const articlesByType = Array.from(articlesByTypeMap.entries())
      .map(([name, count]) => ({ name, articles: count }))
      .sort((a, b) => b.articles - a.articles);

    // ── Prevention outcome (donut) ───────────────────────
    const prevented = kbInteractions.filter(i => i.preventedTicket).length;
    const notPrevented = kbInteractions.length - prevented;
    const preventionData = [
      { name: 'Ticket Prevented', value: prevented,    color: BRAND.success },
      { name: 'Still Created',    value: notPrevented,  color: BRAND.secondary },
    ].filter(d => d.value > 0);

    // ── Helpfulness (donut) ──────────────────────────────
    const helpful    = kbInteractions.filter(i => i.helpful === true).length;
    const notHelpful = kbInteractions.filter(i => i.helpful === false).length;
    const noRating   = kbInteractions.filter(i => i.helpful === null).length;
    const helpfulnessData = [
      { name: 'Helpful',     value: helpful,    color: BRAND.success },
      { name: 'Not Helpful', value: notHelpful, color: BRAND.error },
      { name: 'No Rating',   value: noRating,   color: BRAND.secondary },
    ].filter(d => d.value > 0);

    // ── Interactions by role (bar) ───────────────────────
    const deliveryCount = kbInteractions.filter(i => i.userRole === 'delivery').length;
    const devopsCount   = kbInteractions.filter(i => i.userRole === 'devops').length;
    const byRole = [
      { name: 'Delivery Team', interactions: deliveryCount },
      { name: 'DevOps Team',   interactions: devopsCount },
    ];

    // ── Interactions by ticket type (bar) ────────────────
    const interByTypeMap = new Map<string, { total: number; prevented: number }>();
    kbInteractions.forEach(i => {
      if (!i.ticketType) return;
      const typeName = reads.getTicketTypeById(i.ticketType)?.name || i.ticketType;
      const e = interByTypeMap.get(typeName) || { total: 0, prevented: 0 };
      e.total++;
      if (i.preventedTicket) e.prevented++;
      interByTypeMap.set(typeName, e);
    });
    const interByType = Array.from(interByTypeMap.entries())
      .map(([name, d]) => ({ name, total: d.total, prevented: d.prevented }))
      .sort((a, b) => b.total - a.total);

    // ── Daily interaction volume (area) ──────────────────
    const dailyMap = new Map<string, { queries: number; prevented: number }>();
    kbInteractions.forEach(i => {
      const day = i.timestamp.slice(0, 10);
      const e = dailyMap.get(day) || { queries: 0, prevented: 0 };
      e.queries++;
      if (i.preventedTicket) e.prevented++;
      dailyMap.set(day, e);
    });
    const dailyVolume = Array.from(dailyMap.entries())
      .sort(([a], [b]) => a.localeCompare(b))
      .map(([date, d]) => ({
        date: new Date(date).toLocaleDateString('en-US', { month: 'short', day: 'numeric' }),
        queries:   d.queries,
        prevented: d.prevented,
      }));

    return { articlesByType, preventionData, helpfulnessData, byRole, interByType, dailyVolume };
  }, [kbInteractions, knowledgeBase, reads]);

  const CustomTooltip = ({ active, payload, label }: any) => {
    if (!active || !payload?.length) return null;
    return (
      <div className="bg-white border border-border rounded-lg shadow-lg p-3">
        <p className="text-sm mb-1">{label}</p>
        {payload.map((p: any, i: number) => (
          <p key={i} className="text-xs" style={{ color: p.color || p.fill }}>
            {p.name}: {p.value}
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

  const preventionRate = analytics.totalInteractions > 0
    ? Math.round((analytics.ticketsPrevented / analytics.totalInteractions) * 100)
    : 0;

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div>
        <h1 className="text-3xl mb-2">KB Analytics</h1>
        <p className="text-muted-foreground">Knowledge base usage and effectiveness metrics</p>
      </div>

      {/* KPI Cards */}
      <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm">Total Interactions</CardTitle>
            <BarChart3 className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent><div className="text-2xl">{analytics.totalInteractions}</div></CardContent>
        </Card>
        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm">Tickets Prevented</CardTitle>
            <ShieldCheck className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl">{analytics.ticketsPrevented}</div>
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm">KB Articles</CardTitle>
            <BookOpen className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent><div className="text-2xl">{knowledgeBase.length}</div></CardContent>
        </Card>
        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm">Prevention Rate</CardTitle>
            <TrendingUp className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl">{preventionRate}%</div>
            <p className="text-xs text-muted-foreground">
              {preventionRate >= 30 ? 'Strong deflection' : preventionRate > 0 ? 'Room to grow' : 'No data yet'}
            </p>
          </CardContent>
        </Card>
      </div>

      {/* Row: Interaction Trend (area chart) */}
      {charts.dailyVolume.length > 1 && (
        <Card>
          <CardHeader>
            <CardTitle>Interaction Trend</CardTitle>
            <CardDescription>Daily KB queries and tickets prevented over time</CardDescription>
          </CardHeader>
          <CardContent>
            <ResponsiveContainer width="100%" height={300}>
              <AreaChart data={charts.dailyVolume}>
                <defs>
                  <linearGradient id="gradQueries" x1="0" y1="0" x2="0" y2="1">
                    <stop offset="5%"  stopColor={BRAND.primary} stopOpacity={0.2} />
                    <stop offset="95%" stopColor={BRAND.primary} stopOpacity={0} />
                  </linearGradient>
                  <linearGradient id="gradPrevented" x1="0" y1="0" x2="0" y2="1">
                    <stop offset="5%"  stopColor={BRAND.success} stopOpacity={0.2} />
                    <stop offset="95%" stopColor={BRAND.success} stopOpacity={0} />
                  </linearGradient>
                </defs>
                <CartesianGrid strokeDasharray="3 3" stroke={GRID} />
                <XAxis dataKey="date" tick={{ fontSize: 12 }} stroke={AXIS} />
                <YAxis tick={{ fontSize: 12 }} stroke={AXIS} allowDecimals={false} />
                <Tooltip content={<CustomTooltip />} />
                <Legend iconType="circle" />
                <Area type="monotone" dataKey="queries"   name="Queries"   stroke={BRAND.primary} strokeWidth={2} fill="url(#gradQueries)" />
                <Area type="monotone" dataKey="prevented" name="Prevented" stroke={BRAND.success} strokeWidth={2} fill="url(#gradPrevented)" />
              </AreaChart>
            </ResponsiveContainer>
          </CardContent>
        </Card>
      )}

      {/* Row: Prevention + Helpfulness donuts + Role bar */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Prevention Outcome */}
        {charts.preventionData.length > 0 && (
          <Card>
            <CardHeader>
              <CardTitle>Prevention Outcome</CardTitle>
              <CardDescription>Did the KB help avoid creating a ticket?</CardDescription>
            </CardHeader>
            <CardContent className="flex flex-col items-center">
              <ResponsiveContainer width="100%" height={220}>
                <PieChart>
                  <Pie
                    data={charts.preventionData}
                    cx="50%" cy="50%"
                    innerRadius={50} outerRadius={85}
                    paddingAngle={3}
                    dataKey="value"
                  >
                    {charts.preventionData.map((entry, i) => (
                      <Cell key={i} fill={entry.color} />
                    ))}
                  </Pie>
                  <Tooltip formatter={(value: number, name: string) => [`${value}`, name]} />
                </PieChart>
              </ResponsiveContainer>
              <PieLegend data={charts.preventionData} />
            </CardContent>
          </Card>
        )}

        {/* Helpfulness */}
        {charts.helpfulnessData.length > 0 && (
          <Card>
            <CardHeader>
              <CardTitle>Helpfulness Rating</CardTitle>
              <CardDescription>User feedback on KB responses</CardDescription>
            </CardHeader>
            <CardContent className="flex flex-col items-center">
              <ResponsiveContainer width="100%" height={220}>
                <PieChart>
                  <Pie
                    data={charts.helpfulnessData}
                    cx="50%" cy="50%"
                    innerRadius={50} outerRadius={85}
                    paddingAngle={3}
                    dataKey="value"
                  >
                    {charts.helpfulnessData.map((entry, i) => (
                      <Cell key={i} fill={entry.color} />
                    ))}
                  </Pie>
                  <Tooltip formatter={(value: number, name: string) => [`${value}`, name]} />
                </PieChart>
              </ResponsiveContainer>
              <PieLegend data={charts.helpfulnessData} />
            </CardContent>
          </Card>
        )}

        {/* By Role */}
        {(charts.byRole[0].interactions > 0 || charts.byRole[1].interactions > 0) && (
          <Card>
            <CardHeader>
              <CardTitle>Usage by Role</CardTitle>
              <CardDescription>Which teams use the KB most</CardDescription>
            </CardHeader>
            <CardContent>
              <ResponsiveContainer width="100%" height={260}>
                <BarChart data={charts.byRole} barSize={48}>
                  <CartesianGrid strokeDasharray="3 3" stroke={GRID} />
                  <XAxis dataKey="name" tick={{ fontSize: 12 }} stroke={AXIS} />
                  <YAxis tick={{ fontSize: 12 }} stroke={AXIS} allowDecimals={false} />
                  <Tooltip content={<CustomTooltip />} />
                  <Bar dataKey="interactions" name="Interactions" fill={BRAND.primary} radius={[8, 8, 0, 0]} />
                </BarChart>
              </ResponsiveContainer>
            </CardContent>
          </Card>
        )}
      </div>

      {/* Row: Interactions by Ticket Type (grouped bar — total vs prevented) */}
      {charts.interByType.length > 0 && (
        <Card>
          <CardHeader>
            <CardTitle>Interactions by Ticket Type</CardTitle>
            <CardDescription>Total KB lookups vs. tickets actually prevented, per type</CardDescription>
          </CardHeader>
          <CardContent>
            <ResponsiveContainer width="100%" height={320}>
              <BarChart data={charts.interByType} barGap={4}>
                <CartesianGrid strokeDasharray="3 3" stroke={GRID} />
                <XAxis dataKey="name" tick={{ fontSize: 12 }} stroke={AXIS} />
                <YAxis tick={{ fontSize: 12 }} stroke={AXIS} allowDecimals={false} />
                <Tooltip content={<CustomTooltip />} />
                <Legend iconType="circle" />
                <Bar dataKey="total"     name="Total Lookups"     fill={BRAND.primary} radius={[8, 8, 0, 0]} />
                <Bar dataKey="prevented" name="Tickets Prevented" fill={BRAND.success} radius={[8, 8, 0, 0]} />
              </BarChart>
            </ResponsiveContainer>
          </CardContent>
        </Card>
      )}

      {/* Row: Articles by Type (bar) + KB Article List */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {charts.articlesByType.length > 0 && (
          <Card>
            <CardHeader>
              <CardTitle>Articles by Ticket Type</CardTitle>
              <CardDescription>Knowledge base coverage across categories</CardDescription>
            </CardHeader>
            <CardContent>
              <ResponsiveContainer width="100%" height={280}>
                <BarChart data={charts.articlesByType} layout="vertical" barSize={20}>
                  <CartesianGrid strokeDasharray="3 3" stroke={GRID} />
                  <XAxis type="number" tick={{ fontSize: 12 }} stroke={AXIS} allowDecimals={false} />
                  <YAxis dataKey="name" type="category" tick={{ fontSize: 12 }} stroke={AXIS} width={120} />
                  <Tooltip content={<CustomTooltip />} />
                  <Bar dataKey="articles" name="Articles" fill={BRAND.primary} radius={[0, 8, 8, 0]} />
                </BarChart>
              </ResponsiveContainer>
            </CardContent>
          </Card>
        )}

        {/* KB Article List */}
        <Card>
          <CardHeader>
            <CardTitle>Knowledge Base Articles</CardTitle>
            <CardDescription>{knowledgeBase.length} articles indexed</CardDescription>
          </CardHeader>
          <CardContent>
            {knowledgeBase.length === 0 ? (
              <div className="text-center py-8 text-muted-foreground">
                No KB articles yet
              </div>
            ) : (
              <div className="space-y-3 max-h-[350px] overflow-y-auto pr-1">
                {knowledgeBase.map(item => (
                  <div key={item.id} className="border rounded-lg p-3">
                    <div className="flex items-center gap-2 mb-1">
                      <BookOpen className="size-4 text-brand-primary" />
                      <p className="text-sm">{item.title}</p>
                    </div>
                    <p className="text-xs text-muted-foreground line-clamp-2">{item.solution}</p>
                    <Badge variant="outline" className="mt-1 text-xs">
                      {reads.getTicketTypeById(item.ticketType)?.name || item.ticketType}
                    </Badge>
                  </div>
                ))}
              </div>
            )}
          </CardContent>
        </Card>
      </div>

      {/* Recent Interactions table (kept at the bottom) */}
      <Card>
        <CardHeader>
          <CardTitle>Recent KB Interactions</CardTitle>
          <CardDescription>Latest knowledge base queries and results</CardDescription>
        </CardHeader>
        <CardContent>
          {kbInteractions.length === 0 ? (
            <div className="text-center py-8 text-muted-foreground">
              No KB interactions yet
            </div>
          ) : (
            <div className="space-y-3">
              {[...kbInteractions]
                .sort((a, b) => new Date(b.timestamp).getTime() - new Date(a.timestamp).getTime())
                .slice(0, 15)
                .map(interaction => (
                  <div key={interaction.id} className="border rounded-lg p-3">
                    <div className="flex items-start justify-between">
                      <div className="flex-1">
                        <p className="text-sm">{interaction.query}</p>
                        <div className="flex items-center gap-2 mt-1">
                          <Badge variant="outline" className="capitalize text-xs">{interaction.userRole}</Badge>
                          {interaction.ticketType && (
                            <Badge variant="secondary" className="text-xs">
                              {reads.getTicketTypeById(interaction.ticketType)?.name || interaction.ticketType}
                            </Badge>
                          )}
                          {interaction.preventedTicket && (
                            <Badge className="bg-brand-success-light text-brand-success text-xs">
                              <ThumbsUp className="size-3 mr-1" />
                              Ticket Prevented
                            </Badge>
                          )}
                        </div>
                      </div>
                      <span className="text-xs text-muted-foreground whitespace-nowrap">
                        {new Date(interaction.timestamp).toLocaleString()}
                      </span>
                    </div>
                  </div>
                ))}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
