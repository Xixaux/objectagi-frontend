'use client';

import { useState, useEffect } from 'react';
import { useSearchParams } from 'next/navigation';
import { 
  Typography, 
  Box, 
  Paper, 
  CardContent, 
  Avatar, 
  AvatarGroup, 
  Alert, 
  Button, 
  TextField, 
  InputAdornment, 
  CircularProgress 
} from '@mui/material';
import { LockOutlined, ArrowBack } from '@mui/icons-material';
import Link from '@objectagi/core/Link';

const displayAvatars = [
  '/assets/images/avatars/male-01.jpg',
  '/assets/images/avatars/male-02.jpg',
  '/assets/images/avatars/male-03.jpg',
  '/assets/images/avatars/female-01.jpg',
];

function ResetPasswordPage() {
  const searchParams = useSearchParams();
  const email = searchParams.get('email') || '';
  const token = searchParams.get('token') || '';

  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);
  const [isLoading, setIsLoading] = useState(false);

  useEffect(() => {
    if (!email || !token) {
      setError('Invalid or missing password reset link parameters.');
    }
  }, [email, token]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setSuccessMessage(null);

    if (newPassword !== confirmPassword) {
      setError('Passwords do not match.');
      return;
    }

    if (newPassword.length < 6) {
      setError('Password must be at least 6 characters long.');
      return;
    }

    setIsLoading(true);

    try {
      const response = await fetch('/api/auth/reset-password', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email, token, newPassword }),
      });

      const data = await response.json();

      if (!response.ok) {
        throw new Error(data.message || 'Failed to reset password.');
      }

      setSuccessMessage(data.message || 'Password successfully updated! You can now sign in.');
    } catch (err: any) {
      setError(err.message || 'An error occurred while resetting your password.');
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="flex min-h-screen w-full bg-white">
      {/* LEFT SECTION: FORM */}
      <div className="flex w-full flex-col items-center justify-center px-6 py-12 md:w-1/2 lg:px-20">
        <Paper elevation={0} className="w-full max-w-md bg-transparent">
          <CardContent className="space-y-8">
            <div className="text-left">
              <img
                className="h-10 w-auto mb-10"
                src="/assets/images/logo/logo.svg"
                alt="ObjectAGI Logo"
              />
              <Typography 
                variant="h3" 
                className="text-4xl font-black tracking-tight text-slate-900 antialiased"
              >
                Set new password
              </Typography>
              <div className="mt-3 flex items-center gap-1.5 text-sm">
                <Typography className="text-slate-500 font-light tracking-tight antialiased">
                  Enter your new secure password below.
                </Typography>
              </div>
            </div>

            {error && (
              <Alert severity="error" variant="filled" className="rounded-xl font-medium shadow-sm">
                {error}
              </Alert>
            )}

            {successMessage && (
              <Alert severity="success" variant="filled" className="rounded-xl font-medium shadow-sm">
                {successMessage}
              </Alert>
            )}

            <Box component="form" onSubmit={handleSubmit} className="space-y-6">
              {/* NEW PASSWORD FIELD */}
              <TextField
                label="New Password"
                type="password"
                fullWidth
                variant="outlined"
                value={newPassword}
                onChange={(e) => setNewPassword(e.target.value)}
                disabled={isLoading || (!email || !token)}
                required
                InputProps={{
                  startAdornment: (
                    <InputAdornment position="start">
                      <LockOutlined className="text-slate-400" />
                    </InputAdornment>
                  ),
                }}
                sx={{ 
                  mb: 3, 
                  '& .MuiOutlinedInput-root': { borderRadius: 3 } 
                }}
              />

              {/* CONFIRM PASSWORD FIELD */}
              <TextField
                label="Confirm New Password"
                type="password"
                fullWidth
                variant="outlined"
                value={confirmPassword}
                onChange={(e) => setConfirmPassword(e.target.value)}
                disabled={isLoading || (!email || !token)}
                required
                InputProps={{
                  startAdornment: (
                    <InputAdornment position="start">
                      <LockOutlined className="text-slate-400" />
                    </InputAdornment>
                  ),
                }}
                sx={{ 
                  mb: 3, 
                  '& .MuiOutlinedInput-root': { borderRadius: 3 } 
                }}
              />

              {/* SUBMIT BUTTON */}
              <Button
                type="submit"
                variant="contained"
                fullWidth
                disabled={isLoading || (!email || !token)}
                size="large"
                sx={{ 
                  mt: 2.5,
                  py: 2, 
                  borderRadius: 3, 
                  textTransform: 'none', 
                  fontSize: '1.05rem',
                  fontWeight: 800,
                  color: '#ffffff', 
                  backgroundColor: '#2563eb',
                  boxShadow: '0 10px 15px -3px rgba(37, 99, 235, 0.3)',
                  '&:hover': { backgroundColor: '#1d4ed8' },
                  '&.Mui-disabled': { color: 'rgba(255, 255, 255, 0.7)' }
                }}
              >
                {isLoading ? <CircularProgress size={24} color="inherit" /> : 'Reset Password'}
              </Button>

              {/* BACK TO SIGN IN LINK */}
              <div className="flex items-center justify-center pt-2">
                <Link 
                  to="/sign-in" 
                  className="inline-flex items-center gap-2 text-xs font-bold uppercase tracking-wider text-slate-400 hover:text-blue-600 transition-colors"
                >
                  <ArrowBack fontSize="small" />
                  Back to sign in
                </Link>
              </div>
            </Box>
          </CardContent>
        </Paper>
      </div>

      {/* RIGHT SECTION: HERO VISUAL */}
      <Box
        className="relative hidden flex-1 flex-col items-center justify-center overflow-hidden md:flex"
        sx={{ 
          background: 'linear-gradient(145deg, #2563eb 0%, #020617 100%)',
        }}
      >
        <div 
          className="absolute inset-0 opacity-[0.2]"
          style={{ 
            backgroundImage: `url("data:image/svg+xml,%3Csvg width='40' height='40' viewBox='0 0 40 40' xmlns='http://www.w3.org/2000/svg'%3E%3Cg fill='%2394a3b8' fill-opacity='0.4' fill-rule='evenodd'%3E%3Ccircle cx='3' cy='3' r='1.5'/%3E%3C/g%3E%3C/svg%3E")`,
            maskImage: 'radial-gradient(ellipse at center, black, transparent 85%)',
            WebkitMaskImage: 'radial-gradient(ellipse at center, black, transparent 85%)'
          }}
        />

        <div className="absolute inset-0">
          <div className="absolute -top-40 -left-40 h-[500px] w-[500px] rounded-full bg-blue-600/15 blur-[120px]" />
          <div className="absolute -bottom-40 -right-40 h-[500px] w-[500px] rounded-full bg-indigo-600/15 blur-[120px]" />
        </div>

        <div className="relative z-10 w-full max-w-lg px-12 text-center">
          <div className="rounded-3xl border border-white bg-white/[0.02] p-10 backdrop-blur-xl shadow-2xl">
            <div className="mb-8 flex justify-center">
              <AvatarGroup 
                max={4} 
                sx={{ 
                  '& .MuiAvatar-root': { 
                    width: 60, 
                    height: 60, 
                    border: '2px solid #0f172a',
                    boxShadow: '0 4px 20px rgba(0,0,0,0.5)' 
                  } 
                }}
              >
                {displayAvatars.map((src, index) => (
                  <Avatar key={index} src={src} />
                ))}
              </AvatarGroup>
            </div>
             
            <Typography className="text-xl font-light leading-relaxed text-white tracking-tight antialiased">
              Secure your account with a fresh password.
            </Typography>
             
            <div className="mt-8 inline-flex items-center rounded-full bg-blue-500/10 px-5 py-1.5 border-none">
              <Typography className="text-xs font-black uppercase tracking-widest text-blue-400 antialiased">
                Credential Update
              </Typography>
            </div>
          </div>
        </div>
      </Box>
    </div>
  );
}

export default ResetPasswordPage;