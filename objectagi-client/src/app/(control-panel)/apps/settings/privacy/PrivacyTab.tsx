'use client';

import Divider from '@mui/material/Divider';
import Typography from '@mui/material/Typography';
import Button from '@mui/material/Button';
import { Controller, useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useState, useEffect } from 'react';
import Switch from '@mui/material/Switch';
import FormControlLabel from '@mui/material/FormControlLabel';
import { Box, Alert, CircularProgress, Paper } from '@mui/material';
import Dialog from '@mui/material/Dialog';
import DialogTitle from '@mui/material/DialogTitle';
import DialogContent from '@mui/material/DialogContent';
import DialogContentText from '@mui/material/DialogContentText';
import DialogActions from '@mui/material/DialogActions';
import { useSession } from 'next-auth/react';

type SettingsFormType = {
    isAgiPublic: boolean;
    allowEhumansPublic: boolean;
    hideCreatedObjects: boolean;
    hideTerminatedUsers: boolean;
    hideCreatedUsers: boolean;
};

const defaultValues: SettingsFormType = {
    isAgiPublic: false,
    allowEhumansPublic: false,
    hideCreatedObjects: false,
    hideTerminatedUsers: true,
    hideCreatedUsers: false,
};

const schema = z.object({
    isAgiPublic: z.boolean(),
    allowEhumansPublic: z.boolean(),
    hideCreatedObjects: z.boolean(),
    hideTerminatedUsers: z.boolean(),
    hideCreatedUsers: z.boolean(),
});

