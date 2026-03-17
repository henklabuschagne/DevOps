import { useEffect } from 'react';
import { useNavigate } from 'react-router';
import { useAppStore } from '../hooks/useAppStore';

/**
 * Dashboard Router Component
 * 
 * Redirects users to their appropriate dashboard based on their role.
 * This is used as the index route to handle the root path.
 */
export function Dashboard() {
  const navigate = useNavigate();
  const { currentUser } = useAppStore('currentUser');

  useEffect(() => {
    if (!currentUser) {
      console.log('[Dashboard] No user found, redirecting to login');
      navigate('/login', { replace: true });
      return;
    }

    console.log('[Dashboard] User found:', currentUser.name, currentUser.role);

    // Redirect to appropriate dashboard based on role
    if (currentUser.role === 'admin') {
      navigate('/admin', { replace: true });
    } else if (currentUser.role === 'delivery') {
      navigate('/delivery', { replace: true });
    } else if (currentUser.role === 'devops') {
      navigate('/devops', { replace: true });
    } else {
      navigate('/login', { replace: true });
    }
  }, [currentUser, navigate]);

  // Show loading state while redirecting
  return (
    <div className="min-h-screen flex items-center justify-center">
      <div className="text-center">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary mx-auto mb-4"></div>
        <p className="text-muted-foreground">Loading your dashboard...</p>
      </div>
    </div>
  );
}
