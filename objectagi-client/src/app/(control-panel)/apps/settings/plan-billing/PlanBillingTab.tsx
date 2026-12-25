'use client';

import { useState, useEffect } from 'react';
import { z } from 'zod';
import { Controller, useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useSession } from 'next-auth/react';
import Typography from '@mui/material/Typography';
import Divider from '@mui/material/Divider';
import Button from '@mui/material/Button';
import ToggleButton from '@mui/material/ToggleButton';
import ToggleButtonGroup from '@mui/material/ToggleButtonGroup';
import clsx from 'clsx';
import Paper from '@mui/material/Paper';
import ObjectAGISvgIcon from '@objectagi/core/ObjectAGISvgIcon';
import Alert from '@mui/material/Alert';
import { Box } from '@mui/material';

type BillingInterval = 'month' | 'year';

type FormType = {
  plan: 'free' | 'professional' | 'enterprise';
};

interface SubscriptionDetails {
  plan: string;
  status: string;
  interval: string;
  currentPeriodEnd: string | null;
  createdAt: string | null;
  active: boolean;
  loading: boolean;
}

const plans = [
  {
    value: 'free',
    label: 'Free',
    details: 'Basic tier for solo exploration.',
    monthlyPrice: 0,
    yearlyPrice: 0,
    monthlyPriceId: null,
    yearlyPriceId: null,
  },
  {
    value: 'professional',
    label: 'Professional Edition',
    details: 'Full access to cognitive engines and spatial node graphs.',
    monthlyPrice: 19.99,
    yearlyPrice: 179.91,
    monthlyPriceId: 'price_1UbCJ3CyxMpQR5TeqhumYMS2',
    yearlyPriceId: 'price_1UbCKPCyxMpQR5Tef9UeTtiS',
  },
  {
    value: 'enterprise',
    label: 'Enterprise Edition',
    details: 'Advanced architecture for larger organizations.',
    monthlyPrice: 249.99,
    yearlyPrice: 2249.91,
    monthlyPriceId: 'price_1UbCVCCyxMpQR5Te0qSCmGN5',
    yearlyPriceId: 'price_1UbCVgCyxMpQR5TeQTlc9lDg',
  },
];

const schema = z.object({
  plan: z.enum(['free', 'professional', 'enterprise']),
});

function formatDate(value: string | null): string {
  if (!value) return '—';
  const parsed = new Date(value);
  if (Number.isNaN(parsed.getTime())) return '—';
  return parsed.toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
  });
}

function getBackendUrl(): string {
  return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5275';
}

