import { useState } from 'react';
import { useNavigate } from 'react-router';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Input } from './ui/input';
import { Textarea } from './ui/textarea';
import { Label } from './ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from './ui/select';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Badge } from './ui/badge';
import { Lightbulb, Loader2 } from 'lucide-react';
import { toast } from 'sonner@2.0.3';

export function CreateTicketForm() {
  const navigate = useNavigate();
  const { ticketTypes, clients, currentUser, reads, actions } = useAppStore('ticketTypes', 'clients', 'currentUser');

  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [priority, setPriority] = useState<'low' | 'medium' | 'high' | 'critical'>('medium');
  const [selectedType, setSelectedType] = useState('');
  const [loading, setLoading] = useState(false);
  const [suggestedType, setSuggestedType] = useState<string | null>(null);

  const handleDetectType = () => {
    if (!description.trim()) {
      toast.error('Enter a description first');
      return;
    }
    const detected = reads.detectTicketType(description);
    if (detected) {
      setSuggestedType(detected.id);
      toast.success(`Suggested type: ${detected.name}`);
    } else {
      toast.info('Could not determine ticket type automatically');
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!title.trim() || title.length < 5) {
      toast.error('Title must be at least 5 characters');
      return;
    }
    if (!description.trim() || description.length < 10) {
      toast.error('Description must be at least 10 characters');
      return;
    }

    setLoading(true);

    // Get next assignee
    const assignee = reads.getNextAssignee(selectedType || undefined);

    const result = await actions.createTicket({
      type: selectedType || ticketTypes[0]?.id || '',
      title: title.trim(),
      description: description.trim(),
      priority,
      createdBy: currentUser?.id || '',
      assignedTo: assignee?.userId || '',
      fieldData: {},
    });

    setLoading(false);

    if (result.success) {
      toast.success('Ticket created successfully');
      navigate(-1);
    } else {
      toast.error(result.error.message);
    }
  };

  return (
    <div className="max-w-3xl mx-auto">
      <Card>
        <CardHeader>
          <CardTitle>Create New Ticket</CardTitle>
          <CardDescription>Submit a new support request to the DevOps team</CardDescription>
        </CardHeader>
        <CardContent>
          <form onSubmit={handleSubmit} className="space-y-6">
            {/* Title */}
            <div className="space-y-2">
              <Label htmlFor="title">Title *</Label>
              <Input
                id="title"
                value={title}
                onChange={(e) => setTitle(e.target.value)}
                placeholder="Brief description of the issue"
              />
            </div>

            {/* Description */}
            <div className="space-y-2">
              <Label htmlFor="description">Description *</Label>
              <Textarea
                id="description"
                value={description}
                onChange={(e) => setDescription(e.target.value)}
                placeholder="Detailed description of the issue or request"
                rows={6}
              />
            </div>

            {/* Priority */}
            <div className="space-y-2">
              <Label htmlFor="priority">Priority *</Label>
              <Select value={priority} onValueChange={(v: any) => setPriority(v)}>
                <SelectTrigger><SelectValue /></SelectTrigger>
                <SelectContent>
                  <SelectItem value="low">Low</SelectItem>
                  <SelectItem value="medium">Medium</SelectItem>
                  <SelectItem value="high">High</SelectItem>
                  <SelectItem value="critical">Critical</SelectItem>
                </SelectContent>
              </Select>
            </div>

            {/* Ticket Type */}
            <div className="space-y-2">
              <Label>Ticket Type</Label>
              <Select value={selectedType} onValueChange={setSelectedType}>
                <SelectTrigger><SelectValue placeholder="Select a ticket type" /></SelectTrigger>
                <SelectContent>
                  {ticketTypes.map(type => (
                    <SelectItem key={type.id} value={type.id}>{type.name}</SelectItem>
                  ))}
                </SelectContent>
              </Select>
              <Button type="button" variant="outline" size="sm" className="mt-2" onClick={handleDetectType}>
                <Lightbulb className="size-4 mr-2" />
                Auto-detect Type
              </Button>
              {suggestedType && (
                <div className="flex items-center gap-2 mt-2">
                  <span className="text-sm text-muted-foreground">Suggested:</span>
                  <Badge
                    className="cursor-pointer"
                    onClick={() => { setSelectedType(suggestedType); setSuggestedType(null); }}
                  >
                    {reads.getTicketTypeById(suggestedType)?.name || suggestedType}
                  </Badge>
                </div>
              )}
            </div>

            {/* Actions */}
            <div className="flex justify-end gap-2 pt-4">
              <Button type="button" variant="outline" onClick={() => navigate(-1)}>
                Cancel
              </Button>
              <Button type="submit" disabled={loading}>
                {loading && <Loader2 className="size-4 mr-2 animate-spin" />}
                Create Ticket
              </Button>
            </div>
          </form>
        </CardContent>
      </Card>
    </div>
  );
}
