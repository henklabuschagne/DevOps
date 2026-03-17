import { Button } from '../ui/button';
import { Card, CardContent } from '../ui/card';
import { 
  FileText, 
  Users, 
  Inbox, 
  Building2, 
  Tags, 
  BookOpen, 
  Bell, 
  Search,
  PlusCircle,
  AlertCircle
} from 'lucide-react';

interface EmptyStateProps {
  title: string;
  description: string;
  icon?: React.ReactNode;
  action?: {
    label: string;
    onClick: () => void;
  };
}

export function EmptyState({ title, description, icon, action }: EmptyStateProps) {
  return (
    <Card>
      <CardContent className="flex flex-col items-center justify-center py-16 px-4 text-center">
        <div className="rounded-full bg-muted p-4 mb-4">
          {icon || <Inbox className="h-8 w-8 text-muted-foreground" />}
        </div>
        <h3 className="text-lg font-semibold mb-2">{title}</h3>
        <p className="text-sm text-muted-foreground max-w-md mb-6">{description}</p>
        {action && (
          <Button onClick={action.onClick}>
            <PlusCircle className="h-4 w-4 mr-2" />
            {action.label}
          </Button>
        )}
      </CardContent>
    </Card>
  );
}

// Specific Empty States
export function EmptyTickets({ onCreate }: { onCreate?: () => void }) {
  return (
    <EmptyState
      icon={<FileText className="h-8 w-8 text-muted-foreground" />}
      title="No tickets found"
      description="Get started by creating your first ticket or adjust your filters to see more results."
      action={onCreate ? { label: 'Create Ticket', onClick: onCreate } : undefined}
    />
  );
}

export function EmptyUsers({ onCreate }: { onCreate?: () => void }) {
  return (
    <EmptyState
      icon={<Users className="h-8 w-8 text-muted-foreground" />}
      title="No users found"
      description="Add team members to start collaborating on tickets."
      action={onCreate ? { label: 'Add User', onClick: onCreate } : undefined}
    />
  );
}

export function EmptyClients({ onCreate }: { onCreate?: () => void }) {
  return (
    <EmptyState
      icon={<Building2 className="h-8 w-8 text-muted-foreground" />}
      title="No clients found"
      description="Add clients to organize and manage tickets by organization."
      action={onCreate ? { label: 'Add Client', onClick: onCreate } : undefined}
    />
  );
}

export function EmptyKnowledgeBase({ onCreate }: { onCreate?: () => void }) {
  return (
    <EmptyState
      icon={<BookOpen className="h-8 w-8 text-muted-foreground" />}
      title="No articles found"
      description="Build your knowledge base by creating helpful articles for your team."
      action={onCreate ? { label: 'Create Article', onClick: onCreate } : undefined}
    />
  );
}

export function EmptyNotifications() {
  return (
    <EmptyState
      icon={<Bell className="h-8 w-8 text-muted-foreground" />}
      title="No notifications"
      description="You're all caught up! New notifications will appear here."
    />
  );
}

export function EmptySearchResults() {
  return (
    <EmptyState
      icon={<Search className="h-8 w-8 text-muted-foreground" />}
      title="No results found"
      description="Try adjusting your search terms or filters to find what you're looking for."
    />
  );
}

export function EmptyTags({ onCreate }: { onCreate?: () => void }) {
  return (
    <EmptyState
      icon={<Tags className="h-8 w-8 text-muted-foreground" />}
      title="No tags found"
      description="Create tags to categorize and organize your tickets."
      action={onCreate ? { label: 'Create Tag', onClick: onCreate } : undefined}
    />
  );
}

export function EmptyComments() {
  return (
    <EmptyState
      icon={<Inbox className="h-8 w-8 text-muted-foreground" />}
      title="No comments yet"
      description="Be the first to add a comment to this ticket."
    />
  );
}

export function EmptyActivity() {
  return (
    <EmptyState
      icon={<AlertCircle className="h-8 w-8 text-muted-foreground" />}
      title="No activity yet"
      description="Activity will appear here as actions are taken in the system."
    />
  );
}

// Generic list empty state
export function EmptyList({ 
  title = "No items found", 
  description = "There are no items to display at the moment.",
  onCreate
}: { 
  title?: string; 
  description?: string;
  onCreate?: () => void;
}) {
  return (
    <EmptyState
      title={title}
      description={description}
      action={onCreate ? { label: 'Create New', onClick: onCreate } : undefined}
    />
  );
}

// Compact empty state for smaller sections
export function CompactEmptyState({ 
  message = "No data available",
  icon
}: { 
  message?: string;
  icon?: React.ReactNode;
}) {
  return (
    <div className="flex flex-col items-center justify-center py-8 text-center">
      <div className="text-muted-foreground mb-2">
        {icon || <Inbox className="h-6 w-6" />}
      </div>
      <p className="text-sm text-muted-foreground">{message}</p>
    </div>
  );
}