function PlanBillingTab() {
  const { data: session, status: sessionStatus } = useSession();

  const accessToken =
    (session as { accessToken?: string } | null)?.accessToken ||
    (session?.user as { accessToken?: string } | undefined)?.accessToken ||
    '';

  const [isLoading, setIsLoading] = useState(false);
  const [isPortalLoading, setIsPortalLoading] = useState(false);
  const [interval, setInterval] = useState<BillingInterval>('month');

  const [resolvedUserGuid, setResolvedUserGuid] = useState<string>('');
  const [rawApiResponse, setRawApiResponse] = useState<string>('Waiting for fetch...');
  const [debugMeta, setDebugMeta] = useState<string>('');

  const [subStatus, setSubStatus] = useState<SubscriptionDetails>({
    plan: 'Loading subscription...',
    status: '',
    interval: '',
    currentPeriodEnd: null,
    createdAt: null,
    active: false,
    loading: true,
  });

  const { control, handleSubmit } = useForm<FormType>({
    defaultValues: { plan: 'professional' },
    resolver: zodResolver(schema),
  });

  useEffect(() => {
    if (sessionStatus === 'loading') return;

    let activeRequest = true;

    async function fetchStatus() {
      const backendUrl = getBackendUrl();
      const url = `${backendUrl}/api/billing/subscription`;

      setDebugMeta(
        `Session Status: ${sessionStatus} | Has Token: ${Boolean(accessToken)} | URL: ${url}`
      );

      if (session === undefined) {
        setDebugMeta(`Session Status: ${sessionStatus} | session is undefined`);
        setSubStatus((prev) => ({ ...prev, loading: false }));
        return;
      }

      setSubStatus((prev) => ({ ...prev, loading: true }));

      try {
        const headers: HeadersInit = {
          'Content-Type': 'application/json',
        };
        if (accessToken) {
          headers['Authorization'] = `Bearer ${accessToken}`;
        }

        const res = await fetch(url, {
          method: 'GET',
          headers,
          cache: 'no-store',
        });

        const responseText = await res.text();
        if (!activeRequest) return;

        setDebugMeta(
          `Session Status: ${sessionStatus} | Has Token: ${Boolean(accessToken)} | HTTP ${res.status} ${res.statusText} | URL: ${url}`
        );

        if (res.ok) {
          const data = responseText ? JSON.parse(responseText) : {};
          setRawApiResponse(JSON.stringify(data, null, 2));

          const userGuid = data.userId ?? data.UserId ?? data.userGuid ?? data.UserGuid ?? '';
          setResolvedUserGuid(userGuid);

          const hasSub = Boolean(data.hasSubscription);
          const statusValue = data.status || (hasSub ? 'active' : 'none');
          const isActive = hasSub && statusValue !== 'canceled';

          setSubStatus({
            plan: data.tier || 'Free',
            status: statusValue,
            interval: data.billingInterval || 'NONE',
            currentPeriodEnd: data.currentPeriodEnd ?? null,
            createdAt: data.createdAt ?? null,
            active: isActive,
            loading: false,
          });
        } else {
          setRawApiResponse(responseText || '(Empty error body)');
          setSubStatus({
            plan: 'Free',
            status: 'none',
            interval: 'NONE',
            currentPeriodEnd: null,
            createdAt: null,
            active: false,
            loading: false,
          });
        }
      } catch (err: unknown) {
        const message = err instanceof Error ? err.message : String(err);
        console.error('Failed to fetch subscription status', err);
        if (!activeRequest) return;
        setRawApiResponse(`Fetch Exception: ${message}`);
        setSubStatus({
          plan: 'Free',
          status: 'none',
          interval: 'NONE',
          currentPeriodEnd: null,
          createdAt: null,
          active: false,
          loading: false,
        });
      }
    }

    fetchStatus();
    return () => {
      activeRequest = false;
    };
  }, [accessToken, session, sessionStatus]);

  async function onSubmit(formData: FormType) {
    const selectedPlanConfig = plans.find((p) => p.value === formData.plan);
    if (!selectedPlanConfig) return;

    const priceId = interval === 'month' ? selectedPlanConfig.monthlyPriceId : selectedPlanConfig.yearlyPriceId;

    if (!priceId) {
      alert('Selected plan is free or does not require checkout.');
      return;
    }

    setIsLoading(true);
    try {
      const backendUrl = getBackendUrl();
      const headers: HeadersInit = { 'Content-Type': 'application/json' };
      if (accessToken) {
        headers['Authorization'] = `Bearer ${accessToken}`;
      }

      const response = await fetch(`${backendUrl}/api/billing/create-checkout-session`, {
        method: 'POST',
        headers,
        body: JSON.stringify({ userId: resolvedUserGuid || undefined, priceId }),
      });

      const data = await response.json();
      if (data.url) {
        window.location.href = data.url;
      } else {
        console.error('No checkout URL returned from server');
      }
    } catch (error) {
      console.error('Failed to create checkout session', error);
    } finally {
      setIsLoading(false);
    }
  }

  const handleExternalBilling = async () => {
    setIsPortalLoading(true);
    try {
      const backendUrl = getBackendUrl();
      const headers: HeadersInit = { 'Content-Type': 'application/json' };
      if (accessToken) {
        headers['Authorization'] = `Bearer ${accessToken}`;
      }

      const response = await fetch(`${backendUrl}/api/billing/create-portal-session`, {
        method: 'POST',
        headers,
        body: JSON.stringify({ userId: resolvedUserGuid || undefined }),
      });

      const data = await response.json();
      if (data.url) {
        window.location.href = data.url;
      } else {
        alert(data.error || 'Failed to open billing portal. Ensure you have an active subscription.');
      }
    } catch (error) {
      console.error('Failed to open billing portal', error);
    } finally {
      setIsPortalLoading(false);
    }
  };

  return (
    <div className="flex flex-col w-full max-w-5xl pb-12">
      <Paper
        elevation={3}
        sx={{
          p: 2,
          mb: 6,
          backgroundColor: '#1e1e1e',
          color: '#00ffcc',
          fontFamily: 'monospace',
          borderRadius: 2,
        }}
      >
        <Typography variant="subtitle2" sx={{ fontWeight: 'bold', mb: 0.5, color: '#ffcc00' }}>
          DEBUG: PlanBillingTab (UserGuid: {resolvedUserGuid || 'None'})
        </Typography>
        <Typography variant="caption" sx={{ display: 'block', mb: 1, color: '#9cdcfe' }}>
          {debugMeta}
        </Typography>
        <pre style={{ margin: 0, whiteSpace: 'pre-wrap', wordBreak: 'break-all', fontSize: '12px' }}>
          {rawApiResponse}
        </pre>
      </Paper>

      <form onSubmit={handleSubmit(onSubmit)}>
        <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4 w-full">
          <div>
            <Typography className="text-xl font-bold">Change your plan</Typography>
            <Typography color="text.secondary">Choose the tier that fits your architecture needs.</Typography>
          </div>

          <ToggleButtonGroup
            value={interval}
            exclusive
            onChange={(_, newInterval) => {
              if (newInterval) setInterval(newInterval);
            }}
            size="small"
            color="secondary"
          >
            <ToggleButton value="month">Monthly</ToggleButton>
            <ToggleButton value="year">Yearly (Save ~25%)</ToggleButton>
          </ToggleButtonGroup>
        </div>

        <div className="mt-8 grid w-full gap-6 sm:grid-cols-3">
          <Controller
            name="plan"
            control={control}
            render={({ field }) => (
              <>
                {plans.map((plan) => {
                  const currentPrice = interval === 'month' ? plan.monthlyPrice : plan.yearlyPrice;
                  const isSelected = field.value === plan.value;

                  return (
                    <Paper
                      key={plan.value}
                      sx={(theme) => ({
                        borderRadius: '12px',
                        '&.selected': {
                          border: `3px solid ${theme.palette.secondary.main}`,
                        },
                      })}
                      className={clsx(
                        'flex flex-1 cursor-pointer flex-col items-start justify-start p-6 border-3 border-transparent relative bg-neutral-900 text-white shadow-md transition-all',
                        isSelected ? 'selected' : 'border-neutral-800'
                      )}
                      onClick={() => field.onChange(plan.value)}
                    >
                      {isSelected && (
                        <ObjectAGISvgIcon className="absolute right-0 top-0 mr-3 mt-3" size={24} color="secondary">
                          heroicons-solid:check-circle
                        </ObjectAGISvgIcon>
                      )}
                      <Typography className="font-semibold uppercase tracking-wider text-sm">{plan.label}</Typography>
                      <Typography className="mt-2 text-sm" color="text.secondary">
                        {plan.details}
                      </Typography>
                      <div className="flex-auto" />
                      <div className="flex items-baseline mt-6 text-lg">
                        <Typography className="font-extrabold text-2xl">
                          {currentPrice.toLocaleString('en-US', {
                            style: 'currency',
                            currency: 'USD',
                          })}
                        </Typography>
                        <Typography color="text.secondary" className="text-sm ml-1">
                          {' '}
                          / {interval === 'month' ? 'month' : 'year'}
                        </Typography>
                      </div>
                    </Paper>
                  );
                })}
              </>
            )}
          />
        </div>

        <div className="mt-10 flex justify-end">
          <Button
            variant="contained"
            color="secondary"
            disabled={isLoading}
            type="submit"
            style={{ borderRadius: '12px', textTransform: 'none', padding: '10px 24px' }}
          >
            {isLoading ? 'Redirecting to Stripe...' : 'Update Subscription'}
          </Button>
        </div>
      </form>

      <Divider sx={{ my: 8 }} className="border-t" />

      <div className="w-full mt-2">
        <Typography className="text-xl mb-1 font-bold">Subscription & Billing</Typography>
        <Typography color="text.secondary">
          Manage your payment methods and download invoices securely via Stripe.
        </Typography>

        <Paper
          className="mt-6 flex flex-col sm:flex-row items-start sm:items-center justify-between p-6 bg-neutral-900 text-white border border-neutral-800"
          variant="outlined"
          sx={{ borderRadius: '12px' }}
        >
          <Box className="flex flex-col mb-4 sm:mb-0 space-y-1">
            <Typography variant="body1" className="font-semibold">
              Current Plan: {subStatus.loading ? 'Checking...' : subStatus.plan.toUpperCase()}
            </Typography>
            <Typography variant="body2" color="text.secondary">
              Status: {subStatus.loading ? '...' : subStatus.status.toUpperCase()} • Billing Interval:{' '}
              {subStatus.loading ? '...' : subStatus.active ? subStatus.interval : 'NONE'}
            </Typography>
            {!subStatus.loading && subStatus.currentPeriodEnd && (
              <Typography variant="body2" color="text.secondary">
                Current Period Ends: {formatDate(subStatus.currentPeriodEnd)}
              </Typography>
            )}
            {!subStatus.loading && subStatus.createdAt && (
              <Typography variant="body2" color="text.secondary">
                Subscribed Since: {formatDate(subStatus.createdAt)}
              </Typography>
            )}
          </Box>

          <Button
            variant="outlined"
            color="primary"
            disabled={isPortalLoading}
            onClick={handleExternalBilling}
            style={{ borderRadius: '12px', textTransform: 'none' }}
            startIcon={<ObjectAGISvgIcon size={20}>heroicons-solid:external-link</ObjectAGISvgIcon>}
          >
            {isPortalLoading ? 'Loading Portal...' : 'Manage Billing & Invoices'}
          </Button>
        </Paper>
      </div>

      <Box className="mt-8">
        <Alert severity="info" sx={{ borderRadius: '12px' }}>
          Subscription changes and receipt histories are processed securely through Stripe Checkout.
        </Alert>
      </Box>
    </div>
  );
}

export default PlanBillingTab;