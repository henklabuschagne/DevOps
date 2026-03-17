import { useState } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Input } from './ui/input';
import { Label } from './ui/label';
import { Textarea } from './ui/textarea';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from './ui/select';
import { Badge } from './ui/badge';
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from './ui/dialog';
import { Calendar, ChevronLeft, ChevronRight, Plus, Check, X, Clock, Loader2 } from 'lucide-react';
import { toast } from 'sonner@2.0.3';

interface LeaveCalendarProps {
  userId?: string;
  isAdmin?: boolean;
}

export function LeaveCalendar({ userId, isAdmin = false }: LeaveCalendarProps) {
  const { leaveEntries, teamMembers, reads, actions } = useAppStore('leaveEntries', 'teamMembers');
  const [currentDate, setCurrentDate] = useState(new Date());
  const [isRequestingLeave, setIsRequestingLeave] = useState(false);
  const [saving, setSaving] = useState(false);
  const [processingIds, setProcessingIds] = useState<Set<string>>(new Set());

  // Form state
  const [startDate, setStartDate] = useState('');
  const [endDate, setEndDate] = useState('');
  const [leaveType, setLeaveType] = useState<'vacation' | 'sick' | 'personal' | 'other'>('vacation');
  const [reason, setReason] = useState('');

  const userEntries = userId
    ? leaveEntries.filter(e => e.userId === userId)
    : leaveEntries;

  const pendingRequests = isAdmin
    ? leaveEntries.filter(e => e.status === 'pending')
    : [];

  const handleSubmitLeave = async () => {
    if (!startDate || !endDate || !userId) { toast.error('Please fill in all fields'); return; }
    setSaving(true);
    const result = await actions.addLeaveEntry({ userId, startDate, endDate, leaveType, reason });
    setSaving(false);
    if (result.success) {
      toast.success('Leave request submitted');
      setIsRequestingLeave(false);
      setStartDate(''); setEndDate(''); setReason('');
    } else toast.error(result.error.message);
  };

  const handleApprove = async (entryId: string) => {
    setProcessingIds(prev => new Set(prev).add(entryId));
    const result = await actions.updateLeaveEntry(entryId, {
      status: 'approved', approvedBy: 'admin', approvedAt: new Date().toISOString(),
    });
    setProcessingIds(prev => { const next = new Set(prev); next.delete(entryId); return next; });
    if (result.success) toast.success('Leave approved');
    else toast.error(result.error.message);
  };

  const handleReject = async (entryId: string) => {
    setProcessingIds(prev => new Set(prev).add(entryId));
    const result = await actions.updateLeaveEntry(entryId, { status: 'rejected' });
    setProcessingIds(prev => { const next = new Set(prev); next.delete(entryId); return next; });
    if (result.success) toast.success('Leave rejected');
    else toast.error(result.error.message);
  };

  const getLeaveTypeBadge = (type: string) => {
    switch (type) {
      case 'vacation': return <Badge className="bg-brand-primary-light text-brand-primary">Vacation</Badge>;
      case 'sick': return <Badge className="bg-brand-error-light text-brand-error">Sick</Badge>;
      case 'personal': return <Badge className="bg-purple-100 text-purple-800">Personal</Badge>;
      default: return <Badge variant="outline">{type}</Badge>;
    }
  };

  const getStatusBadge = (status: string) => {
    switch (status) {
      case 'approved': return <Badge className="bg-brand-success-light text-brand-success">Approved</Badge>;
      case 'rejected': return <Badge className="bg-brand-error-light text-brand-error">Rejected</Badge>;
      default: return <Badge variant="outline"><Clock className="size-3 mr-1" />Pending</Badge>;
    }
  };

  const getMemberName = (memberId: string) => {
    const member = teamMembers.find(m => m.userId === memberId);
    return member?.name || reads.getUserName(memberId);
  };

  // Simple calendar month navigation
  const month = currentDate.getMonth();
  const year = currentDate.getFullYear();
  const monthName = currentDate.toLocaleString('default', { month: 'long', year: 'numeric' });

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-2">
          <Button variant="ghost" size="sm" onClick={() => setCurrentDate(new Date(year, month - 1, 1))}>
            <ChevronLeft className="size-4" />
          </Button>
          <span>{monthName}</span>
          <Button variant="ghost" size="sm" onClick={() => setCurrentDate(new Date(year, month + 1, 1))}>
            <ChevronRight className="size-4" />
          </Button>
        </div>
        {userId && (
          <Button onClick={() => setIsRequestingLeave(true)}>
            <Plus className="size-4 mr-2" />
            Request Leave
          </Button>
        )}
      </div>

      {/* Pending Requests (Admin) */}
      {isAdmin && pendingRequests.length > 0 && (
        <Card className="border-yellow-200 bg-yellow-50">
          <CardHeader>
            <CardTitle className="text-yellow-900">Pending Leave Requests ({pendingRequests.length})</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="space-y-3">
              {pendingRequests.map(entry => (
                <div key={entry.id} className="flex items-center justify-between p-3 bg-white rounded border">
                  <div>
                    <p>{getMemberName(entry.userId)}</p>
                    <div className="flex items-center gap-2 mt-1">
                      {getLeaveTypeBadge(entry.leaveType)}
                      <span className="text-sm text-muted-foreground">
                        {new Date(entry.startDate).toLocaleDateString()} - {new Date(entry.endDate).toLocaleDateString()}
                      </span>
                    </div>
                    {entry.reason && <p className="text-sm text-muted-foreground mt-1">{entry.reason}</p>}
                  </div>
                  <div className="flex gap-2">
                    <Button size="sm" onClick={() => handleApprove(entry.id)} disabled={processingIds.has(entry.id)}>
                      {processingIds.has(entry.id) ? <Loader2 className="size-4 animate-spin" /> : <Check className="size-4 mr-1" />}
                      Approve
                    </Button>
                    <Button size="sm" variant="outline" onClick={() => handleReject(entry.id)} disabled={processingIds.has(entry.id)}>
                      <X className="size-4 mr-1" />
                      Reject
                    </Button>
                  </div>
                </div>
              ))}
            </div>
          </CardContent>
        </Card>
      )}

      {/* Leave Entries */}
      <Card>
        <CardHeader>
          <CardTitle>{userId ? 'My Leave' : 'All Leave Entries'}</CardTitle>
        </CardHeader>
        <CardContent>
          {userEntries.length === 0 ? (
            <div className="text-center py-8 text-muted-foreground">No leave entries</div>
          ) : (
            <div className="space-y-3">
              {userEntries.map(entry => (
                <div key={entry.id} className="flex items-center justify-between p-3 border rounded-lg">
                  <div>
                    {!userId && <p className="text-sm">{getMemberName(entry.userId)}</p>}
                    <div className="flex items-center gap-2 mt-1">
                      {getLeaveTypeBadge(entry.leaveType)}
                      {getStatusBadge(entry.status)}
                      <span className="text-sm text-muted-foreground">
                        {new Date(entry.startDate).toLocaleDateString()} - {new Date(entry.endDate).toLocaleDateString()}
                      </span>
                    </div>
                    {entry.reason && <p className="text-sm text-muted-foreground mt-1">{entry.reason}</p>}
                  </div>
                </div>
              ))}
            </div>
          )}
        </CardContent>
      </Card>

      {/* Request Leave Dialog */}
      <Dialog open={isRequestingLeave} onOpenChange={setIsRequestingLeave}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>Request Leave</DialogTitle>
            <DialogDescription>Submit a leave request for approval</DialogDescription>
          </DialogHeader>
          <div className="space-y-4 py-4">
            <div className="grid grid-cols-2 gap-4">
              <div className="space-y-2"><Label>Start Date</Label><Input type="date" value={startDate} onChange={(e) => setStartDate(e.target.value)} /></div>
              <div className="space-y-2"><Label>End Date</Label><Input type="date" value={endDate} onChange={(e) => setEndDate(e.target.value)} /></div>
            </div>
            <div className="space-y-2">
              <Label>Leave Type</Label>
              <Select value={leaveType} onValueChange={(v: any) => setLeaveType(v)}>
                <SelectTrigger><SelectValue /></SelectTrigger>
                <SelectContent>
                  <SelectItem value="vacation">Vacation</SelectItem>
                  <SelectItem value="sick">Sick Leave</SelectItem>
                  <SelectItem value="personal">Personal</SelectItem>
                  <SelectItem value="other">Other</SelectItem>
                </SelectContent>
              </Select>
            </div>
            <div className="space-y-2"><Label>Reason (optional)</Label><Textarea value={reason} onChange={(e) => setReason(e.target.value)} rows={2} /></div>
            <div className="flex justify-end gap-2">
              <Button variant="outline" onClick={() => setIsRequestingLeave(false)}>Cancel</Button>
              <Button onClick={handleSubmitLeave} disabled={saving}>
                {saving && <Loader2 className="size-4 mr-2 animate-spin" />}
                Submit Request
              </Button>
            </div>
          </div>
        </DialogContent>
      </Dialog>
    </div>
  );
}