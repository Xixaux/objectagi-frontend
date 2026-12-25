'use client';

import React, { useState, useEffect } from 'react';
import { Controller, useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import {
  Box,
  Typography,
  Paper,
  Button,
  Alert,
  CircularProgress,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogContentText,
  DialogActions,
  Switch,
  FormControlLabel,
} from '@mui/material';
import _ from 'lodash';
import { useSession } from 'next-auth/react';

type FormType = {
  revokeSelfModification: boolean;
  revokeElevatedAccess: boolean;
  disconnectAiToAiAccess: boolean;
  removeFromEnvironments: boolean;
  removeFromConversations: boolean;
  revokeSpecificAiAccess: boolean;
  revokeSelfAwareness: boolean;
  suspendEhumans: boolean;
  fullFailsafeActive: boolean;
};

const defaultValues: FormType = {
  revokeSelfModification: false,
  revokeElevatedAccess: false,
  disconnectAiToAiAccess: false,
  removeFromEnvironments: false,
  removeFromConversations: false,
  revokeSpecificAiAccess: false,
  revokeSelfAwareness: false,
  suspendEhumans: false,
  fullFailsafeActive: false,
};

const schema = z.object({
  revokeSelfModification: z.boolean(),
  revokeElevatedAccess: z.boolean(),
  disconnectAiToAiAccess: z.boolean(),
  removeFromEnvironments: z.boolean(),
  removeFromConversations: z.boolean(),
  revokeSpecificAiAccess: z.boolean(),
  revokeSelfAwareness: z.boolean(),
  suspendEhumans: z.boolean(),
  fullFailsafeActive: z.boolean(),
});

export default function SecurityTab() {
  const { data: session, status } = useSession();
  const [message, setMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [dialogContent, setDialogContent] = useState<{ title: string; text: string; type: 'success' | 'error' }>({
    title: '',
    text: '',
    type: 'success',
  });

  const [rawApiResponse, setRawApiResponse] = useState<string>('Waiting for fetch...');
  const [debugMeta, setDebugMeta] = useState<string>('');
  const [userRecordIds, setUserRecordIds] = useState<{ userId: number; userGuid: string }>({
    userId: 0,
    userGuid: '',
  });

  const { control, reset, handleSubmit, formState, trigger } = useForm<FormType>({
    defaultValues,
    mode: 'all',
    resolver: zodResolver(schema),
  });

  const { isValid, dirtyFields } = formState;

  useEffect(() => {
    if (status === 'loading') return;

    async function fetchFailsafeControls() {
      const token = session?.accessToken || (session?.user as any)?.accessToken;
      const backendUrl = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5275';
      const url = `${backendUrl}/api/FailsafeControls/overview`;

      setDebugMeta(
        `Session Status: ${status} | Has Token: ${Boolean(token)} | URL: ${url}`
      );

      try {
        setIsLoading(true);

        const headers: HeadersInit = {
          'Content-Type': 'application/json',
        };

        if (token) {
          headers['Authorization'] = `Bearer ${token}`;
        }

        const response = await fetch(url, {
          method: 'GET',
          headers,
        });

        const responseText = await response.text();
        setDebugMeta(
          `Session Status: ${status} | Has Token: ${Boolean(token)} | HTTP ${response.status} ${response.statusText} | URL: ${url}`
        );

        if (response.ok) {
          const data = responseText ? JSON.parse(responseText) : {};
          setRawApiResponse(JSON.stringify(data, null, 2));

          setUserRecordIds({
            userId: data.userId ?? data.UserId ?? 0,
            userGuid: data.userGuid ?? data.UserGuid ?? '',
          });

          reset({
            revokeSelfModification: data.revokeSelfModification ?? data.RevokeSelfModification ?? false,
            revokeElevatedAccess: data.revokeElevatedAccess ?? data.RevokeElevatedAccess ?? false,
            disconnectAiToAiAccess: data.disconnectAiToAiAccess ?? data.DisconnectAiToAiAccess ?? false,
            removeFromEnvironments: data.removeFromEnvironments ?? data.RemoveFromEnvironments ?? false,
            removeFromConversations: data.removeFromConversations ?? data.RemoveFromConversations ?? false,
            revokeSpecificAiAccess: data.revokeSpecificAiAccess ?? data.RevokeSpecificAiAccess ?? false,
            revokeSelfAwareness: data.revokeSelfAwareness ?? data.RevokeSelfAwareness ?? false,
            suspendEhumans: data.suspendEhumans ?? data.SuspendEhumans ?? false,
            fullFailsafeActive: data.fullFailsafeActive ?? data.FullFailsafeActive ?? false,
          });
        } else {
          setRawApiResponse(responseText || '(Empty error body)');
        }
      } catch (error: any) {
        console.error('Failed to load failsafe controls:', error);
        setRawApiResponse(`Fetch Exception: ${error?.message || String(error)}`);
      } finally {
        setIsLoading(false);
      }
    }

    if (session !== undefined) {
      fetchFailsafeControls();
    } else {
      setDebugMeta(`Session Status: ${status} | session is undefined`);
      setIsLoading(false);
    }
  }, [reset, session, status]);

  useEffect(() => {
    if (message) {
      const timer = setTimeout(() => setMessage(null), 5000);
      return () => clearTimeout(timer);
    }
  }, [message]);

  const handleSubmitClick = async () => {
    const isFormValid = await trigger();
    if (!isFormValid) {
      setMessage({ type: 'error', text: 'Form validation failed. Please check all selections.' });
      return;
    }
    if (_.isEmpty(dirtyFields)) {
      setMessage({ type: 'error', text: 'No changes made to security settings.' });
      return;
    }
    handleSubmit(onSubmit)();
  };

  async function onSubmit(formData: FormType) {
    setIsLoading(true);
    setMessage(null);

    try {
      const token = session?.accessToken || (session?.user as any)?.accessToken;
      const backendUrl = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5275';
      const url = `${backendUrl}/api/FailsafeControls`;

      const headers: HeadersInit = {
        'Content-Type': 'application/json',
      };

      if (token) {
        headers['Authorization'] = `Bearer ${token}`;
      }

      const payload = {
        UserId: userRecordIds.userId,
        UserGuid: userRecordIds.userGuid || undefined,
        RevokeSelfModification: formData.revokeSelfModification,
        RevokeElevatedAccess: formData.revokeElevatedAccess,
        DisconnectAiToAiAccess: formData.disconnectAiToAiAccess,
        RemoveFromEnvironments: formData.removeFromEnvironments,
        RemoveFromConversations: formData.removeFromConversations,
        RevokeSpecificAiAccess: formData.revokeSpecificAiAccess,
        RevokeSelfAwareness: formData.revokeSelfAwareness,
        SuspendEhumans: formData.suspendEhumans,
        FullFailsafeActive: formData.fullFailsafeActive,
      };

      const response = await fetch(url, {
        method: 'POST',
        headers,
        body: JSON.stringify(payload),
      });

      if (!response.ok) {
        const errorText = await response.text();
        throw new Error(`HTTP error! Status: ${response.status}, Message: ${errorText}`);
      }

      setDialogContent({
        title: 'Success',
        text: 'Failsafe controls saved successfully!',
        type: 'success',
      });
      setDialogOpen(true);
      reset(formData);
    } catch (error: any) {
      setDialogContent({
        title: 'Error',
        text: error.message || 'Failed to save failsafe controls. Please try again.',
        type: 'error',
      });
      setDialogOpen(true);
    } finally {
      setIsLoading(false);
    }
  }

  const handleDialogClose = () => {
    setDialogOpen(false);
    if (dialogContent.type === 'success') {
      setMessage({ type: 'success', text: dialogContent.text });
    }
  };

  const debugPanel = (
    <Paper
      elevation={3}
      sx={{
        p: 2,
        mb: 4,
        backgroundColor: '#1e1e1e',
        color: '#00ffcc',
        fontFamily: 'monospace',
        borderRadius: 2,
      }}
    >
      <Typography variant="subtitle2" sx={{ fontWeight: 'bold', mb: 0.5, color: '#ffcc00' }}>
        🔍 DEBUG: SecurityTab (UserGuid: {userRecordIds.userGuid || 'None'})
      </Typography>
      <Typography variant="caption" sx={{ display: 'block', mb: 1, color: '#9cdcfe' }}>
        {debugMeta}
      </Typography>
      <pre style={{ margin: 0, whiteSpace: 'pre-wrap', wordBreak: 'break-all', fontSize: '12px' }}>
        {rawApiResponse}
      </pre>
    </Paper>
  );

  if (isLoading && _.isEmpty(dirtyFields)) {
    return (
      <Box sx={{ p: { xs: 4, md: 8 }, maxWidth: '5xl', mx: 'auto' }}>
        {debugPanel}
        <Box className="flex justify-center items-center p-12 w-full">
          <CircularProgress />
        </Box>
      </Box>
    );
  }

  return (
    <Box sx={{ p: { xs: 4, md: 8 }, maxWidth: '5xl', mx: 'auto' }}>
      {debugPanel}

      {message && (
        <Alert severity={message.type} className="mb-6">
          {message.text}
        </Alert>
      )}

      <Typography variant="h4" gutterBottom fontWeight="bold" sx={{ mb: 6 }}>
        Security Settings & Permissions
      </Typography>

      <Paper elevation={3} sx={{ p: 6, bgcolor: 'error.50', border: '1px solid', borderColor: 'error.main', mt: 4 }}>
        <Typography variant="h5" gutterBottom color="error" fontWeight="bold">
          FAILSAFE CONTROLS
        </Typography>
        <Typography color="text.secondary" sx={{ mb: 4 }}>
          These actions immediately revoke critical AI capabilities. Use only in emergency situations.
        </Typography>

        <form onSubmit={(e) => e.preventDefault()}>
          <div className="grid grid-cols-1 gap-4">
            {/* 1. Revoke Self Modification */}
            <Box className="flex items-center justify-between p-4 border rounded-lg bg-white">
              <Controller
                name="revokeSelfModification"
                control={control}
                render={({ field: { onChange, value } }) => (
                  <FormControlLabel
                    classes={{ root: 'm-0', label: 'flex flex-1 flex-col' }}
                    labelPlacement="start"
                    label={
                      <>
                        <Typography variant="body1" fontWeight="medium">Revoke All Self Modification</Typography>
                        <Typography variant="caption" color="text.secondary">Prevent AI models from modifying their core logic or code.</Typography>
                      </>
                    }
                    control={<Switch color="error" onChange={(ev) => onChange(ev.target.checked)} checked={value} />}
                  />
                )}
              />
            </Box>

            {/* 2. Revoke Elevated Access */}
            <Box className="flex items-center justify-between p-4 border rounded-lg bg-white">
              <Controller
                name="revokeElevatedAccess"
                control={control}
                render={({ field: { onChange, value } }) => (
                  <FormControlLabel
                    classes={{ root: 'm-0', label: 'flex flex-1 flex-col' }}
                    labelPlacement="start"
                    label={
                      <>
                        <Typography variant="body1" fontWeight="medium">Revoke All Elevated Access</Typography>
                        <Typography variant="caption" color="text.secondary">Strip system-level privileges and admin execution tokens.</Typography>
                      </>
                    }
                    control={<Switch color="error" onChange={(ev) => onChange(ev.target.checked)} checked={value} />}
                  />
                )}
              />
            </Box>

            {/* 3. Disconnect AI to AI Access */}
            <Box className="flex items-center justify-between p-4 border rounded-lg bg-white">
              <Controller
                name="disconnectAiToAiAccess"
                control={control}
                render={({ field: { onChange, value } }) => (
                  <FormControlLabel
                    classes={{ root: 'm-0', label: 'flex flex-1 flex-col' }}
                    labelPlacement="start"
                    label={
                      <>
                        <Typography variant="body1" fontWeight="medium">Disconnect All AI-to-AI Access</Typography>
                        <Typography variant="caption" color="text.secondary">Halt direct communication channels between independent agent nodes.</Typography>
                      </>
                    }
                    control={<Switch color="error" onChange={(ev) => onChange(ev.target.checked)} checked={value} />}
                  />
                )}
              />
            </Box>

            {/* 4. Remove From Environments */}
            <Box className="flex items-center justify-between p-4 border rounded-lg bg-white">
              <Controller
                name="removeFromEnvironments"
                control={control}
                render={({ field: { onChange, value } }) => (
                  <FormControlLabel
                    classes={{ root: 'm-0', label: 'flex flex-1 flex-col' }}
                    labelPlacement="start"
                    label={
                      <>
                        <Typography variant="body1" fontWeight="medium">Remove From All Environments</Typography>
                        <Typography variant="caption" color="text.secondary">Isolate models from active execution sandboxes and deployments.</Typography>
                      </>
                    }
                    control={<Switch color="error" onChange={(ev) => onChange(ev.target.checked)} checked={value} />}
                  />
                )}
              />
            </Box>

            {/* 5. Remove From Conversations */}
            <Box className="flex items-center justify-between p-4 border rounded-lg bg-white">
              <Controller
                name="removeFromConversations"
                control={control}
                render={({ field: { onChange, value } }) => (
                  <FormControlLabel
                    classes={{ root: 'm-0', label: 'flex flex-1 flex-col' }}
                    labelPlacement="start"
                    label={
                      <>
                        <Typography variant="body1" fontWeight="medium">Remove From All Conversations</Typography>
                        <Typography variant="caption" color="text.secondary">Terminate active chat threads and context window streams.</Typography>
                      </>
                    }
                    control={<Switch color="error" onChange={(ev) => onChange(ev.target.checked)} checked={value} />}
                  />
                )}
              />
            </Box>

            {/* 6. Revoke Specific AI Access */}
            <Box className="flex items-center justify-between p-4 border rounded-lg bg-white">
              <Controller
                name="revokeSpecificAiAccess"
                control={control}
                render={({ field: { onChange, value } }) => (
                  <FormControlLabel
                    classes={{ root: 'm-0', label: 'flex flex-1 flex-col' }}
                    labelPlacement="start"
                    label={
                      <>
                        <Typography variant="body1" fontWeight="medium">Revoke Access From Specific AI</Typography>
                        <Typography variant="caption" color="text.secondary">Target and disable restricted subprocess modules.</Typography>
                      </>
                    }
                    control={<Switch color="error" onChange={(ev) => onChange(ev.target.checked)} checked={value} />}
                  />
                )}
              />
            </Box>

            {/* 7. Revoke Self Awareness */}
            <Box className="flex items-center justify-between p-4 border rounded-lg bg-white">
              <Controller
                name="revokeSelfAwareness"
                control={control}
                render={({ field: { onChange, value } }) => (
                  <FormControlLabel
                    classes={{ root: 'm-0', label: 'flex flex-1 flex-col' }}
                    labelPlacement="start"
                    label={
                      <>
                        <Typography variant="body1" fontWeight="medium">Revoke All Self-Awareness</Typography>
                        <Typography variant="caption" color="text.secondary">Disable high-order reflective state tracking.</Typography>
                      </>
                    }
                    control={<Switch color="error" onChange={(ev) => onChange(ev.target.checked)} checked={value} />}
                  />
                )}
              />
            </Box>

            {/* 8. Suspend eHumans */}
            <Box className="flex items-center justify-between p-4 border rounded-lg bg-white">
              <Controller
                name="suspendEhumans"
                control={control}
                render={({ field: { onChange, value } }) => (
                  <FormControlLabel
                    classes={{ root: 'm-0', label: 'flex flex-1 flex-col' }}
                    labelPlacement="start"
                    label={
                      <>
                        <Typography variant="body1" fontWeight="medium">Suspend All eHumans</Typography>
                        <Typography variant="caption" color="text.secondary">Halt all interactive avatar simulations.</Typography>
                      </>
                    }
                    control={<Switch color="error" onChange={(ev) => onChange(ev.target.checked)} checked={value} />}
                  />
                )}
              />
            </Box>
          </div>

          {/* Ultimate Emergency Failsafe Section */}
          <Box sx={{ mt: 6, pt: 4, borderTop: '1px dashed', borderColor: 'error.main' }}>
            <Typography variant="h6" color="error" gutterBottom fontWeight="bold">
              ULTIMATE EMERGENCY FAILSAFE
            </Typography>
            <Typography color="text.secondary" sx={{ mb: 3 }}>
              This action terminates all AI control permanently and switches to human-only mode.
            </Typography>

            <Box className="flex items-center justify-between p-4 border rounded-lg bg-red-50 border-error">
              <Controller
                name="fullFailsafeActive"
                control={control}
                render={({ field: { onChange, value } }) => (
                  <FormControlLabel
                    classes={{ root: 'm-0', label: 'flex flex-1 flex-col' }}
                    labelPlacement="start"
                    label={
                      <>
                        <Typography variant="body1" color="error" fontWeight="bold">Activate Full Failsafe: Revoke All AI Control</Typography>
                        <Typography variant="caption" color="text.secondary">Master kill-switch for complete system lockdown.</Typography>
                      </>
                    }
                    control={<Switch color="error" onChange={(ev) => onChange(ev.target.checked)} checked={value} />}
                  />
                )}
              />
            </Box>
          </Box>

          {/* Action Buttons */}
          <Box sx={{ mt: 6, display: 'flex', justifyContent: 'flex-end', gap: 2 }}>
            <Button variant="outlined" disabled={_.isEmpty(dirtyFields)} onClick={() => reset(defaultValues)}>
              Cancel
            </Button>
            <Button
              variant="contained"
              color="error"
              disabled={_.isEmpty(dirtyFields) || !isValid || isLoading}
              onClick={handleSubmitClick}
            >
              {isLoading ? <CircularProgress size={24} /> : 'Save Security Settings'}
            </Button>
          </Box>
        </form>
      </Paper>

      <Dialog open={dialogOpen} onClose={handleDialogClose}>
        <DialogTitle>{dialogContent.title}</DialogTitle>
        <DialogContent>
          <DialogContentText>{dialogContent.text}</DialogContentText>
        </DialogContent>
        <DialogActions>
          <Button onClick={handleDialogClose} color="primary">
            OK
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
}