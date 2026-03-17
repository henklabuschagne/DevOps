import { useState, useEffect } from 'react';
import { Badge } from './ui/badge';

/**
 * IframeIndicator Component
 * Displays a small badge when the app is running inside an iframe.
 */
export function IframeIndicator() {
  const [inIframe, setInIframe] = useState(false);
  const [visible, setVisible] = useState(true);

  useEffect(() => {
    try {
      setInIframe(window.self !== window.top);
    } catch {
      setInIframe(true); // If we can't access window.top, we're in a cross-origin iframe
    }
  }, []);

  if (!inIframe || !visible) return null;

  return (
    <div
      className="fixed bottom-4 left-4 z-50 flex items-center gap-2 bg-brand-primary-light border border-brand-secondary rounded-lg px-3 py-2 shadow-sm"
      role="status"
      aria-live="polite"
    >
      <Badge variant="outline" className="bg-brand-primary-light text-brand-primary border-brand-secondary">
        <svg className="w-3 h-3 mr-1 inline" fill="currentColor" viewBox="0 0 20 20">
          <path d="M3 4a1 1 0 011-1h12a1 1 0 011 1v2a1 1 0 01-1 1H4a1 1 0 01-1-1V4zM3 10a1 1 0 011-1h6a1 1 0 011 1v6a1 1 0 01-1 1H4a1 1 0 01-1-1v-6zM14 9a1 1 0 00-1 1v6a1 1 0 001 1h2a1 1 0 001-1v-6a1 1 0 00-1-1h-2z" />
        </svg>
        Embedded Mode
      </Badge>
      <button
        onClick={() => setVisible(false)}
        className="text-brand-primary hover:text-brand-main text-sm"
        aria-label="Close indicator"
      >
        ✕
      </button>
    </div>
  );
}