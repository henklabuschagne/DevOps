import { useState } from 'react';
import { useNavigate } from 'react-router';
import { Button } from './ui/button';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from './ui/dropdown-menu';
import { Avatar, AvatarFallback } from './ui/avatar';
import { Badge } from './ui/badge';
import { useAppStore } from '../hooks/useAppStore';
import type { User } from '../types';
import { UserCircle, Check, Shield, Ticket, Settings } from 'lucide-react';

export function UserProfileSwitcher() {
  const navigate = useNavigate();
  const { currentUser, users, actions } = useAppStore('currentUser', 'users');
  const [isOpen, setIsOpen] = useState(false);
  const [switchingId, setSwitchingId] = useState<string | null>(null);

  const handleSwitchUser = async (user: User) => {
    console.log('[Profile Switcher] Switching to user:', user.name, user.role);
    setSwitchingId(user.id);

    const result = await actions.loginById(user.id);

    setSwitchingId(null);
    setIsOpen(false);

    if (result.success) {
      // Navigate to the appropriate dashboard using React Router
      let targetRoute = '/';
      if (user.role === 'admin') targetRoute = '/admin';
      else if (user.role === 'delivery') targetRoute = '/delivery';
      else if (user.role === 'devops') targetRoute = '/devops';

      navigate(targetRoute, { replace: true });
    }
  };

  const getRoleIcon = (role: string) => {
    switch (role) {
      case 'admin': return <Shield className="size-4" />;
      case 'delivery': return <Ticket className="size-4" />;
      case 'devops': return <Settings className="size-4" />;
      default: return <UserCircle className="size-4" />;
    }
  };

  const getRoleBadgeVariant = (role: string): "default" | "secondary" | "destructive" | "outline" => {
    switch (role) {
      case 'admin': return 'destructive';
      case 'delivery': return 'default';
      case 'devops': return 'secondary';
      default: return 'outline';
    }
  };

  const getInitials = (name: string) => {
    return name.split(' ').map(w => w[0]).join('').toUpperCase().slice(0, 2);
  };

  if (!currentUser) return null;

  return (
    <DropdownMenu open={isOpen} onOpenChange={setIsOpen}>
      <DropdownMenuTrigger asChild>
        <Button variant="outline" className="flex items-center gap-2 h-auto py-2">
          <Avatar className="size-8">
            <AvatarFallback className="text-xs">
              {getInitials(currentUser.name)}
            </AvatarFallback>
          </Avatar>
          <div className="flex flex-col items-start">
            <span className="text-sm">{currentUser.name}</span>
            <Badge variant={getRoleBadgeVariant(currentUser.role)} className="text-xs h-5">
              {currentUser.role}
            </Badge>
          </div>
        </Button>
      </DropdownMenuTrigger>
      <DropdownMenuContent align="end" className="w-64">
        <DropdownMenuLabel>Switch User Profile</DropdownMenuLabel>
        <DropdownMenuSeparator />
        
        {/* Admin Users */}
        <DropdownMenuLabel className="text-xs text-muted-foreground">
          Administrators
        </DropdownMenuLabel>
        {users.filter(u => u.role === 'admin').map(user => (
          <DropdownMenuItem key={user.id} onClick={() => handleSwitchUser(user)} className="flex items-center gap-2 cursor-pointer">
            <Avatar className="size-6"><AvatarFallback className="text-xs">{getInitials(user.name)}</AvatarFallback></Avatar>
            <div className="flex-1 flex items-center justify-between">
              <div className="flex flex-col">
                <span className="text-sm">{user.name}</span>
                <span className="text-xs text-muted-foreground">{user.email}</span>
              </div>
              <div className="flex items-center gap-1">
                {getRoleIcon(user.role)}
                {currentUser.id === user.id && <Check className="size-4 text-primary" />}
              </div>
            </div>
          </DropdownMenuItem>
        ))}
        
        <DropdownMenuSeparator />
        
        {/* Delivery Users */}
        <DropdownMenuLabel className="text-xs text-muted-foreground">
          Delivery Team
        </DropdownMenuLabel>
        {users.filter(u => u.role === 'delivery').slice(0, 4).map(user => (
          <DropdownMenuItem key={user.id} onClick={() => handleSwitchUser(user)} className="flex items-center gap-2 cursor-pointer">
            <Avatar className="size-6"><AvatarFallback className="text-xs">{getInitials(user.name)}</AvatarFallback></Avatar>
            <div className="flex-1 flex items-center justify-between">
              <div className="flex flex-col">
                <span className="text-sm">{user.name}</span>
                <span className="text-xs text-muted-foreground">{user.email}</span>
              </div>
              <div className="flex items-center gap-1">
                {getRoleIcon(user.role)}
                {currentUser.id === user.id && <Check className="size-4 text-primary" />}
              </div>
            </div>
          </DropdownMenuItem>
        ))}
        
        <DropdownMenuSeparator />
        
        {/* DevOps Users */}
        <DropdownMenuLabel className="text-xs text-muted-foreground">
          DevOps Team
        </DropdownMenuLabel>
        {users.filter(u => u.role === 'devops').slice(0, 4).map(user => (
          <DropdownMenuItem key={user.id} onClick={() => handleSwitchUser(user)} className="flex items-center gap-2 cursor-pointer">
            <Avatar className="size-6"><AvatarFallback className="text-xs">{getInitials(user.name)}</AvatarFallback></Avatar>
            <div className="flex-1 flex items-center justify-between">
              <div className="flex flex-col">
                <span className="text-sm">{user.name}</span>
                <span className="text-xs text-muted-foreground">{user.email}</span>
              </div>
              <div className="flex items-center gap-1">
                {getRoleIcon(user.role)}
                {currentUser.id === user.id && <Check className="size-4 text-primary" />}
              </div>
            </div>
          </DropdownMenuItem>
        ))}
      </DropdownMenuContent>
    </DropdownMenu>
  );
}