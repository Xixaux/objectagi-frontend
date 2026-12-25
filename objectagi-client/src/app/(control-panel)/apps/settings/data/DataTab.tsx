'use client';

import { Controller, useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import Typography from '@mui/material/Typography';
import Divider from '@mui/material/Divider';
import Button from '@mui/material/Button';
import FormHelperText from '@mui/material/FormHelperText';
import _ from 'lodash';
import Alert from '@mui/material/Alert';
import CircularProgress from '@mui/material/CircularProgress';
import Dialog from '@mui/material/Dialog';
import DialogTitle from '@mui/material/DialogTitle';
import DialogContent from '@mui/material/DialogContent';
import DialogContentText from '@mui/material/DialogContentText';
import DialogActions from '@mui/material/DialogActions';
import { useState, useEffect } from 'react';
import { Box, Select, MenuItem, FormControl, InputLabel, TextField, Paper } from '@mui/material';
import { useSession } from 'next-auth/react';

/**
 * Data Management Settings Tab
 */

type FormType = {
  autoDeletePeriod: 'never' | '30' | '90' | '365';
  dataVisibility: 'private' | 'team' | 'public';
  sessionTimeout: string;
  delegateUser: string;
};

const defaultValues: FormType = {
  autoDeletePeriod: 'never',
  dataVisibility: 'team',
  sessionTimeout: '24',
  delegateUser: '',
};

/**
 * Form Validation Schema
 */
const schema = z.object({
  autoDeletePeriod: z.enum(['never', '30', '90', '365']),
  dataVisibility: z.enum(['private', 'team', 'public']),
  sessionTimeout: z.string().regex(/^\d+$/, 'Must be a number of hours').min(1, 'Cannot be less than 1 hour'),
  delegateUser: z.string().optional(),
});

function DataTab() {
  const { data: session, status } = useSession();
  const [message, setMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [dialogContent, setDialogContent] = useState<{ title: string; text: string; type: 'success' | 'error' }>({
    title: '',
    text: '',
    type: 'success',
  });

  // DIAGNOSTIC STATE: Holds the exact raw JSON response from backend
  const [rawApiResponse, setRawApiResponse] = useState<string>('Loading raw data...');
  const [userRecordIds, setUserRecordIds] = useState<{ userId: number; userGuid: string }>({
    userId: 0,
    userGuid: '',
  });

  const { control, reset, handleSubmit, formState, trigger } = useForm<FormType>({
    defaultValues,
    mode: 'all',
    resolver: zodResolver(schema),
  });

  const { isValid, dirtyFields, errors } = formState;

  // Fetch existing settings for the authenticated user
  useEffect(() => {
    if (status === 'loading') return;

    async function fetchDataManagementSettings() {
      try {
        setIsLoading(true);

        const token = session?.accessToken || (session?.user as any)?.accessToken;
        const backendUrl = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5275';

        const headers: HeadersInit = {
          'Content-Type': 'application/json',
        };

        if (token) {
          headers['Authorization'] = `Bearer ${token}`;
        }

        const response = await fetch(`${backendUrl}/api/SetDataManagement/overview`, {
          method: 'GET',
          headers,
        });

        if (response.ok) {
          const data = await response.json();

          setRawApiResponse(JSON.stringify(data, null, 2));
          setUserRecordIds({
            userId: data.userId ?? data.UserId ?? 0,
            userGuid: data.userGuid ?? data.UserGuid ?? '',
          });

          const delegateIdVal = data.delegateUserId ?? data.DelegateUserId;

          reset({
            autoDeletePeriod: data.autoDeleteAfterDays || data.AutoDeleteAfterDays || 'never',
            dataVisibility: data.defaultDataVisibility || data.DefaultDataVisibility || 'team',
            sessionTimeout: String(data.sessionTimeoutHours ?? data.SessionTimeoutHours ?? '24'),
            delegateUser: delegateIdVal !== null && delegateIdVal !== undefined ? String(delegateIdVal) : '',
          });
        } else {
          const errorText = await response.text();
          console.error('Failed to load data management settings:', response.status, errorText);
          setRawApiResponse(`API Error ${response.status}: ${errorText}`);
        }
      } catch (error: any) {
        console.error('Failed to load data management settings:', error);
        setRawApiResponse(`Fetch Exception: ${error?.message}`);
      } finally {
        setIsLoading(false);
      }
    }

    if (session !== undefined) {
      fetchDataManagementSettings();
    }
  }, [reset, session, status]);

  // Clear alert after 5 seconds
  useEffect(() => {
    if (message) {
      const timer = setTimeout(() => setMessage(null), 5000);
      return () => clearTimeout(timer);
    }
  }, [message]);

  const handleSubmitClick = async () => {
    const isFormValid = await trigger();
    if (!isFormValid) {
      setMessage({ type: 'error', text: errors.root?.message || 'Form validation failed. Please check all fields.' });
      return;
    }
    if (_.isEmpty(dirtyFields)) {
      setMessage({ type: 'error', text: 'No changes made to data management settings.' });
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

      const headers: HeadersInit = {
        'Content-Type': 'application/json',
      };

      if (token) {
        headers['Authorization'] = `Bearer ${token}`;
      }

      const payload = {
        UserId: userRecordIds.userId,
        UserGuid: userRecordIds.userGuid || undefined,
        AutoDeleteAfterDays: formData.autoDeletePeriod,
        DefaultDataVisibility: formData.dataVisibility,
        SessionTimeoutHours: parseInt(formData.sessionTimeout, 10) || 24,
        DelegateUserId: formData.delegateUser ? parseInt(formData.delegateUser, 10) : null,
      };

      const response = await fetch(`${backendUrl}/api/SetDataManagement`, {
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
        text: 'Data Management settings saved successfully!',
        type: 'success',
      });
      setDialogOpen(true);
      reset(formData);
    } catch (error: any) {
      const errorMessage = error.message.includes('HTTP error')
        ? `Failed to save settings: ${error.message}`
        : 'Failed to save settings. Please check your network or server status.';
      setDialogContent({
        title: 'Error',
        text: errorMessage,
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

  if (isLoading && _.isEmpty(dirtyFields)) {
    return (
      <Box className="flex justify-center items-center p-16 w-full">
        <CircularProgress />
      </Box>
    );
  }

  return (
    <div className="w-full max-w-5xl">
      {/* 🔍 RAW DEBUG TEST BOX: Shows exactly what the backend returned */}
      <Paper elevation={3} sx={{ p: 2, mb: 4, backgroundColor: '#1e1e1e', color: '#00ffcc', fontFamily: 'monospace', borderRadius: 2 }}>
        <Typography variant="subtitle2" sx={{ fontWeight: 'bold', mb: 1, color: '#ffcc00' }}>
          🔍 DEBUG: Raw Authenticated Backend Response (UserGuid: {userRecordIds.userGuid || 'None'})
        </Typography>
        <pre style={{ margin: 0, whiteSpace: 'pre-wrap', wordBreak: 'break-all', fontSize: '12px' }}>
          {rawApiResponse}
        </pre>
      </Paper>

      {message && (
        <Alert severity={message.type} className="mb-4">
          {message.text}
        </Alert>
      )}

      <form onSubmit={(e) => e.preventDefault()}>
        <Typography className="w-full text-xl mb-1" fontWeight="medium">
          Data Retention & Privacy
        </Typography>
        <Typography color="text.secondary" sx={{ mb: 4 }}>
          Select how long your eHuman conversations are retained before permanent deletion.
        </Typography>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-6 mb-8">
          <Controller
            name="autoDeletePeriod"
            control={control}
            render={({ field }) => (
              <FormControl fullWidth variant="outlined">
                <InputLabel id="auto-delete-label">Delete Data After</InputLabel>
                <Select
                  {...field}
                  labelId="auto-delete-label"
                  label="Delete Data After"
                >
                  <MenuItem value="never">Never (Manual Deletion)</MenuItem>
                  <MenuItem value="30">30 Days</MenuItem>
                  <MenuItem value="90">90 Days</MenuItem>
                  <MenuItem value="365">1 Year</MenuItem>
                </Select>
                <FormHelperText>Automatically delete raw usage data to comply with policies.</FormHelperText>
              </FormControl>
            )}
          />

          <Controller
            name="dataVisibility"
            control={control}
            render={({ field }) => (
              <FormControl fullWidth variant="outlined">
                <InputLabel id="data-visibility-label">Default Data Visibility</InputLabel>
                <Select
                  {...field}
                  labelId="data-visibility-label"
                  label="Default Data Visibility"
                >
                  <MenuItem value="private">Private (Only Me)</MenuItem>
                  <MenuItem value="team">Team (Colleagues)</MenuItem>
                  <MenuItem value="public">Public (Everyone)</MenuItem>
                </Select>
                <FormHelperText>Default access level for new data entries.</FormHelperText>
              </FormControl>
            )}
          />
        </div>

        <Box className="grid grid-cols-1 sm:grid-cols-2 gap-6 mb-4">
          <Controller
            name="sessionTimeout"
            control={control}
            render={({ field }) => (
              <TextField
                {...field}
                label="Session Timeout (Hours)"
                placeholder="e.g., 24"
                variant="outlined"
                fullWidth
                error={!!errors.sessionTimeout}
                helperText={errors.sessionTimeout?.message || 'Set how long you stay logged in without activity.'}
                InputProps={{
                  endAdornment: <Typography color="text.secondary">hours</Typography>,
                }}
              />
            )}
          />
        </Box>

        <Divider className="my-10 border-t" />

        <div className="grid grid-cols-1 gap-4">
          <Box className="flex items-center justify-between p-4 border rounded-lg">
            <Controller
              name="delegateUser"
              control={control}
              render={({ field }) => (
                <TextField
                  {...field}
                  label="Delegate Account Control"
                  placeholder="Enter delegate user ID..."
                  variant="outlined"
                  fullWidth
                  helperText="Grant temporary control of your data management settings to another user (User ID)."
                  sx={{ mt: 1 }}
                />
              )}
            />
          </Box>
        </div>

        <Divider className="mb-10 mt-11 border-t" />

        <div className="flex items-center justify-end space-x-2">
          <Button variant="outlined" disabled={_.isEmpty(dirtyFields)} onClick={() => reset(defaultValues)}>
            Cancel
          </Button>
          <Button
            variant="contained"
            color="secondary"
            disabled={_.isEmpty(dirtyFields) || !isValid || isLoading}
            onClick={handleSubmitClick}
          >
            {isLoading ? <CircularProgress size={24} /> : 'Save'}
          </Button>
        </div>
      </form>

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
    </div>
  );
}

export default DataTab;