// Example component demonstrating all production-ready features
import { useState, useEffect } from 'react';
import { Card, CardContent, CardHeader, CardTitle } from '../ui/card';
import { Button } from '../ui/button';
import { Input } from '../ui/input';
import { LoadingButton } from '../ui/loading-button';
import { ErrorBoundary } from '../ui/error-boundary';
import { TableSkeleton } from '../loading/LoadingSkeletons';
import { EmptyTickets, EmptySearchResults } from '../empty-states/EmptyStates';
import { useDebounce, useLocalStorage, useBreakpoint } from '../../utils/performance';
import { useKeyboardShortcut, useKeyboardShortcuts, KeyboardShortcut } from '../../utils/keyboard-shortcuts';
import { OnboardingTour, useOnboardingTour, TourStep } from '../onboarding/OnboardingTour';
import { KeyboardShortcutsDialog } from '../accessibility/KeyboardShortcutsDialog';
import { Search, Plus, RefreshCw } from 'lucide-react';
import { toast } from 'sonner';

interface Ticket {
  id: number;
  title: string;
  status: string;
  priority: string;
}

export function TicketListWithPolish() {
  // State management
  const [tickets, setTickets] = useState<Ticket[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [searchTerm, setSearchTerm] = useState('');
  const [selectedIndex, setSelectedIndex] = useState(0);

  // Performance hooks
  const debouncedSearch = useDebounce(searchTerm, 300);
  const [savedFilters, setSavedFilters] = useLocalStorage('ticket-filters', {});
  const { isMobile, isTablet, isDesktop } = useBreakpoint();

  // Onboarding tour
  const { isOpen, handleComplete, handleSkip } = useOnboardingTour('ticket-list-tour');

  const tourSteps: TourStep[] = [
    {
      target: '#search-input',
      title: 'Search Tickets',
      content: 'Quickly find tickets by typing here. Results update as you type.',
      placement: 'bottom',
    },
    {
      target: '#create-ticket-btn',
      title: 'Create New Ticket',
      content: 'Click here or press Ctrl+N to create a new ticket.',
      placement: 'bottom',
    },
    {
      target: '#refresh-btn',
      title: 'Refresh List',
      content: 'Refresh the ticket list or press R key.',
      placement: 'left',
    },
  ];

  // Keyboard shortcuts
  const shortcuts: KeyboardShortcut[] = [
    {
      key: 'n',
      ctrl: true,
      description: 'Create new ticket',
      action: handleCreate,
    },
    {
      key: 'r',
      description: 'Refresh ticket list',
      action: loadTickets,
    },
    {
      key: 'k',
      ctrl: true,
      description: 'Focus search',
      action: () => document.getElementById('search-input')?.focus(),
    },
    {
      key: 'j',
      description: 'Select next ticket',
      action: () => setSelectedIndex((prev) => Math.min(prev + 1, tickets.length - 1)),
    },
    {
      key: 'k',
      description: 'Select previous ticket',
      action: () => setSelectedIndex((prev) => Math.max(prev - 1, 0)),
    },
  ];

  useKeyboardShortcuts(shortcuts);

  // Load tickets
  useEffect(() => {
    loadTickets();
  }, []);

  // Search effect
  useEffect(() => {
    if (debouncedSearch) {
      searchTickets(debouncedSearch);
    } else {
      loadTickets();
    }
  }, [debouncedSearch]);

  async function loadTickets() {
    setLoading(true);
    setError(null);
    try {
      // Simulate API call
      await new Promise((resolve) => setTimeout(resolve, 1000));
      
      const mockTickets: Ticket[] = [
        { id: 1, title: 'Fix login bug', status: 'open', priority: 'high' },
        { id: 2, title: 'Update documentation', status: 'in_progress', priority: 'medium' },
        { id: 3, title: 'Add dark mode', status: 'resolved', priority: 'low' },
      ];
      
      setTickets(mockTickets);
      toast.success('Tickets loaded successfully');
    } catch (err) {
      const errorMessage = err instanceof Error ? err.message : 'Failed to load tickets';
      setError(errorMessage);
      toast.error(errorMessage);
    } finally {
      setLoading(false);
    }
  }

  async function searchTickets(query: string) {
    // Simulate search
    setLoading(true);
    try {
      await new Promise((resolve) => setTimeout(resolve, 500));
      const filtered = tickets.filter((t) =>
        t.title.toLowerCase().includes(query.toLowerCase())
      );
      setTickets(filtered);
    } finally {
      setLoading(false);
    }
  }

  function handleCreate() {
    toast.success('Create ticket dialog would open here');
  }

  function handleTicketClick(ticket: Ticket) {
    toast.info(`Opening ticket: ${ticket.title}`);
  }

  // Loading state
  if (loading && tickets.length === 0) {
    return (
      <Card>
        <CardHeader>
          <CardTitle>Tickets</CardTitle>
        </CardHeader>
        <CardContent>
          <TableSkeleton rows={5} columns={3} />
        </CardContent>
      </Card>
    );
  }

  // Error state
  if (error) {
    return (
      <Card>
        <CardContent className="py-8">
          <div className="text-center text-red-500">
            <p>{error}</p>
            <Button onClick={loadTickets} className="mt-4">
              <RefreshCw className="h-4 w-4 mr-2" />
              Try Again
            </Button>
          </div>
        </CardContent>
      </Card>
    );
  }

  return (
    <ErrorBoundary>
      {/* Onboarding Tour */}
      <OnboardingTour
        steps={tourSteps}
        isOpen={isOpen}
        onComplete={handleComplete}
        onSkip={handleSkip}
      />

      <Card>
        <CardHeader>
          <div className="flex items-center justify-between gap-4">
            <CardTitle>Tickets</CardTitle>
            <div className="flex items-center gap-2">
              <KeyboardShortcutsDialog shortcuts={shortcuts} />
              <Button
                id="refresh-btn"
                variant="outline"
                size="sm"
                onClick={loadTickets}
                disabled={loading}
                aria-label="Refresh tickets (Press R)"
              >
                <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
              </Button>
              <LoadingButton
                id="create-ticket-btn"
                size="sm"
                onClick={handleCreate}
                aria-label="Create new ticket (Ctrl+N)"
              >
                <Plus className="h-4 w-4 mr-2" />
                {!isMobile && 'New Ticket'}
              </LoadingButton>
            </div>
          </div>
        </CardHeader>

        <CardContent className="space-y-4">
          {/* Search Input */}
          <div className="relative">
            <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 h-4 w-4 text-muted-foreground" />
            <Input
              id="search-input"
              type="text"
              placeholder="Search tickets... (Ctrl+K)"
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className="pl-9"
              aria-label="Search tickets"
            />
          </div>

          {/* Empty States */}
          {tickets.length === 0 && searchTerm ? (
            <EmptySearchResults />
          ) : tickets.length === 0 ? (
            <EmptyTickets onCreate={handleCreate} />
          ) : (
            /* Ticket List */
            <div className="space-y-2">
              {tickets.map((ticket, index) => (
                <Card
                  key={ticket.id}
                  className={`cursor-pointer transition-colors hover:bg-muted/50 ${
                    index === selectedIndex ? 'ring-2 ring-primary' : ''
                  }`}
                  onClick={() => handleTicketClick(ticket)}
                  role="button"
                  tabIndex={0}
                  aria-label={`Ticket: ${ticket.title}`}
                  onKeyDown={(e) => {
                    if (e.key === 'Enter' || e.key === ' ') {
                      e.preventDefault();
                      handleTicketClick(ticket);
                    }
                  }}
                >
                  <CardContent className="p-4">
                    <div className="flex items-center justify-between">
                      <div className="flex-1 min-w-0">
                        <h3 className="font-medium truncate">{ticket.title}</h3>
                        <div className="flex gap-2 mt-1">
                          <span className="text-xs text-muted-foreground">
                            {ticket.status}
                          </span>
                          <span className="text-xs text-muted-foreground">•</span>
                          <span className="text-xs text-muted-foreground">
                            {ticket.priority}
                          </span>
                        </div>
                      </div>
                      {!isMobile && (
                        <span className="text-xs text-muted-foreground">
                          #{ticket.id}
                        </span>
                      )}
                    </div>
                  </CardContent>
                </Card>
              ))}
            </div>
          )}

          {/* Mobile/Tablet/Desktop Info */}
          {process.env.NODE_ENV === 'development' && (
            <div className="text-xs text-muted-foreground text-center">
              Device: {isMobile ? 'Mobile' : isTablet ? 'Tablet' : 'Desktop'}
            </div>
          )}
        </CardContent>
      </Card>
    </ErrorBoundary>
  );
}
