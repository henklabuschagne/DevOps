import { useState, useRef, useEffect } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Input } from './ui/input';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Badge } from './ui/badge';
import { ScrollArea } from './ui/scroll-area';
import { Alert, AlertDescription } from './ui/alert';
import { Send, Loader2, CheckCircle, Lightbulb, BookOpen, Video, FileText, ExternalLink } from 'lucide-react';

interface Message {
  id: string;
  role: 'user' | 'assistant';
  content: string;
  timestamp: Date;
  suggestions?: KBSuggestion[];
}

interface KBSuggestion {
  id: string;
  type: 'solution' | 'workaround' | 'training' | 'documentation';
  title: string;
  description: string;
  relevance: number;
  link?: string;
}

interface KnowledgeBaseChatProps {
  context: string;
  userRole: 'delivery' | 'devops';
  ticketType?: string;
  ticketId?: string;
  userId: string;
  onClose: () => void;
  onTicketPrevented?: () => void;
}

export function KnowledgeBaseChat({ context, userRole, ticketType, ticketId, userId, onClose, onTicketPrevented }: KnowledgeBaseChatProps) {
  const { actions } = useAppStore();
  const [messages, setMessages] = useState<Message[]>([]);
  const [input, setInput] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const messagesEndRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const initialMessage: Message = {
      id: '1',
      role: 'assistant',
      content: userRole === 'delivery'
        ? "Hi! I'm here to help you find solutions before creating a ticket. I've analyzed your issue and found some relevant resources."
        : "Hi! I'm here to help you solve this ticket. I've found some similar cases and solutions.",
      timestamp: new Date(),
      suggestions: generateSuggestions(context, ticketType),
    };
    setMessages([initialMessage]);
  }, [context, ticketType, userRole]);

  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [messages]);

  const generateSuggestions = (ctx: string, type?: string): KBSuggestion[] => {
    const lower = ctx.toLowerCase();
    const suggestions: KBSuggestion[] = [];

    if (lower.includes('deploy') || lower.includes('deployment')) {
      suggestions.push(
        { id: 'kb-1', type: 'solution', title: 'Pre-Deployment Checklist', description: 'Verify environment variables, database migrations, and dependency versions before deploying.', relevance: 0.95 },
        { id: 'kb-2', type: 'workaround', title: 'Rollback Procedures', description: 'If deployment fails: stop traffic, revert to previous version, verify database state.', relevance: 0.88 },
      );
    }
    if (lower.includes('access') || lower.includes('permission')) {
      suggestions.push(
        { id: 'kb-3', type: 'solution', title: 'Self-Service Access Portal', description: 'Request access through our self-service portal for faster processing.', relevance: 0.92 },
      );
    }
    if (lower.includes('slow') || lower.includes('performance') || lower.includes('timeout')) {
      suggestions.push(
        { id: 'kb-4', type: 'solution', title: 'Performance Troubleshooting Guide', description: 'Check monitoring dashboards, review recent changes, analyze logs, identify bottlenecks.', relevance: 0.93 },
        { id: 'kb-5', type: 'workaround', title: 'Temporary Performance Fixes', description: 'Clear caches, restart services, scale horizontally, enable query optimization.', relevance: 0.87 },
      );
    }
    if (lower.includes('build') || lower.includes('pipeline') || lower.includes('ci/cd')) {
      suggestions.push(
        { id: 'kb-6', type: 'solution', title: 'Common Build Failures', description: 'Usually caused by dependency conflicts, missing env vars, or cache issues. Try clearing cache.', relevance: 0.90 },
      );
    }
    if (lower.includes('ssl') || lower.includes('certificate')) {
      suggestions.push(
        { id: 'kb-7', type: 'solution', title: 'SSL Certificate Renewal', description: 'Use our automated certificate management or follow the manual renewal process.', relevance: 0.94 },
      );
    }
    if (suggestions.length === 0) {
      suggestions.push(
        { id: 'kb-gen', type: 'documentation', title: 'General Troubleshooting Guide', description: 'Start here for general troubleshooting steps.', relevance: 0.75 },
      );
    }
    return suggestions.sort((a, b) => b.relevance - a.relevance).slice(0, 5);
  };

  const handleSend = async () => {
    if (!input.trim()) return;
    const userMessage: Message = { id: Date.now().toString(), role: 'user', content: input, timestamp: new Date() };
    setMessages(prev => [...prev, userMessage]);

    // Fire-and-forget: log interaction
    actions.addKBInteraction({ userId, userRole, context, query: input, ticketType, ticketId, preventedTicket: false });

    const currentInput = input;
    setInput('');
    setIsLoading(true);

    await new Promise(r => setTimeout(r, 1200));
    const aiResponse: Message = {
      id: (Date.now() + 1).toString(),
      role: 'assistant',
      content: "I've analyzed your query and found some relevant information:",
      timestamp: new Date(),
      suggestions: generateSuggestions(currentInput, ticketType),
    };
    setMessages(prev => [...prev, aiResponse]);
    setIsLoading(false);
  };

  const handleKeyPress = (e: React.KeyboardEvent) => {
    if (e.key === 'Enter' && !e.shiftKey) { e.preventDefault(); handleSend(); }
  };

  const getSuggestionIcon = (type: string) => {
    switch (type) {
      case 'solution': return <CheckCircle className="size-4 text-brand-success" />;
      case 'workaround': return <Lightbulb className="size-4 text-yellow-600" />;
      case 'training': return <Video className="size-4 text-brand-primary" />;
      case 'documentation': return <BookOpen className="size-4 text-purple-600" />;
      default: return <FileText className="size-4" />;
    }
  };

  const getSuggestionColor = (type: string) => {
    switch (type) {
      case 'solution': return 'border-brand-success-mid bg-brand-success-light';
      case 'workaround': return 'border-brand-warning-mid bg-brand-warning-light';
      case 'training': return 'border-blue-200 bg-blue-50';
      case 'documentation': return 'border-purple-200 bg-purple-50';
      default: return 'border-border bg-muted';
    }
  };

  return (
    <div className="fixed inset-0 bg-black/50 z-50 flex items-center justify-center p-4">
      <Card className="w-full max-w-4xl h-[80vh] flex flex-col">
        <CardHeader className="border-b">
          <div className="flex items-center justify-between">
            <div>
              <CardTitle>Knowledge Base Assistant</CardTitle>
              <CardDescription>
                {userRole === 'delivery' ? 'Find solutions before creating a ticket' : 'Get help solving this ticket'}
              </CardDescription>
            </div>
            <Button variant="outline" onClick={onClose}>Close</Button>
          </div>
        </CardHeader>

        <CardContent className="flex-1 overflow-hidden p-0 flex flex-col">
          <ScrollArea className="flex-1 p-6">
            <div className="space-y-4">
              {messages.map(message => (
                <div key={message.id} className={`flex ${message.role === 'user' ? 'justify-end' : 'justify-start'}`}>
                  <div className={`max-w-[80%] ${message.role === 'user' ? 'bg-primary text-primary-foreground' : 'bg-muted'} rounded-lg p-4`}>
                    <p className="whitespace-pre-wrap">{message.content}</p>
                    {message.suggestions && (
                      <div className="mt-4 space-y-2">
                        {message.suggestions.map(suggestion => (
                          <div key={suggestion.id} className={`border rounded-lg p-3 ${getSuggestionColor(suggestion.type)}`}>
                            <div className="flex items-start gap-2">
                              {getSuggestionIcon(suggestion.type)}
                              <div className="flex-1">
                                <div className="flex items-center justify-between mb-1">
                                  <p className="text-sm">{suggestion.title}</p>
                                  <Badge variant="outline" className="text-xs">{Math.round(suggestion.relevance * 100)}%</Badge>
                                </div>
                                <p className="text-sm text-muted-foreground">{suggestion.description}</p>
                                {suggestion.link && (
                                  <Button variant="link" size="sm" className="h-auto p-0 mt-2">
                                    View Resource <ExternalLink className="size-3 ml-1" />
                                  </Button>
                                )}
                              </div>
                            </div>
                          </div>
                        ))}
                      </div>
                    )}
                    <p className="text-xs opacity-70 mt-2">{message.timestamp.toLocaleTimeString()}</p>
                  </div>
                </div>
              ))}
              {isLoading && (
                <div className="flex justify-start">
                  <div className="bg-muted rounded-lg p-4 flex items-center gap-2">
                    <Loader2 className="size-4 animate-spin" />
                    <span className="text-sm">Searching knowledge base...</span>
                  </div>
                </div>
              )}
              <div ref={messagesEndRef} />
            </div>
          </ScrollArea>

          <div className="border-t p-4">
            {userRole === 'delivery' && !ticketId && (
              <Alert className="mb-3 bg-brand-success-light border-brand-success-mid">
                <AlertDescription className="text-sm text-brand-main">
                  Found what you need?
                  <Button variant="link" size="sm" className="h-auto p-0 ml-2"
                    onClick={() => { onTicketPrevented?.(); onClose(); }}>
                    Mark as Resolved (no ticket needed)
                  </Button>
                </AlertDescription>
              </Alert>
            )}
            <div className="flex gap-2">
              <Input placeholder="Ask a question..." value={input} onChange={(e) => setInput(e.target.value)}
                onKeyDown={handleKeyPress} disabled={isLoading} />
              <Button onClick={handleSend} disabled={isLoading || !input.trim()}>
                <Send className="size-4" />
              </Button>
            </div>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}