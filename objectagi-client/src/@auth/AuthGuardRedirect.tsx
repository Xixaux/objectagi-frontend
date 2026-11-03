'use client';

import React, { useEffect, useState } from 'react';
import useUser from './useUser';
import useNavigate from '@objectagi/hooks/useNavigate';
import usePathname from '@objectagi/hooks/usePathname';
import ObjectAGILoading from '@objectagi/core/ObjectAGILoading';

type AuthGuardProps = {
  auth?: any;
  children: React.ReactNode;
};

function AuthGuardRedirect({ children }: AuthGuardProps) {
  const { isGuest, isLoading } = useUser();
  const navigate = useNavigate();
  const pathname = usePathname();

  const [accessGranted, setAccessGranted] = useState(false);

  useEffect(() => {
    if (isLoading) {
      setAccessGranted(false);
      return;
    }

    // 1. Define routes that STRICTLY require a logged-in user account
    const protectedUserRoutes = ['/settings', '/profile', '/account'];
    
    // Check if the current path matches or starts with any protected route
    const isProtectedRoute = protectedUserRoutes.some((route) => 
      pathname === route || pathname.startsWith(`${route}/`)
    );

    // 2. If it's NOT a protected route (e.g., messenger, agents, home), let EVERYONE through!
    if (!isProtectedRoute) {
      setAccessGranted(true);
      return;
    }

    // 3. If it IS a protected route and the user is logged in, grant access
    if (!isGuest) {
      setAccessGranted(true);
      return;
    }

    // 4. If they are a guest trying to access a protected route -> redirect to sign-in
    if (isGuest && isProtectedRoute) {
      navigate('/sign-in');
      setAccessGranted(false);
      return;
    }

    setAccessGranted(false);
  }, [isGuest, isLoading, pathname, navigate]);

  if (accessGranted) {
    return <>{children}</>;
  }

  return <ObjectAGILoading />;
}

export default AuthGuardRedirect;