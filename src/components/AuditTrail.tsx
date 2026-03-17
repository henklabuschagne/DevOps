import { useState, useMemo } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Input } from './ui/input';
import { Badge } from './ui/badge';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from './ui/table';
import { Search, Shield, Download } from 'lucide-react';

export function AuditTrail() {
  const { auditLog } = useAppStore('audit');
  const [searchTerm, setSearchTerm] = useState('');
  const [entityFilter, setEntityFilter] = useState('');

  const filteredEntries = useMemo(() => {
    let result = [...auditLog].sort((a, b) => new Date(b.timestamp).getTime() - new Date(a.timestamp).getTime());
    if (entityFilter) result = result.filter(e => e.entityType === entityFilter);
    if (searchTerm) {
      const term = searchTerm.toLowerCase();
      result = result.filter(e =>
        e.action.toLowerCase().includes(term) ||
        e.details.toLowerCase().includes(term) ||
        e.userName.toLowerCase().includes(term)
      );
    }
    return result;
  }, [auditLog, entityFilter, searchTerm]);

  return (
    <div className="space-y-6">
      <Card>
        <CardHeader>
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-2">
              <Shield className="size-5" />
              <div>
                <CardTitle>Audit Trail</CardTitle>
                <CardDescription>Track all system actions and changes</CardDescription>
              </div>
            </div>
            <Button variant="outline">
              <Download className="size-4 mr-2" /> Export
            </Button>
          </div>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="flex flex-col md:flex-row gap-4">
            <div className="flex-1 relative">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
              <Input placeholder="Search audit log..." value={searchTerm} onChange={(e) => setSearchTerm(e.target.value)} className="pl-10" />
            </div>
            <select value={entityFilter} onChange={(e) => setEntityFilter(e.target.value)} className="px-3 py-2 border rounded-md">
              <option value="">All Entity Types</option>
              <option value="ticket">Tickets</option>
              <option value="user">Users</option>
              <option value="client">Clients</option>
              <option value="team">Teams</option>
              <option value="ticketType">Ticket Types</option>
              <option value="settings">Settings</option>
            </select>
          </div>

          <div className="border rounded-md">
            <Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Timestamp</TableHead>
                  <TableHead>User</TableHead>
                  <TableHead>Action</TableHead>
                  <TableHead>Entity</TableHead>
                  <TableHead>Details</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {filteredEntries.length === 0 ? (
                  <TableRow><TableCell colSpan={5} className="text-center py-8">No audit entries found</TableCell></TableRow>
                ) : (
                  filteredEntries.slice(0, 100).map(entry => (
                    <TableRow key={entry.id}>
                      <TableCell className="text-sm whitespace-nowrap">
                        {new Date(entry.timestamp).toLocaleString()}
                      </TableCell>
                      <TableCell>{entry.userName}</TableCell>
                      <TableCell>
                        <Badge variant="outline">{entry.action}</Badge>
                      </TableCell>
                      <TableCell>
                        <Badge variant="secondary" className="capitalize">{entry.entityType}</Badge>
                      </TableCell>
                      <TableCell className="max-w-xs truncate text-sm text-muted-foreground">
                        {entry.details}
                      </TableCell>
                    </TableRow>
                  ))
                )}
              </TableBody>
            </Table>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}