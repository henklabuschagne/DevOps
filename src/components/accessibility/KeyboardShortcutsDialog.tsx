import { useState } from 'react';
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from '../ui/dialog';
import { Button } from '../ui/button';
import { Card, CardContent } from '../ui/card';
import { Badge } from '../ui/badge';
import { Keyboard, X } from 'lucide-react';
import { KeyboardShortcut, formatShortcut, useKeyboardShortcut } from '../../utils/keyboard-shortcuts';

interface KeyboardShortcutsDialogProps {
  shortcuts: KeyboardShortcut[];
}

export function KeyboardShortcutsDialog({ shortcuts }: KeyboardShortcutsDialogProps) {
  const [open, setOpen] = useState(false);

  // Show dialog with Shift+?
  useKeyboardShortcut('?', () => setOpen(true), { shift: true });

  // Group shortcuts by category
  const groupedShortcuts = shortcuts.reduce((acc, shortcut) => {
    const category = getCategoryFromDescription(shortcut.description);
    if (!acc[category]) {
      acc[category] = [];
    }
    acc[category].push(shortcut);
    return acc;
  }, {} as Record<string, KeyboardShortcut[]>);

  return (
    <>
      <Button
        variant="ghost"
        size="sm"
        onClick={() => setOpen(true)}
        className="gap-2"
        aria-label="Show keyboard shortcuts"
      >
        <Keyboard className="h-4 w-4" />
        <span className="hidden sm:inline">Shortcuts</span>
      </Button>

      <Dialog open={open} onOpenChange={setOpen}>
        <DialogContent className="max-w-2xl max-h-[80vh] overflow-y-auto">
          <DialogHeader>
            <div className="flex items-center justify-between">
              <div className="flex items-center gap-3">
                <Keyboard className="h-6 w-6" />
                <div>
                  <DialogTitle>Keyboard Shortcuts</DialogTitle>
                  <DialogDescription>
                    Navigate faster with keyboard shortcuts
                  </DialogDescription>
                </div>
              </div>
              <Button
                variant="ghost"
                size="icon"
                onClick={() => setOpen(false)}
                aria-label="Close"
              >
                <X className="h-4 w-4" />
              </Button>
            </div>
          </DialogHeader>

          <div className="space-y-6 mt-4">
            {Object.entries(groupedShortcuts).map(([category, categoryShortcuts]) => (
              <div key={category}>
                <h3 className="text-sm font-semibold mb-3 text-muted-foreground uppercase tracking-wide">
                  {category}
                </h3>
                <Card>
                  <CardContent className="p-0">
                    <div className="divide-y">
                      {categoryShortcuts.map((shortcut, index) => (
                        <div
                          key={index}
                          className="flex items-center justify-between p-3 hover:bg-muted/50 transition-colors"
                        >
                          <span className="text-sm">{shortcut.description}</span>
                          <Badge variant="secondary" className="font-mono">
                            {formatShortcut(shortcut)}
                          </Badge>
                        </div>
                      ))}
                    </div>
                  </CardContent>
                </Card>
              </div>
            ))}
          </div>

          <div className="mt-6 p-4 bg-muted rounded-lg">
            <p className="text-xs text-muted-foreground text-center">
              Press <Badge variant="outline" className="mx-1">Shift</Badge> + 
              <Badge variant="outline" className="mx-1">?</Badge> to open this dialog
            </p>
          </div>
        </DialogContent>
      </Dialog>
    </>
  );
}

function getCategoryFromDescription(description: string): string {
  const lowerDesc = description.toLowerCase();
  
  if (lowerDesc.includes('go to') || lowerDesc.includes('navigate')) {
    return 'Navigation';
  }
  if (lowerDesc.includes('create') || lowerDesc.includes('save') || lowerDesc.includes('delete') || lowerDesc.includes('edit')) {
    return 'Actions';
  }
  if (lowerDesc.includes('search') || lowerDesc.includes('filter')) {
    return 'Search & Filters';
  }
  if (lowerDesc.includes('select') || lowerDesc.includes('next') || lowerDesc.includes('previous')) {
    return 'List Navigation';
  }
  
  return 'General';
}
