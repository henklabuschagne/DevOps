import { Outlet } from 'react-router';
import { IframeIndicator } from './IframeIndicator';
import { DevApiPanel } from './DevApiPanel';

export function RootLayout() {
  return (
    <div className="min-h-screen bg-background">
      <Outlet />
      <IframeIndicator />
      <DevApiPanel />
    </div>
  );
}
