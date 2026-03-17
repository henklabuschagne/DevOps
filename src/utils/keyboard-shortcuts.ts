import { useEffect, useCallback } from 'react';

export interface KeyboardShortcut {
  key: string;
  ctrl?: boolean;
  shift?: boolean;
  alt?: boolean;
  meta?: boolean;
  description: string;
  action: () => void;
}

// Global keyboard shortcuts hook
export function useKeyboardShortcuts(shortcuts: KeyboardShortcut[]) {
  const handleKeyDown = useCallback(
    (event: KeyboardEvent) => {
      for (const shortcut of shortcuts) {
        const ctrlMatch = shortcut.ctrl ? event.ctrlKey || event.metaKey : !event.ctrlKey && !event.metaKey;
        const shiftMatch = shortcut.shift ? event.shiftKey : !event.shiftKey;
        const altMatch = shortcut.alt ? event.altKey : !event.altKey;
        const metaMatch = shortcut.meta ? event.metaKey : !event.metaKey;

        if (
          event.key.toLowerCase() === shortcut.key.toLowerCase() &&
          ctrlMatch &&
          shiftMatch &&
          altMatch &&
          (shortcut.meta === undefined || metaMatch)
        ) {
          event.preventDefault();
          shortcut.action();
          break;
        }
      }
    },
    [shortcuts]
  );

  useEffect(() => {
    window.addEventListener('keydown', handleKeyDown);
    return () => {
      window.removeEventListener('keydown', handleKeyDown);
    };
  }, [handleKeyDown]);
}

// Predefined keyboard shortcuts for common actions
export const commonShortcuts = {
  // Navigation
  goHome: { key: 'h', ctrl: true, description: 'Go to home' },
  goToTickets: { key: 't', ctrl: true, description: 'Go to tickets' },
  goToDashboard: { key: 'd', ctrl: true, description: 'Go to dashboard' },
  
  // Actions
  createNew: { key: 'n', ctrl: true, description: 'Create new item' },
  search: { key: 'k', ctrl: true, description: 'Search' },
  save: { key: 's', ctrl: true, description: 'Save' },
  cancel: { key: 'Escape', description: 'Cancel/Close' },
  
  // List navigation
  selectNext: { key: 'j', description: 'Select next item' },
  selectPrevious: { key: 'k', description: 'Select previous item' },
  
  // Editing
  edit: { key: 'e', description: 'Edit selected item' },
  delete: { key: 'Delete', description: 'Delete selected item' },
  
  // Help
  showHelp: { key: '?', shift: true, description: 'Show keyboard shortcuts' },
};

// Format shortcut for display
export function formatShortcut(shortcut: KeyboardShortcut): string {
  const parts: string[] = [];
  
  if (shortcut.ctrl) parts.push('Ctrl');
  if (shortcut.shift) parts.push('Shift');
  if (shortcut.alt) parts.push('Alt');
  if (shortcut.meta) parts.push('⌘');
  
  parts.push(shortcut.key.toUpperCase());
  
  return parts.join('+');
}

// Check if element is input/textarea
export function isEditableElement(element: Element | null): boolean {
  if (!element) return false;
  
  const tagName = element.tagName.toLowerCase();
  const isContentEditable = element.getAttribute('contenteditable') === 'true';
  
  return (
    tagName === 'input' ||
    tagName === 'textarea' ||
    tagName === 'select' ||
    isContentEditable
  );
}

// Hook for single shortcut
export function useKeyboardShortcut(
  key: string,
  callback: () => void,
  options: {
    ctrl?: boolean;
    shift?: boolean;
    alt?: boolean;
    meta?: boolean;
    disabled?: boolean;
  } = {}
) {
  useEffect(() => {
    if (options.disabled) return;

    const handleKeyDown = (event: KeyboardEvent) => {
      // Don't trigger if user is typing in an input
      if (isEditableElement(event.target as Element)) return;

      const ctrlMatch = options.ctrl ? event.ctrlKey || event.metaKey : !event.ctrlKey && !event.metaKey;
      const shiftMatch = options.shift ? event.shiftKey : !event.shiftKey;
      const altMatch = options.alt ? event.altKey : !event.altKey;
      const metaMatch = options.meta ? event.metaKey : !event.metaKey;

      if (
        event.key.toLowerCase() === key.toLowerCase() &&
        ctrlMatch &&
        shiftMatch &&
        altMatch &&
        (options.meta === undefined || metaMatch)
      ) {
        event.preventDefault();
        callback();
      }
    };

    window.addEventListener('keydown', handleKeyDown);
    return () => window.removeEventListener('keydown', handleKeyDown);
  }, [key, callback, options]);
}

// Escape key hook
export function useEscapeKey(callback: () => void, disabled = false) {
  useKeyboardShortcut('Escape', callback, { disabled });
}

// Enter key hook
export function useEnterKey(callback: () => void, disabled = false) {
  useKeyboardShortcut('Enter', callback, { disabled });
}
