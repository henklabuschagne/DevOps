import { useState } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Badge } from './ui/badge';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Textarea } from './ui/textarea';
import { Input } from './ui/input';
import { Label } from './ui/label';
import { BookOpen, CheckCircle, Clock, Loader2 } from 'lucide-react';
import { toast } from 'sonner@2.0.3';

export function KBProcessing() {
  const { tickets, currentUser, reads, actions } = useAppStore('tickets', 'currentUser');
  const [processingId, setProcessingId] = useState<string | null>(null);
  const [kbTitle, setKbTitle] = useState('');
  const [kbSolution, setKbSolution] = useState('');
  const [saving, setSaving] = useState(false);

  // Get resolved tickets that need KB processing
  const pendingTickets = tickets.filter(t =>
    t.status === 'resolved' && (!t.kbStatus || t.kbStatus === 'pending')
  );

  const processedTickets = tickets.filter(t =>
    t.kbStatus === 'completed'
  );

  const handleStartProcessing = (ticketId: string) => {
    const ticket = reads.getTicketById(ticketId);
    if (!ticket) return;
    setProcessingId(ticketId);
    setKbTitle(ticket.title);
    setKbSolution('');
  };

  const handleSaveKB = async () => {
    if (!processingId || !kbTitle.trim() || !kbSolution.trim()) {
      toast.error('Please fill in title and solution');
      return;
    }

    const ticket = reads.getTicketById(processingId);
    if (!ticket) return;

    setSaving(true);

    // Add KB item
    const kbResult = await actions.addKBItem({
      title: kbTitle.trim(),
      solution: kbSolution.trim(),
      ticketType: ticket.type,
      similarity: 1.0,
    });

    // Update ticket KB status
    await actions.updateKBStatus(processingId, 'completed', currentUser?.id || '');

    setSaving(false);

    if (kbResult.success) {
      toast.success('Knowledge base article created');
      setProcessingId(null);
      setKbTitle('');
      setKbSolution('');
    } else {
      toast.error(kbResult.error.message);
    }
  };

  const handleSkip = async (ticketId: string) => {
    await actions.updateKBStatus(ticketId, 'not-needed', currentUser?.id || '');
    toast.success('Ticket marked as not needing KB entry');
  };

  return (
    <div className="space-y-6">
      {/* Page Header */}
      <div>
        <h1 className="text-3xl mb-2">KB Processing</h1>
        <p className="text-muted-foreground">Create knowledge base articles from resolved tickets</p>
      </div>

      {/* Stats */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
        <Card>
          <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
            <CardTitle className="text-sm">Pending Processing</CardTitle>
            <Clock className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent><div className="text-2xl">{pendingTickets.length}</div></CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2"><CardTitle className="text-sm">Processed</CardTitle></CardHeader>
          <CardContent><div className="text-2xl">{processedTickets.length}</div></CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2">
            <CardTitle className="text-sm">Currently Processing</CardTitle>
            <BookOpen className="h-4 w-4 text-muted-foreground" />
          </CardHeader>
          <CardContent><div className="text-2xl">{processingId ? 1 : 0}</div></CardContent>
        </Card>
      </div>

      {/* Processing Form */}
      {processingId && (
        <Card className="border-brand-secondary bg-brand-primary-light">
          <CardHeader>
            <CardTitle>Create Knowledge Base Article</CardTitle>
            <CardDescription>
              Extract useful knowledge from resolved ticket: {reads.getTicketById(processingId)?.ticketNumber}
            </CardDescription>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="space-y-2">
              <Label>Article Title</Label>
              <Input value={kbTitle} onChange={(e) => setKbTitle(e.target.value)} />
            </div>
            <div className="space-y-2">
              <Label>Solution / Resolution Steps</Label>
              <Textarea
                value={kbSolution}
                onChange={(e) => setKbSolution(e.target.value)}
                rows={8}
                placeholder="Document the solution steps, root cause, and any preventive measures..."
              />
            </div>
            <div className="flex gap-2">
              <Button onClick={handleSaveKB} disabled={saving}>
                {saving && <Loader2 className="size-4 mr-2 animate-spin" />}
                Save to Knowledge Base
              </Button>
              <Button variant="outline" onClick={() => setProcessingId(null)}>Cancel</Button>
            </div>
          </CardContent>
        </Card>
      )}

      {/* Pending Tickets */}
      <Card>
        <CardHeader>
          <CardTitle>Tickets Pending KB Processing</CardTitle>
          <CardDescription>Resolved tickets that may have useful knowledge to extract</CardDescription>
        </CardHeader>
        <CardContent>
          {pendingTickets.length === 0 ? (
            <div className="text-center py-8 text-muted-foreground">
              No tickets pending KB processing
            </div>
          ) : (
            <div className="space-y-3">
              {pendingTickets.map(ticket => {
                const ticketType = reads.getTicketTypeById(ticket.type);
                return (
                  <div key={ticket.id} className="border rounded-lg p-4">
                    <div className="flex items-start justify-between">
                      <div>
                        <div className="flex items-center gap-2 mb-1">
                          <span className="font-mono text-sm">{ticket.ticketNumber}</span>
                          <Badge variant="outline">{ticketType?.name}</Badge>
                        </div>
                        <p className="mb-1">{ticket.title}</p>
                        <p className="text-sm text-muted-foreground line-clamp-2">{ticket.description}</p>
                      </div>
                      <div className="flex gap-2 flex-shrink-0">
                        <Button size="sm" onClick={() => handleStartProcessing(ticket.id)}>
                          <BookOpen className="size-4 mr-1" /> Process
                        </Button>
                        <Button size="sm" variant="outline" onClick={() => handleSkip(ticket.id)}>
                          Skip
                        </Button>
                      </div>
                    </div>
                  </div>
                );
              })}
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}