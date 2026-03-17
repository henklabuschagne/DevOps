import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router';
import { useAppStore } from '../hooks/useAppStore';
import { KnowledgeBaseChat } from './KnowledgeBaseChat';
import { DashboardLayout, getDeliveryNav } from './DashboardLayout';
import { ArrowLeft, Sparkles, BookOpen, Lightbulb, Send, HelpCircle, Building2, Loader2 } from 'lucide-react';
import { Button } from './ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Input } from './ui/input';
import { Label } from './ui/label';
import { Textarea } from './ui/textarea';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from './ui/select';
import { Badge } from './ui/badge';
import { Alert, AlertDescription } from './ui/alert';
import { toast } from 'sonner@2.0.3';

export function CreateTicket() {
  const navigate = useNavigate();
  const { currentUser, ticketTypes, clients, reads, actions } = useAppStore('currentUser', 'ticketTypes', 'clients');

  const [description, setDescription] = useState('');
  const [title, setTitle] = useState('');
  const [detectedType, setDetectedType] = useState<string>('');
  const [selectedType, setSelectedType] = useState<string>('');
  const [selectedClient, setSelectedClient] = useState<string>('');
  const [priority, setPriority] = useState<'low' | 'medium' | 'high' | 'critical'>('medium');
  const [fieldValues, setFieldValues] = useState<Record<string, any>>({});
  const [showKBChat, setShowKBChat] = useState(false);
  const [isCreating, setIsCreating] = useState(false);

  // AI ticket type detection
  useEffect(() => {
    if (description.length > 20) {
      const detected = reads.detectTicketType(description);
      setDetectedType(detected);
      if (!selectedType) {
        setSelectedType(detected);
      }
    }
  }, [description]);

  // Get similar KB items
  const similarItems = description.length > 20 && selectedType
    ? reads.getSimilarKBItems(description, selectedType)
    : [];

  const handleFieldChange = (fieldId: string, value: any) => {
    setFieldValues(prev => ({ ...prev, [fieldId]: value }));
  };

  const handleSubmit = async () => {
    const selectedTicketType = ticketTypes.find(t => t.id === selectedType);
    if (!selectedTicketType || !currentUser) return;

    if (!title || !description) {
      toast.error('Please provide a title and description');
      return;
    }

    // Validate required fields
    const requiredFields = selectedTicketType.fields.filter(f => f.required);
    const missingFields = requiredFields.filter(f => !fieldValues[f.id]);
    if (missingFields.length > 0) {
      toast.error(`Please fill in: ${missingFields.map(f => f.name).join(', ')}`);
      return;
    }

    setIsCreating(true);

    // Get auto-assigned DevOps team member
    const assigneeResult = await actions.getNextAssignee(selectedType);
    const assignedTo = assigneeResult.success ? (assigneeResult.data || '') : '';

    const result = await actions.createTicket({
      type: selectedType,
      title,
      description,
      status: 'open',
      priority,
      createdBy: currentUser.id,
      assignedTo,
      fieldData: fieldValues,
    });

    setIsCreating(false);

    if (result.success) {
      toast.success(`Ticket ${result.data.ticketNumber} created successfully`);
      navigate('/delivery');
    } else {
      toast.error(result.error.message);
    }
  };

  const selectedTicketType = ticketTypes.find(t => t.id === selectedType);
  const detectedTicketType = ticketTypes.find(t => t.id === detectedType);

  if (!currentUser) return null;

  return (
    <DashboardLayout navSections={getDeliveryNav(0)} roleLabel="Delivery Team">
      <div className="space-y-6">
        <div className="flex items-center gap-4">
          <Button variant="ghost" onClick={() => navigate('/delivery')}>
            <ArrowLeft className="size-4 mr-2" />
            Back
          </Button>
          <div>
            <h1 className="text-3xl mb-1">Create New Ticket</h1>
            <p className="text-muted-foreground">Describe your issue and the system will help categorize it</p>
          </div>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          {/* Main Form */}
          <div className="lg:col-span-2">
            <Card>
              <CardContent className="pt-6 space-y-6">
                {/* Client Selection */}
                <div className="space-y-2">
                  <Label htmlFor="client">Client</Label>
                  <Select value={selectedClient} onValueChange={setSelectedClient}>
                    <SelectTrigger id="client">
                      <SelectValue placeholder="Select a client..." />
                    </SelectTrigger>
                    <SelectContent>
                      {clients.filter(c => c.status === 'active').map(client => (
                        <SelectItem key={client.id} value={client.id}>
                          <div className="flex items-center gap-2">
                            <Building2 className="size-4" />
                            <span>{client.name}</span>
                          </div>
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>

                {/* Description */}
                <div className="space-y-2">
                  <div className="flex items-center justify-between">
                    <Label htmlFor="description">Issue Description *</Label>
                    <Button
                      type="button"
                      variant="outline"
                      size="sm"
                      onClick={() => setShowKBChat(true)}
                      disabled={!description || description.length < 20}
                    >
                      <HelpCircle className="size-4 mr-2" />
                      Check for Help
                    </Button>
                  </div>
                  <Textarea
                    id="description"
                    placeholder="Describe your issue in detail. The system will automatically detect the ticket type..."
                    value={description}
                    onChange={(e) => setDescription(e.target.value)}
                    rows={4}
                  />
                  {detectedTicketType && (
                    <div className="flex items-center gap-2 text-sm">
                      <Sparkles className="size-4 text-purple-500" />
                      <span className="text-muted-foreground">AI detected ticket type:</span>
                      <Badge variant="outline" className="bg-purple-50">
                        {detectedTicketType.name}
                      </Badge>
                    </div>
                  )}
                </div>

                {/* KB Suggestions */}
                {similarItems.length > 0 && (
                  <Alert className="bg-brand-primary-light border-brand-secondary">
                    <BookOpen className="size-4 text-brand-primary" />
                    <AlertDescription>
                      <div className="space-y-2">
                        <p className="font-medium text-brand-main">Similar issues found in knowledge base:</p>
                        {similarItems.map(kb => (
                          <div key={kb.id} className="pl-4 border-l-2 border-brand-secondary">
                            <div className="flex items-start gap-2">
                              <Lightbulb className="size-4 text-brand-primary mt-0.5 flex-shrink-0" />
                              <div>
                                <p className="text-sm font-medium text-brand-main">{kb.title}</p>
                                <p className="text-sm text-brand-primary mt-1">{kb.solution}</p>
                                <Badge variant="outline" className="mt-2 text-xs">
                                  {Math.round(kb.similarity * 100)}% match
                                </Badge>
                              </div>
                            </div>
                          </div>
                        ))}
                      </div>
                    </AlertDescription>
                  </Alert>
                )}

                {/* Title */}
                <div className="space-y-2">
                  <Label htmlFor="title">Title *</Label>
                  <Input
                    id="title"
                    placeholder="Brief summary of the issue"
                    value={title}
                    onChange={(e) => setTitle(e.target.value)}
                  />
                </div>

                {/* Ticket Type */}
                <div className="space-y-2">
                  <Label htmlFor="type">Ticket Type *</Label>
                  <Select value={selectedType} onValueChange={setSelectedType}>
                    <SelectTrigger id="type">
                      <SelectValue placeholder="Select ticket type..." />
                    </SelectTrigger>
                    <SelectContent>
                      {ticketTypes.map(type => (
                        <SelectItem key={type.id} value={type.id}>
                          {type.name}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                  {selectedTicketType && (
                    <p className="text-sm text-muted-foreground">{selectedTicketType.description}</p>
                  )}
                </div>

                {/* Priority */}
                <div className="space-y-2">
                  <Label htmlFor="priority">Priority *</Label>
                  <Select value={priority} onValueChange={(v: any) => setPriority(v)}>
                    <SelectTrigger id="priority">
                      <SelectValue />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="low">Low</SelectItem>
                      <SelectItem value="medium">Medium</SelectItem>
                      <SelectItem value="high">High</SelectItem>
                      <SelectItem value="critical">Critical</SelectItem>
                    </SelectContent>
                  </Select>
                </div>

                {/* Dynamic Fields */}
                {selectedTicketType && selectedTicketType.fields.length > 0 && (
                  <div className="space-y-4 pt-4 border-t">
                    <h3>Additional Information</h3>
                    {selectedTicketType.fields.map(field => (
                      <div key={field.id} className="space-y-2">
                        <Label htmlFor={field.id}>
                          {field.name} {field.required && '*'}
                        </Label>
                        {field.type === 'text' && (
                          <Input
                            id={field.id}
                            value={fieldValues[field.id] || ''}
                            onChange={(e) => handleFieldChange(field.id, e.target.value)}
                          />
                        )}
                        {field.type === 'textarea' && (
                          <Textarea
                            id={field.id}
                            value={fieldValues[field.id] || ''}
                            onChange={(e) => handleFieldChange(field.id, e.target.value)}
                            rows={3}
                          />
                        )}
                        {field.type === 'select' && (
                          <Select
                            value={fieldValues[field.id] || ''}
                            onValueChange={(v) => handleFieldChange(field.id, v)}
                          >
                            <SelectTrigger id={field.id}>
                              <SelectValue placeholder="Select an option..." />
                            </SelectTrigger>
                            <SelectContent>
                              {field.options?.map(option => (
                                <SelectItem key={option} value={option}>{option}</SelectItem>
                              ))}
                            </SelectContent>
                          </Select>
                        )}
                        {field.type === 'date' && (
                          <Input
                            id={field.id}
                            type="date"
                            value={fieldValues[field.id] || ''}
                            onChange={(e) => handleFieldChange(field.id, e.target.value)}
                          />
                        )}
                        {field.type === 'number' && (
                          <Input
                            id={field.id}
                            type="number"
                            value={fieldValues[field.id] || ''}
                            onChange={(e) => handleFieldChange(field.id, e.target.value)}
                          />
                        )}
                      </div>
                    ))}
                  </div>
                )}

                {/* Submit */}
                <div className="flex justify-end gap-2 pt-4">
                  <Button variant="outline" onClick={() => navigate('/delivery')}>
                    Cancel
                  </Button>
                  <Button onClick={handleSubmit} disabled={isCreating}>
                    {isCreating ? (
                      <>
                        <Loader2 className="size-4 mr-2 animate-spin" />
                        Creating...
                      </>
                    ) : (
                      <>
                        <Send className="size-4 mr-2" />
                        Create Ticket
                      </>
                    )}
                  </Button>
                </div>
              </CardContent>
            </Card>
          </div>

          {/* Sidebar */}
          <div className="lg:col-span-1">
            <Card>
              <CardContent className="py-12 text-center">
                <Building2 className="size-12 mx-auto mb-4 text-muted-foreground opacity-50" />
                <p className="text-sm text-muted-foreground">
                  {selectedClient
                    ? `Client: ${clients.find(c => c.id === selectedClient)?.name}`
                    : 'Select a client to view context'}
                </p>
              </CardContent>
            </Card>
          </div>
        </div>
      </div>

      {/* KB Chat Modal */}
      {showKBChat && (
        <KnowledgeBaseChat
          context={description}
          userRole="delivery"
          ticketType={selectedType}
          userId={currentUser?.id || ''}
          onClose={() => setShowKBChat(false)}
          onTicketPrevented={() => {
            setDescription('');
            setTitle('');
            setFieldValues({});
          }}
        />
      )}
    </DashboardLayout>
  );
}