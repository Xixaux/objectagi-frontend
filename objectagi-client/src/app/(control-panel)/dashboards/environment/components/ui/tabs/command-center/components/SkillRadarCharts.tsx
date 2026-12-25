'use client';

import { useEffect, useState } from 'react';
import Typography from '@mui/material/Typography';
import Box from '@mui/material/Box';
import Paper from '@mui/material/Paper';
import List from '@mui/material/List';
import ListItem from '@mui/material/ListItem';
import ListItemText from '@mui/material/ListItemText';
import CircularProgress from '@mui/material/CircularProgress';
import { useSession } from 'next-auth/react';

type WidgetRecord = {
  id: number;
  widgetName: string;
  title: string;
  dataName: string;
  dataCount: number;
  extraName: string;
  extraCount: number;
  detailText?: string;
};

type DailySeriesRecord = {
  seriesDataId: number;
  timeRangeKey: string;
  dayLabel: string;
  seriesName: string;
  issueCount: number;
  recordDate?: string;
};

export default function GithubAnalyticsDashboard() {
  const { data: session } = useSession();
  
  const [issuesWidgets, setIssuesWidgets] = useState<WidgetRecord[]>([]);
  const [overdueWidgets, setOverdueWidgets] = useState<WidgetRecord[]>([]);
  const [dailySeriesWidgets, setDailySeriesWidgets] = useState<DailySeriesRecord[]>([]);
  
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchDashboardData = async () => {
      try {
        setLoading(true);
        setError(null);

        const token = session?.accessToken;
        const backendUrl = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5275';
        
        const headers: HeadersInit = {
          'Content-Type': 'application/json',
        };

        if (token) {
          headers['Authorization'] = `Bearer ${token}`;
        }

        // Fetch all three endpoints concurrently maintaining parity
        const [issuesRes, overdueRes, dailySeriesRes] = await Promise.all([
          fetch(`${backendUrl}/api/IssuesWidgetData`, { method: 'GET', headers }),
          fetch(`${backendUrl}/api/OverdueWidgetData`, { method: 'GET', headers }),
          fetch(`${backendUrl}/api/GitHubIssueDailySeries`, { method: 'GET', headers }),
        ]);

        if (!issuesRes.ok) {
          const errText = await issuesRes.text();
          throw new Error(`Issues API Error ${issuesRes.status}: ${errText || issuesRes.statusText}`);
        }

        if (!overdueRes.ok) {
          const errText = await overdueRes.text();
          throw new Error(`Overdue API Error ${overdueRes.status}: ${errText || overdueRes.statusText}`);
        }

        if (!dailySeriesRes.ok) {
          const errText = await dailySeriesRes.text();
          throw new Error(`Daily Series API Error ${dailySeriesRes.status}: ${errText || dailySeriesRes.statusText}`);
        }

        const issuesData: WidgetRecord[] = await issuesRes.json();
        const overdueData: WidgetRecord[] = await overdueRes.json();
        const dailySeriesData: DailySeriesRecord[] = await dailySeriesRes.json();

        setIssuesWidgets(Array.isArray(issuesData) ? issuesData : []);
        setOverdueWidgets(Array.isArray(overdueData) ? overdueData : []);
        setDailySeriesWidgets(Array.isArray(dailySeriesData) ? dailySeriesData : []);
      } catch (err: any) {
        console.error('Failed to fetch dashboard data:', err);
        setError(err.message || 'Failed to load data.');
      } finally {
        setLoading(false);
      }
    };

    if (session !== undefined) {
      fetchDashboardData();
    }
  }, [session]);

  return (
    <Box sx={{ p: 4, maxWidth: 800, mx: 'auto', display: 'flex', flexDirection: 'column', gap: 4 }}>
      
      {/* SECTION 1: Issues Widgets */}
      <Paper elevation={2} sx={{ p: 3, borderRadius: 2 }}>
        <Typography variant="h5" sx={{ mb: 1, fontWeight: 'bold' }}>
          Issues Analytics Records
        </Typography>
        <Typography variant="body2" color="text.secondary" sx={{ mb: 3 }}>
          Displaying records fetched exclusively for the currently authenticated user session.
        </Typography>

        {loading ? (
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 2, py: 4 }}>
            <CircularProgress size={24} />
            <Typography variant="body2">Fetching issues records...</Typography>
          </Box>
        ) : error ? (
          <Box sx={{ p: 2, bgcolor: 'error.light', borderRadius: 1 }}>
            <Typography variant="body2" color="error.contrastText">
              {error}
            </Typography>
          </Box>
        ) : issuesWidgets.length === 0 ? (
          <Typography variant="body2" sx={{ fontStyle: 'italic', color: 'text.secondary', py: 2 }}>
            No records found for this user account.
          </Typography>
        ) : (
          <List sx={{ border: '1px solid #e0e0e0', borderRadius: 1, p: 0 }}>
            {issuesWidgets.map((item) => (
              <ListItem 
                key={item.id} 
                divider 
                sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', py: 2 }}
              >
                <ListItemText
                  primary={item.title || item.widgetName}
                  secondary={
                    <>
                      <Typography component="span" variant="body2" color="text.primary" display="block">
                        <strong>{item.dataName}:</strong> {item.dataCount} &nbsp;|&nbsp; <strong>{item.extraName}:</strong> {item.extraCount}
                      </Typography>
                      {item.detailText && (
                        <Typography component="span" variant="caption" color="text.secondary" display="block" sx={{ mt: 0.5 }}>
                          {item.detailText}
                        </Typography>
                      )}
                    </>
                  }
                />
              </ListItem>
            ))}
          </List>
        )}
      </Paper>

      {/* SECTION 2: Overdue Widgets */}
      <Paper elevation={2} sx={{ p: 3, borderRadius: 2 }}>
        <Typography variant="h5" sx={{ mb: 1, fontWeight: 'bold' }}>
          Overdue Analytics Records
        </Typography>
        <Typography variant="body2" color="text.secondary" sx={{ mb: 3 }}>
          Displaying overdue metrics fetched exclusively for the currently authenticated user session.
        </Typography>

        {loading ? (
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 2, py: 4 }}>
            <CircularProgress size={24} />
            <Typography variant="body2">Fetching overdue records...</Typography>
          </Box>
        ) : error ? (
          <Box sx={{ p: 2, bgcolor: 'error.light', borderRadius: 1 }}>
            <Typography variant="body2" color="error.contrastText">
              {error}
            </Typography>
          </Box>
        ) : overdueWidgets.length === 0 ? (
          <Typography variant="body2" sx={{ fontStyle: 'italic', color: 'text.secondary', py: 2 }}>
            No records found for this user account.
          </Typography>
        ) : (
          <List sx={{ border: '1px solid #e0e0e0', borderRadius: 1, p: 0 }}>
            {overdueWidgets.map((item) => (
              <ListItem 
                key={item.id} 
                divider 
                sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', py: 2 }}
              >
                <ListItemText
                  primary={item.title || item.widgetName}
                  secondary={
                    <>
                      <Typography component="span" variant="body2" color="text.primary" display="block">
                        <strong>{item.dataName}:</strong> {item.dataCount} &nbsp;|&nbsp; <strong>{item.extraName}:</strong> {item.extraCount}
                      </Typography>
                      {item.detailText && (
                        <Typography component="span" variant="caption" color="text.secondary" display="block" sx={{ mt: 0.5 }}>
                          {item.detailText}
                        </Typography>
                      )}
                    </>
                  }
                />
              </ListItem>
            ))}
          </List>
        )}
      </Paper>

      {/* SECTION 3: GitHub Issue Daily Series Widgets */}
      <Paper elevation={2} sx={{ p: 3, borderRadius: 2 }}>
        <Typography variant="h5" sx={{ mb: 1, fontWeight: 'bold' }}>
          GitHub Issue Daily Series Records
        </Typography>
        <Typography variant="body2" color="text.secondary" sx={{ mb: 3 }}>
          Displaying daily time-series metrics fetched exclusively for the currently authenticated user session.
        </Typography>

        {loading ? (
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 2, py: 4 }}>
            <CircularProgress size={24} />
            <Typography variant="body2">Fetching daily series records...</Typography>
          </Box>
        ) : error ? (
          <Box sx={{ p: 2, bgcolor: 'error.light', borderRadius: 1 }}>
            <Typography variant="body2" color="error.contrastText">
              {error}
            </Typography>
          </Box>
        ) : dailySeriesWidgets.length === 0 ? (
          <Typography variant="body2" sx={{ fontStyle: 'italic', color: 'text.secondary', py: 2 }}>
            No records found for this user account.
          </Typography>
        ) : (
          <List sx={{ border: '1px solid #e0e0e0', borderRadius: 1, p: 0 }}>
            {dailySeriesWidgets.map((item) => (
              <ListItem 
                key={item.seriesDataId} 
                divider 
                sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', py: 2 }}
              >
                <ListItemText
                  primary={`${item.seriesName} (${item.dayLabel})`}
                  secondary={
                    <>
                      <Typography component="span" variant="body2" color="text.primary" display="block">
                        <strong>Issue Count:</strong> {item.issueCount} &nbsp;|&nbsp; <strong>Range:</strong> {item.timeRangeKey}
                      </Typography>
                      {item.recordDate && (
                        <Typography component="span" variant="caption" color="text.secondary" display="block" sx={{ mt: 0.5 }}>
                          Date: {item.recordDate}
                        </Typography>
                      )}
                    </>
                  }
                />
              </ListItem>
            ))}
          </List>
        )}
      </Paper>

    </Box>
  );
}