import { useNavigate } from 'react-router';
import { Button } from './ui/button';
import { AlertCircle } from 'lucide-react';

export function NotFound() {
  const navigate = useNavigate();

  return (
    <div className="min-h-screen flex items-center justify-center bg-gradient-to-br from-brand-primary-light to-brand-secondary-light">
      <div className="text-center">
        <AlertCircle className="size-16 text-muted-foreground mx-auto mb-4" />
        <h1 className="mb-2">Page Not Found</h1>
        <p className="text-muted-foreground mb-6">
          The page you're looking for doesn't exist.
        </p>
        <Button onClick={() => navigate('/')}>
          Go Home
        </Button>
      </div>
    </div>
  );
}