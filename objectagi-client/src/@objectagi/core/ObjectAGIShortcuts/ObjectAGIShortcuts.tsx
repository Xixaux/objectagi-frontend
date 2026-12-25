'use client';

import { amber } from '@mui/material/colors';
import IconButton from '@mui/material/IconButton';
import Tooltip from '@mui/material/Tooltip';
import Popover from '@mui/material/Popover';
import Box from '@mui/material/Box';
import Typography from '@mui/material/Typography';
import LinearProgress from '@mui/material/LinearProgress';
import Divider from '@mui/material/Divider';
import clsx from 'clsx';
import { memo, useEffect, useMemo, useState } from 'react';
import Link from '@objectagi/core/Link';
import _ from 'lodash';
import { useSession } from 'next-auth/react';
import ObjectAGISvgIcon from '../ObjectAGISvgIcon';
import { ObjectAGIFlatNavItemType } from '../ObjectAGINavItemType';

// Define the interface matching your C# model response (supporting both camelCase and PascalCase)
type AccountHealthData = {
    totalQueries?: number;
    TotalQueries?: number;
    totalQueriesText?: string;
    TotalQueriesText?: string;
    dataArtifactsQuota?: number;
    DataArtifactsQuota?: number;
    dataArtifactsQuotaText?: string;
    DataArtifactsQuotaText?: string;
    eHumanDeployments?: number;
    EHumanDeployments?: number;
    eHumanDeploymentsText?: string;
    EHumanDeploymentsText?: string;
    openSessionsMemoryMB?: number;
    OpenSessionsMemoryMB?: number;
    openSessionsText?: string;
    OpenSessionsText?: string;
    environmentResourcesMemoryMB?: number;
    EnvironmentResourcesMemoryMB?: number;
    environmentResourcesText?: string;
    EnvironmentResourcesText?: string;
    totalSessionTimeMB?: number;
    TotalSessionTimeMB?: number;
    totalSessionTimeText?: string;
    TotalSessionTimeText?: string;
};

type ObjectAGIShortcutsProps = {
    className?: string;
    navigation: ObjectAGIFlatNavItemType[];
    onChange: (T: string[]) => void;
    shortcuts?: string[];
    variant?: 'horizontal' | 'vertical';
    accountId?: string;
    userId?: string;
};

