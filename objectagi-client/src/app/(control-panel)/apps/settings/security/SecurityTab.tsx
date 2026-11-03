'use client';

import React, { useState } from 'react';
import { Controller, useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import {
  Box,
  Typography,
  TextField,
  InputAdornment,
  Button,
  Alert,
  CircularProgress,
  Paper,
  Grid,
} from '@mui/material';
import _ from 'lodash';

// ------------------------------------------------------------------------------------------------
// Types and Schema
// ------------------------------------------------------------------------------------------------

type FormType = {
  username: string;
  currentPassword: string;
  newPassword: string;
};

const defaultValues: FormType = {
  username: 'currentuser',
  currentPassword: '',
  newPassword: '',
};

const schema = z.object({
  username: z.string().nonempty().min(4),
  currentPassword: z.string().nonempty(),
  newPassword: z.string().min(8).nonempty(),
});

// ------------------------------------------------------------------------------------------------
// Components
// ------------------------------------------------------------------------------------------------

function ChangeCredentialsForm() {
  const { control, formState, handleSubmit, reset } = useForm<FormType>({
    defaultValues,
    resolver: zodResolver(schema),
  });

  const { isValid, dirtyFields, errors } = formState;
  const [isLoading, setIsLoading] = useState(false);
  const [message, setMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const onSubmit = (data: FormType) => {
    setIsLoading(true);
    setMessage(null);
    setTimeout(() => {
      setIsLoading(false);
      setMessage({ type: 'success', text: 'Credentials updated successfully.' });
      reset({ ...data, currentPassword: '', newPassword: '' });
    }, 1500);
  };

  return (
    <Box>
      <Typography variant="h5" gutterBottom>Credentials</Typography>
      {message && <Alert severity={message.type} sx={{ mb: 4 }}>{message.text}</Alert>}

      <form onSubmit={handleSubmit(onSubmit)}>
        {/* Added explicit spacing stack container instead of relying solely on Tailwind */}
        <Box sx={{ display: 'flex', flexDirection: 'column', gap: 4, mb: 4 }}>
          <Controller name="username" control={control} render={({ field }) => (
            <TextField {...field} fullWidth label="Username" required error={!!errors.username} helperText={errors.username?.message}
              InputProps={{ startAdornment: <InputAdornment position="start">👤</InputAdornment> }}
            />
          )} />

          <Controller name="currentPassword" control={control} render={({ field }) => (
            <TextField {...field} fullWidth label="Current Password" type="password" required error={!!errors.currentPassword} helperText={errors.currentPassword?.message}
              InputProps={{ startAdornment: <InputAdornment position="start">🔒</InputAdornment> }}
            />
          )} />

          <Controller name="newPassword" control={control} render={({ field }) => (
            <TextField {...field} fullWidth label="New Password" type="password" required error={!!errors.newPassword} helperText={errors.newPassword?.message}
              InputProps={{ startAdornment: <InputAdornment position="start">🔑</InputAdornment> }}
            />
          )} />
        </Box>

        <Button type="submit" variant="contained" color="secondary" fullWidth disabled={_.isEmpty(dirtyFields) || !isValid || isLoading}>
          {isLoading ? <CircularProgress size={24} /> : 'Save Changes'}
        </Button>
      </form>
    </Box>
  );
}

function FailsafeControls() {
  return (
    <Paper elevation={3} sx={{ p: 6, bgcolor: 'error.50', border: '1px solid', borderColor: 'error.main', mt: 8 }}>
      <Typography variant="h5" gutterBottom color="error" fontWeight="bold">
        FAILSAFE CONTROLS
      </Typography>
      <Typography color="text.secondary" sx={{ mb: 4 }}>
        These actions immediately revoke critical AI capabilities. Use only in emergency situations.
      </Typography>

      <Grid container spacing={2.5}>
        <Grid item xs={12} sm={6} md={4}>
          <Button fullWidth variant="outlined" color="error" size="large" sx={{ py: 2, px: 2, borderWidth: '1px', fontWeight: 'normal', backgroundColor: 'background.paper', '&:hover': { borderWidth: '1px', backgroundColor: 'error.lighter' } }}>
            Revoke All Self Modification
          </Button>
        </Grid>
        <Grid item xs={12} sm={6} md={4}>
          <Button fullWidth variant="outlined" color="error" size="large" sx={{ py: 2, px: 2, borderWidth: '1px', fontWeight: 'normal', backgroundColor: 'background.paper', '&:hover': { borderWidth: '1px', backgroundColor: 'error.lighter' } }}>
            Revoke All Elevated Access
          </Button>
        </Grid>
        <Grid item xs={12} sm={6} md={4}>
          <Button fullWidth variant="outlined" color="error" size="large" sx={{ py: 2, px: 2, borderWidth: '1px', fontWeight: 'normal', backgroundColor: 'background.paper', '&:hover': { borderWidth: '1px', backgroundColor: 'error.lighter' } }}>
            Disconnect All AI-to-AI Access
          </Button>
        </Grid>
        <Grid item xs={12} sm={6} md={4}>
          <Button fullWidth variant="outlined" color="error" size="large" sx={{ py: 2, px: 2, borderWidth: '1px', fontWeight: 'normal', backgroundColor: 'background.paper', '&:hover': { borderWidth: '1px', backgroundColor: 'error.lighter' } }}>
            Remove From All Environments
          </Button>
        </Grid>
        <Grid item xs={12} sm={6} md={4}>
          <Button fullWidth variant="outlined" color="error" size="large" sx={{ py: 2, px: 2, borderWidth: '1px', fontWeight: 'normal', backgroundColor: 'background.paper', '&:hover': { borderWidth: '1px', backgroundColor: 'error.lighter' } }}>
            Remove From All Conversations
          </Button>
        </Grid>
        <Grid item xs={12} sm={6} md={4}>
          <Button fullWidth variant="outlined" color="error" size="large" sx={{ py: 2, px: 2, borderWidth: '1px', fontWeight: 'normal', backgroundColor: 'background.paper', '&:hover': { borderWidth: '1px', backgroundColor: 'error.lighter' } }}>
            Revoke Access From Specific AI
          </Button>
        </Grid>
        <Grid item xs={12} sm={6} md={6}>
          <Button fullWidth variant="outlined" color="error" size="large" sx={{ py: 2, px: 2, borderWidth: '1px', fontWeight: 'normal', backgroundColor: 'background.paper', '&:hover': { borderWidth: '1px', backgroundColor: 'error.lighter' } }}>
            Revoke All Self-Awareness
          </Button>
        </Grid>
        <Grid item xs={12} sm={6} md={6}>
          <Button fullWidth variant="outlined" color="error" size="large" sx={{ py: 2, px: 2, borderWidth: '1px', fontWeight: 'normal', backgroundColor: 'background.paper', '&:hover': { borderWidth: '1px', backgroundColor: 'error.lighter' } }}>
            Suspend All eHumans
          </Button>
        </Grid>
      </Grid>

      <Box sx={{ mt: 6, pt: 4, borderTop: '1px dashed', borderColor: 'error.main' }}>
        <Typography variant="h6" color="error" gutterBottom fontWeight="bold">
          ULTIMATE EMERGENCY FAILSAFE
        </Typography>
        <Typography color="text.secondary" sx={{ mb: 3 }}>
          This action terminates all AI control permanently and switches to human-only mode.
        </Typography>
        <Button variant="outlined" color="error" size="large" sx={{ px: 6, py: 2.5, borderWidth: '1px', fontWeight: 'medium', fontSize: '1rem', backgroundColor: 'background.paper', '&:hover': { borderWidth: '1px', backgroundColor: 'error.lighter' } }}>
          Activate Full Failsafe: Revoke All AI Control
        </Button>
      </Box>
    </Paper>
  );
}

// ------------------------------------------------------------------------------------------------
// Main Page Component
// ------------------------------------------------------------------------------------------------

export default function SecurityTab() {
  return (
    <Box sx={{ p: { xs: 4, md: 8 }, maxWidth: '5xl', mx: 'auto' }}>
      <Typography variant="h4" gutterBottom fontWeight="bold" sx={{ mb: 6 }}>
        Security Settings & Permissions
      </Typography>

      <ChangeCredentialsForm />
      <FailsafeControls />
    </Box>
  );
}