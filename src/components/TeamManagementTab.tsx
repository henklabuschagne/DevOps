import { useState } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Input } from './ui/input';
import { Label } from './ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from './ui/select';
import { Badge } from './ui/badge';
import { Switch } from './ui/switch';
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from './ui/dialog';
import { Plus, Trash2, Edit2, UserCheck, UserX, Loader2 } from 'lucide-react';
import { toast } from 'sonner@2.0.3';

export function TeamManagementTab() {
  const { teamMembers, rotationConfig, users, actions } = useAppStore('teamMembers', 'rotationConfig', 'users');
  const [isAddingMember, setIsAddingMember] = useState(false);
  const [editingMemberId, setEditingMemberId] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);
  const [deletingIds, setDeletingIds] = useState<Set<string>>(new Set());

  // Form state
  const [selectedUserId, setSelectedUserId] = useState('');
  const [maxTickets, setMaxTickets] = useState('5');
  const [specializations, setSpecializations] = useState('');
  const [memberRole, setMemberRole] = useState('DevOps Engineer');

  const devopsUsers = users.filter(u => u.role === 'devops');
  const existingUserIds = new Set(teamMembers.map(m => m.userId));
  const availableUsers = devopsUsers.filter(u => !existingUserIds.has(u.id));

  const openAddDialog = () => {
    setEditingMemberId(null);
    setSelectedUserId('');
    setMaxTickets('5');
    setSpecializations('');
    setMemberRole('DevOps Engineer');
    setIsAddingMember(true);
  };

  const openEditDialog = (member: typeof teamMembers[0]) => {
    setEditingMemberId(member.id);
    setSelectedUserId(member.userId);
    setMaxTickets(String(member.maxConcurrentTickets));
    setSpecializations(member.specializations.join(', '));
    setMemberRole(member.role);
    setIsAddingMember(true);
  };

  const handleSave = async () => {
    setSaving(true);
    if (editingMemberId) {
      const result = await actions.updateTeamMember(editingMemberId, {
        maxConcurrentTickets: parseInt(maxTickets),
        specializations: specializations.split(',').map(s => s.trim()).filter(Boolean),
        role: memberRole,
      });
      setSaving(false);
      if (result.success) { toast.success('Member updated'); setIsAddingMember(false); }
      else toast.error(result.error.message);
    } else {
      if (!selectedUserId) { toast.error('Please select a user'); setSaving(false); return; }
      const user = users.find(u => u.id === selectedUserId);
      if (!user) { setSaving(false); return; }
      const result = await actions.addTeamMember({
        userId: selectedUserId,
        name: user.name,
        email: user.email,
        role: memberRole,
        isActive: true,
        maxConcurrentTickets: parseInt(maxTickets),
        specializations: specializations.split(',').map(s => s.trim()).filter(Boolean),
      });
      setSaving(false);
      if (result.success) { toast.success('Member added'); setIsAddingMember(false); }
      else toast.error(result.error.message);
    }
  };

  const handleDelete = async (memberId: string) => {
    if (!confirm('Remove this team member?')) return;
    setDeletingIds(prev => new Set(prev).add(memberId));
    const result = await actions.deleteTeamMember(memberId);
    setDeletingIds(prev => { const next = new Set(prev); next.delete(memberId); return next; });
    if (result.success) toast.success('Member removed');
    else toast.error(result.error.message);
  };

  const handleToggleActive = async (member: typeof teamMembers[0]) => {
    const result = await actions.updateTeamMember(member.id, { isActive: !member.isActive });
    if (result.success) toast.success(member.isActive ? 'Member deactivated' : 'Member activated');
  };

  const handleRotationChange = async (updates: Partial<typeof rotationConfig>) => {
    await actions.updateRotationConfig(updates);
    toast.success('Rotation config updated');
  };

  return (
    <div className="space-y-6">
      {/* Rotation Config */}
      <Card>
        <CardHeader>
          <CardTitle>Auto-Assignment Configuration</CardTitle>
          <CardDescription>Configure how tickets are automatically assigned</CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="flex items-center justify-between">
            <div><Label>Enable Auto-Assignment</Label><p className="text-sm text-muted-foreground">Automatically assign tickets to team members</p></div>
            <Switch checked={rotationConfig.enabled} onCheckedChange={(checked) => handleRotationChange({ enabled: checked })} />
          </div>
          <div className="space-y-2">
            <Label>Algorithm</Label>
            <Select value={rotationConfig.algorithm} onValueChange={(v: any) => handleRotationChange({ algorithm: v })}>
              <SelectTrigger><SelectValue /></SelectTrigger>
              <SelectContent>
                <SelectItem value="round-robin">Round Robin</SelectItem>
                <SelectItem value="least-loaded">Least Loaded</SelectItem>
                <SelectItem value="specialized">Specialized (Match Skills)</SelectItem>
              </SelectContent>
            </Select>
          </div>
          <div className="flex items-center justify-between">
            <div><Label>Respect Capacity</Label><p className="text-sm text-muted-foreground">Skip members at max capacity</p></div>
            <Switch checked={rotationConfig.respectCapacity} onCheckedChange={(checked) => handleRotationChange({ respectCapacity: checked })} />
          </div>
          <div className="flex items-center justify-between">
            <div><Label>Skip Members on Leave</Label><p className="text-sm text-muted-foreground">Don't assign to members currently on leave</p></div>
            <Switch checked={rotationConfig.skipMembersOnLeave} onCheckedChange={(checked) => handleRotationChange({ skipMembersOnLeave: checked })} />
          </div>
        </CardContent>
      </Card>

      {/* Team Members */}
      <Card>
        <CardHeader>
          <div className="flex items-center justify-between">
            <div><CardTitle>Team Members ({teamMembers.length})</CardTitle></div>
            <Button onClick={openAddDialog} disabled={availableUsers.length === 0}>
              <Plus className="size-4 mr-2" />Add Member
            </Button>
          </div>
        </CardHeader>
        <CardContent>
          <div className="space-y-3">
            {teamMembers.map(member => (
              <div key={member.id} className="flex items-center justify-between p-4 border rounded-lg">
                <div className="flex items-center gap-4">
                  <div className={`size-3 rounded-full ${member.isActive ? 'bg-brand-success' : 'bg-gray-300'}`} />
                  <div>
                    <p>{member.name}</p>
                    <p className="text-sm text-muted-foreground">{member.role}</p>
                    <div className="flex gap-1 mt-1">
                      {member.specializations.map(s => (
                        <Badge key={s} variant="secondary" className="text-xs">{s}</Badge>
                      ))}
                    </div>
                  </div>
                </div>
                <div className="flex items-center gap-4">
                  <div className="text-right text-sm">
                    <p>{member.currentTicketCount}/{member.maxConcurrentTickets} tickets</p>
                    <p className="text-xs text-muted-foreground">{member.email}</p>
                  </div>
                  <Button size="sm" variant="ghost" onClick={() => handleToggleActive(member)}>
                    {member.isActive ? <UserCheck className="size-4 text-brand-success" /> : <UserX className="size-4 text-gray-400" />}
                  </Button>
                  <Button size="sm" variant="ghost" onClick={() => openEditDialog(member)}>
                    <Edit2 className="size-4" />
                  </Button>
                  <Button size="sm" variant="ghost" onClick={() => handleDelete(member.id)} disabled={deletingIds.has(member.id)}>
                    {deletingIds.has(member.id) ? <Loader2 className="size-4 animate-spin" /> : <Trash2 className="size-4 text-destructive" />}
                  </Button>
                </div>
              </div>
            ))}
          </div>
        </CardContent>
      </Card>

      {/* Add/Edit Dialog */}
      <Dialog open={isAddingMember} onOpenChange={setIsAddingMember}>
        <DialogContent>
          <DialogHeader>
            <DialogTitle>{editingMemberId ? 'Edit Team Member' : 'Add Team Member'}</DialogTitle>
          </DialogHeader>
          <div className="space-y-4 py-4">
            {!editingMemberId && (
              <div className="space-y-2">
                <Label>User</Label>
                <Select value={selectedUserId} onValueChange={setSelectedUserId}>
                  <SelectTrigger><SelectValue placeholder="Select a DevOps user..." /></SelectTrigger>
                  <SelectContent>
                    {availableUsers.map(u => <SelectItem key={u.id} value={u.id}>{u.name} ({u.email})</SelectItem>)}
                  </SelectContent>
                </Select>
              </div>
            )}
            <div className="space-y-2"><Label>Role</Label><Input value={memberRole} onChange={(e) => setMemberRole(e.target.value)} /></div>
            <div className="space-y-2"><Label>Max Concurrent Tickets</Label><Input type="number" value={maxTickets} onChange={(e) => setMaxTickets(e.target.value)} /></div>
            <div className="space-y-2"><Label>Specializations (comma-separated)</Label><Input value={specializations} onChange={(e) => setSpecializations(e.target.value)} placeholder="AWS, Kubernetes, CI/CD" /></div>
            <div className="flex justify-end gap-2">
              <Button variant="outline" onClick={() => setIsAddingMember(false)}>Cancel</Button>
              <Button onClick={handleSave} disabled={saving}>
                {saving && <Loader2 className="size-4 mr-2 animate-spin" />}
                {editingMemberId ? 'Update' : 'Add'}
              </Button>
            </div>
          </div>
        </DialogContent>
      </Dialog>
    </div>
  );
}