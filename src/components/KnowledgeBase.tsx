import { useState } from 'react';
import { useAppStore } from '../hooks/useAppStore';
import { Button } from './ui/button';
import { Input } from './ui/input';
import { Badge } from './ui/badge';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { Search, BookOpen, Lightbulb } from 'lucide-react';

export function KnowledgeBase() {
  const { knowledgeBase, ticketTypes, reads } = useAppStore('knowledgeBase', 'ticketTypes');
  const [searchQuery, setSearchQuery] = useState('');
  const [selectedType, setSelectedType] = useState<string | null>(null);

  // Filter KB items
  let filteredItems = knowledgeBase;
  if (selectedType) {
    filteredItems = filteredItems.filter(item => item.ticketType === selectedType);
  }
  if (searchQuery) {
    const q = searchQuery.toLowerCase();
    filteredItems = filteredItems.filter(item =>
      item.title.toLowerCase().includes(q) || item.solution.toLowerCase().includes(q)
    );
  }

  // Group by ticket type
  const typeGroups = new Map<string, typeof knowledgeBase>();
  knowledgeBase.forEach(item => {
    const group = typeGroups.get(item.ticketType) || [];
    group.push(item);
    typeGroups.set(item.ticketType, group);
  });

  return (
    <div className="space-y-6">
      <Card>
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <BookOpen className="h-6 w-6" />
            Knowledge Base
          </CardTitle>
          <CardDescription>
            Browse solutions and documentation for common issues
          </CardDescription>
        </CardHeader>
        <CardContent className="space-y-4">
          <div className="flex gap-2">
            <div className="relative flex-1">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 size-4 text-muted-foreground" />
              <Input
                placeholder="Search knowledge base..."
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                className="pl-9"
              />
            </div>
          </div>

          <div className="flex flex-wrap gap-2">
            <Button
              size="sm"
              variant={selectedType === null ? 'default' : 'outline'}
              onClick={() => setSelectedType(null)}
            >
              All ({knowledgeBase.length})
            </Button>
            {Array.from(typeGroups.entries()).map(([typeId, items]) => {
              const tt = reads.getTicketTypeById(typeId);
              return (
                <Button
                  key={typeId}
                  size="sm"
                  variant={selectedType === typeId ? 'default' : 'outline'}
                  onClick={() => setSelectedType(typeId)}
                >
                  {tt?.name || typeId}
                  <Badge variant="secondary" className="ml-2">{items.length}</Badge>
                </Button>
              );
            })}
          </div>
        </CardContent>
      </Card>

      {/* KB Items */}
      {filteredItems.length === 0 ? (
        <Card>
          <CardContent className="py-8 text-center text-muted-foreground">
            {searchQuery ? 'No articles found. Try a different search term.' : 'No knowledge base entries yet.'}
          </CardContent>
        </Card>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {filteredItems.map(item => {
            const tt = reads.getTicketTypeById(item.ticketType);
            return (
              <Card key={item.id} className="hover:shadow-md transition-shadow">
                <CardHeader>
                  <div className="flex items-start gap-2">
                    <Lightbulb className="size-5 text-yellow-500 mt-0.5 flex-shrink-0" />
                    <div>
                      <CardTitle className="text-base">{item.title}</CardTitle>
                      <CardDescription>
                        <Badge variant="outline" className="mt-1">{tt?.name || item.ticketType}</Badge>
                        {item.similarity > 0 && (
                          <Badge variant="secondary" className="ml-2">
                            {Math.round(item.similarity * 100)}% match
                          </Badge>
                        )}
                      </CardDescription>
                    </div>
                  </div>
                </CardHeader>
                <CardContent>
                  <p className="text-sm text-muted-foreground whitespace-pre-wrap">{item.solution}</p>
                </CardContent>
              </Card>
            );
          })}
        </div>
      )}
    </div>
  );
}