function ObjectAGIShortcuts(props: ObjectAGIShortcutsProps) {
    const {
        navigation = [],
        shortcuts = [],
        variant = 'horizontal',
        className = '',
        accountId,
        userId,
    } = props;

    const { data: session } = useSession();
    const [shortcutItems, setShortcutItems] = useState<ObjectAGIFlatNavItemType[]>([]);
    const [telemetryAnchor, setTelemetryAnchor] = useState<HTMLElement | null>(null);

    // State for health monitor data, loading, and error message
    const [healthData, setHealthData] = useState<AccountHealthData | null>(null);
    const [loading, setLoading] = useState<boolean>(false);
    const [errorMessage, setErrorMessage] = useState<string | null>(null);

    useEffect(() => {
        const _shortcutItems = shortcuts
            ? shortcuts.map((id) => _.find(navigation, { id }))
            : ([] as ObjectAGIFlatNavItemType[]);

        setShortcutItems(_shortcutItems);
    }, [shortcuts, navigation]);

    // Fetch data when the popover opens using session access token
    const handleTelemetryOpen = async (event: React.MouseEvent<HTMLElement>) => {
        setTelemetryAnchor(event.currentTarget);
        setErrorMessage(null);

        try {
            setLoading(true);

            const params = new URLSearchParams();
            if (accountId) params.append('accountId', accountId);
            if (userId) params.append('userId', userId);

            const queryString = params.toString();
            const url = queryString
                ? `/api/AccountHealthMonitor?${queryString}`
                : '/api/AccountHealthMonitor';

            const token = session?.accessToken;
            const backendUrl = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5275';
            
            const headers: HeadersInit = {
                'Content-Type': 'application/json',
            };

            if (token) {
                headers['Authorization'] = `Bearer ${token}`;
            }

            const response = await fetch(`${backendUrl}${url}`, {
                method: 'GET',
                headers,
            });

            if (response.ok) {
                const data = await response.json();
                setHealthData(data);
            } else {
                const errText = await response.text();
                console.error('AccountHealthMonitor API error:', response.status, errText);
                setHealthData(null);
                setErrorMessage(`Error ${response.status}: ${errText || response.statusText}`);
            }
        } catch (error: any) {
            console.error('Failed to fetch account health monitor data:', error);
            setHealthData(null);
            setErrorMessage(error?.message || 'Network error fetching telemetry.');
        } finally {
            setLoading(false);
        }
    };

    const handleTelemetryClose = () => {
        setTelemetryAnchor(null);
    };

    const open = Boolean(telemetryAnchor);

    // Normalize both camelCase and PascalCase fields
    const totalQueries = healthData?.totalQueries ?? healthData?.TotalQueries ?? 0;
    const totalQueriesText =
        healthData?.totalQueriesText ?? healthData?.TotalQueriesText ?? `${totalQueries} / 3,000`;

    const dataArtifactsQuota = healthData?.dataArtifactsQuota ?? healthData?.DataArtifactsQuota ?? 0;
    const dataArtifactsQuotaText =
        healthData?.dataArtifactsQuotaText ??
        healthData?.DataArtifactsQuotaText ??
        `${dataArtifactsQuota}% Used`;

    const eHumanDeployments = healthData?.eHumanDeployments ?? healthData?.EHumanDeployments ?? 0;
    const eHumanDeploymentsText =
        healthData?.eHumanDeploymentsText ??
        healthData?.EHumanDeploymentsText ??
        `${eHumanDeployments} Active`;

    const openSessionsMemoryMB =
        healthData?.openSessionsMemoryMB ?? healthData?.OpenSessionsMemoryMB ?? 0;
    const openSessionsText =
        healthData?.openSessionsText ??
        healthData?.OpenSessionsText ??
        `${openSessionsMemoryMB} MB`;

    const environmentResourcesMemoryMB =
        healthData?.environmentResourcesMemoryMB ?? healthData?.EnvironmentResourcesMemoryMB ?? 0;
    const environmentResourcesText =
        healthData?.environmentResourcesText ??
        healthData?.EnvironmentResourcesText ??
        `${environmentResourcesMemoryMB} MB`;

    const totalSessionTimeMB =
        healthData?.totalSessionTimeMB ?? healthData?.TotalSessionTimeMB ?? 0;
    const totalSessionTimeText =
        healthData?.totalSessionTimeText ??
        healthData?.TotalSessionTimeText ??
        `${totalSessionTimeMB} MB`;

    return (
        <Box className={clsx('flex shrink overflow-hidden', variant === 'vertical' ? 'flex-col' : '', className)}>
            {useMemo(() => {
                return (
                    <Box
                        className={clsx(
                            'flex flex-1 items-center rounded-lg',
                            variant === 'vertical' ? 'flex-col' : 'max-h-9'
                        )}
                    >
                        {shortcutItems.map(
                            (_item) =>
                                _item && (
                                    <Link
                                        to={_item.url}
                                        key={_item.id}
                                        role="button"
                                    >
                                        <Tooltip
                                            title={_item.title}
                                            placement={variant === 'horizontal' ? 'bottom' : 'left'}
                                        >
                                            <IconButton className="h-9 w-9 p-0 rounded-none">
                                                {_item.icon ? (
                                                    <ObjectAGISvgIcon size={20}>{_item.icon}</ObjectAGISvgIcon>
                                                ) : (
                                                    <span className="text-2xl font-semibold uppercase">
                                                        {_item.title[0]}
                                                    </span>
                                                )}
                                            </IconButton>
                                        </Tooltip>
                                    </Link>
                                )
                        )}

                        <Tooltip title="System Telemetry & Quota Status" placement="bottom">
                            <IconButton
                                className="h-9 w-9 p-0 rounded-none"
                                onClick={handleTelemetryOpen}
                                aria-haspopup="true"
                            >
                                <ObjectAGISvgIcon
                                    size={20}
                                    sx={{
                                        color: '#000000',
                                        '& stroke': { strokeWidth: '1.2px !important' },
                                        '& path': { strokeWidth: '1.2px !important' },
                                    }}
                                >
                                    heroicons-outline:eye
                                </ObjectAGISvgIcon>
                            </IconButton>
                        </Tooltip>
                    </Box>
                );
            }, [variant, shortcutItems, telemetryAnchor])}

            <Popover
                open={open}
                anchorEl={telemetryAnchor}
                onClose={handleTelemetryClose}
                anchorOrigin={{
                    vertical: 'bottom',
                    horizontal: 'left',
                }}
                transformOrigin={{
                    vertical: 'top',
                    horizontal: 'left',
                }}
                PaperProps={{
                    className: 'w-80 p-4 shadow-lg rounded-xl mt-2',
                }}
            >
                <Typography variant="subtitle2" className="font-bold mb-0.5">
                    Account Health Monitor
                </Typography>
                <Typography variant="caption" color="text.secondary" className="block mb-3">
                </Typography>

                <Divider className="mb-3" />

                {loading ? (
                    <Typography variant="body2" className="py-4 text-center text-slate-500">
                        Loading telemetry...
                    </Typography>
                ) : errorMessage ? (
                    <Typography variant="body2" color="error" className="py-3 text-xs break-words">
                        {errorMessage}
                    </Typography>
                ) : (
                    <>
                        {/* 1) Remaining Queries */}
                        <Box className="mb-3">
                            <Box className="flex justify-between text-sm mb-1">
                                <span className="text-slate-600">Total eHuman Queries</span>
                                <span className="font-semibold">{totalQueriesText}</span>
                            </Box>
                            <LinearProgress
                                variant="determinate"
                                value={Math.min((totalQueries / 3000) * 100, 100)}
                                className="h-2 rounded"
                            />
                        </Box>

                        {/* 2) AI Training Data Quota */}
                        <Box className="mb-3">
                            <Box className="flex justify-between text-sm mb-1">
                                <span className="text-slate-600">Data Artifacts Quota</span>
                                <span className="font-semibold">{dataArtifactsQuotaText}</span>
                            </Box>
                            <LinearProgress
                                variant="determinate"
                                value={Math.min(Number(dataArtifactsQuota), 100)}
                                color="secondary"
                                className="h-2 rounded"
                            />
                        </Box>

                        {/* 3) Total AIs / eHumans Remaining */}
                        <Box className="mb-4 bg-slate-50 p-2.5 rounded-lg flex justify-between items-center">
                            <span className="text-sm text-slate-600 font-medium">eHuman Deployments:</span>
                            <span className="text-sm font-bold text-indigo-600">{eHumanDeploymentsText}</span>
                        </Box>

                        {/* 4) Mini Breakdown / Data Distribution Header */}
                        <Typography variant="caption" className="font-semibold text-slate-700 block mb-2">
                            Memory Footprint (MB)
                        </Typography>
                        <Box className="space-y-1.5 bg-slate-50 p-3 rounded-lg text-xs">
                            <Box className="flex justify-between">
                                <span className="truncate max-w-[140px]">Open Sessions</span>
                                <span className="font-mono font-medium">{openSessionsText}</span>
                            </Box>
                            <Box className="flex justify-between">
                                <span className="truncate max-w-[140px]">Environment Resources</span>
                                <span className="font-mono font-medium">{environmentResourcesText}</span>
                            </Box>
                            <Box className="flex justify-between">
                                <span className="truncate max-w-[140px]">Total Session Time</span>
                                <span className="font-mono font-medium">{totalSessionTimeText}</span>
                            </Box>
                        </Box>
                    </>
                )}
            </Popover>
        </Box>
    );
}

export default memo(ObjectAGIShortcuts);