function PrivacyTab() {
    const { data: session, status } = useSession();
    const [isLoading, setIsLoading] = useState(true);
    const [isSaving, setIsSaving] = useState(false);
    const [message, setMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);
    const [dialogOpen, setDialogOpen] = useState(false);
    const [dialogText, setDialogText] = useState('');

    // DIAGNOSTIC STATE: Holds the exact raw JSON response from backend
    const [rawApiResponse, setRawApiResponse] = useState<string>('Waiting for fetch...');
    const [debugMeta, setDebugMeta] = useState<string>('');
    const [userRecordIds, setUserRecordIds] = useState<{ userId: number; userGuid: string }>({
        userId: 0,
        userGuid: '',
    });

    const { control, handleSubmit, reset } = useForm<SettingsFormType>({
        defaultValues,
        resolver: zodResolver(schema),
    });

    // Fetch existing privacy settings for the authenticated user
    useEffect(() => {
        if (status === 'loading') return;

        async function fetchPrivacySettings() {
            const token = session?.accessToken || (session?.user as any)?.accessToken;
            const backendUrl = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5275';
            const url = `${backendUrl}/api/PrivacySettings/overview`;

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
                        isAgiPublic: data.isAgiPublic ?? data.IsAgiPublic ?? false,
                        allowEhumansPublic: data.allowEhumansPublic ?? data.AllowEhumansPublic ?? false,
                        hideCreatedObjects: data.hideCreatedObjects ?? data.HideCreatedObjects ?? false,
                        hideTerminatedUsers: data.hideTerminatedUsers ?? data.HideTerminatedUsers ?? true,
                        hideCreatedUsers: data.hideCreatedUsers ?? data.HideCreatedUsers ?? false,
                    });
                } else {
                    console.error('Failed to load privacy settings:', response.status, responseText);
                    setRawApiResponse(responseText || '(Empty error body)');
                }
            } catch (error: any) {
                console.error('Failed to load privacy settings:', error);
                setRawApiResponse(`Fetch Exception: ${error?.message || String(error)}`);
            } finally {
                setIsLoading(false);
            }
        }

        if (session !== undefined) {
            fetchPrivacySettings();
        } else {
            setDebugMeta(`Session Status: ${status} | session is undefined`);
            setIsLoading(false);
        }
    }, [reset, session, status]);

    const onSubmit = async (formData: SettingsFormType) => {
        setIsSaving(true);
        setMessage(null);

        try {
            const token = session?.accessToken || (session?.user as any)?.accessToken;
            const backendUrl = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5275';
            const url = `${backendUrl}/api/PrivacySettings`;

            const headers: HeadersInit = {
                'Content-Type': 'application/json',
            };

            if (token) {
                headers['Authorization'] = `Bearer ${token}`;
            }

            const payload = {
                UserId: userRecordIds.userId,
                UserGuid: userRecordIds.userGuid || undefined,
                IsAgiPublic: formData.isAgiPublic,
                AllowEhumansPublic: formData.allowEhumansPublic,
                HideCreatedObjects: formData.hideCreatedObjects,
                HideTerminatedUsers: formData.hideTerminatedUsers,
                HideCreatedUsers: formData.hideCreatedUsers,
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

            setDialogText('Privacy and sharing controls saved successfully!');
            setDialogOpen(true);
            reset(formData);
        } catch (error: any) {
            setMessage({
                type: 'error',
                text: error.message || 'Failed to save settings. Please check your network or server status.',
            });
        } finally {
            setIsSaving(false);
        }
    };

    const handleDialogClose = () => {
        setDialogOpen(false);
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
                🔍 DEBUG: PrivacyTab (UserGuid: {userRecordIds.userGuid || 'None'})
            </Typography>
            <Typography variant="caption" sx={{ display: 'block', mb: 1, color: '#9cdcfe' }}>
                {debugMeta}
            </Typography>
            <pre style={{ margin: 0, whiteSpace: 'pre-wrap', wordBreak: 'break-all', fontSize: '12px' }}>
                {rawApiResponse}
            </pre>
        </Paper>
    );

    if (isLoading) {
        return (
            <div className="flex flex-col p-16 sm:p-24 w-full max-w-5xl">
                {debugPanel}
                <Box className="flex justify-center items-center p-16 w-full">
                    <CircularProgress />
                </Box>
            </div>
        );
    }

    return (
        <div className="flex flex-col p-16 sm:p-24 w-full max-w-5xl">
            {debugPanel}

            <Typography variant="h4" className="mb-4">
                Privacy and Sharing Controls
            </Typography>
            <Typography color="text.secondary" sx={{ mb: 6 }}>
                Manage public visibility and data exposure toggles for your environment.
            </Typography>

            {message && (
                <Alert severity={message.type} className="mb-4">
                    {message.text}
                </Alert>
            )}

            <form onSubmit={handleSubmit(onSubmit)}>
                <Box className="flex flex-col gap-4 mb-8">
                    <Box className="flex flex-col border p-4 rounded-lg">
                        <Controller
                            name="isAgiPublic"
                            control={control}
                            render={({ field: { value, onChange } }) => (
                                <FormControlLabel
                                    control={<Switch checked={value} onChange={(e) => onChange(e.target.checked)} />}
                                    label={<Typography variant="body1" className="font-medium">Make AGI Environment Public</Typography>}
                                />
                            )}
                        />
                        <Typography variant="body2" color="text.secondary" className="pl-4">
                            If enabled, other users can view your core AGI environment configuration.
                        </Typography>
                    </Box>

                    <Box className="flex flex-col border p-4 rounded-lg">
                        <Controller
                            name="allowEhumansPublic"
                            control={control}
                            render={({ field: { value, onChange } }) => (
                                <FormControlLabel
                                    control={<Switch checked={value} onChange={(e) => onChange(e.target.checked)} />}
                                    label={<Typography variant="body1" className="font-medium">Allow eHumans to be Public</Typography>}
                                />
                            )}
                        />
                        <Typography variant="body2" color="text.secondary" className="pl-4">
                            If enabled, the eHumans you create can be shared and discovered by others.
                        </Typography>
                    </Box>

                    <Box className="flex flex-col border p-4 rounded-lg">
                        <Controller
                            name="hideCreatedObjects"
                            control={control}
                            render={({ field: { value, onChange } }) => (
                                <FormControlLabel
                                    control={<Switch checked={value} onChange={(e) => onChange(e.target.checked)} />}
                                    label={<Typography variant="body1" className="font-medium">Hide Created Objects</Typography>}
                                />
                            )}
                        />
                        <Typography variant="body2" color="text.secondary" className="pl-4">
                            Hide newly generated custom objects from public directory lists.
                        </Typography>
                    </Box>

                    <Box className="flex flex-col border p-4 rounded-lg">
                        <Controller
                            name="hideTerminatedUsers"
                            control={control}
                            render={({ field: { value, onChange } }) => (
                                <FormControlLabel
                                    control={<Switch checked={value} onChange={(e) => onChange(e.target.checked)} />}
                                    label={<Typography variant="body1" className="font-medium">Hide Terminated Users</Typography>}
                                />
                            )}
                        />
                        <Typography variant="body2" color="text.secondary" className="pl-4">
                            Automatically mask or hide terminated user records from standard logs.
                        </Typography>
                    </Box>

                    <Box className="flex flex-col border p-4 rounded-lg">
                        <Controller
                            name="hideCreatedUsers"
                            control={control}
                            render={({ field: { value, onChange } }) => (
                                <FormControlLabel
                                    control={<Switch checked={value} onChange={(e) => onChange(e.target.checked)} />}
                                    label={<Typography variant="body1" className="font-medium">Hide Created Users</Typography>}
                                />
                            )}
                        />
                        <Typography variant="body2" color="text.secondary" className="pl-4">
                            Keep newly provisioned user accounts hidden until activation is complete.
                        </Typography>
                    </Box>
                </Box>

                <Divider className="my-6" />

                <Box className="mt-4 flex justify-end">
                    <Button
                        type="submit"
                        variant="contained"
                        color="secondary"
                        disabled={isSaving}
                        className="w-full sm:w-auto"
                    >
                        {isSaving ? <CircularProgress size={24} /> : 'Save All Privacy Settings'}
                    </Button>
                </Box>
            </form>

            <Dialog open={dialogOpen} onClose={handleDialogClose} fullWidth maxWidth="sm">
                <DialogTitle>Success</DialogTitle>
                <DialogContent>
                    <DialogContentText className="mb-4">
                        {dialogText}
                    </DialogContentText>
                </DialogContent>
                <DialogActions>
                    <Button onClick={handleDialogClose} color="primary" variant="contained">
                        OK
                    </Button>
                </DialogActions>
            </Dialog>
        </div>
    );
}

export default PrivacyTab;