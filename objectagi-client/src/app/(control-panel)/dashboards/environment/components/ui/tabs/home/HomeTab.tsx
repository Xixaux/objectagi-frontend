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

type MarkerItem = {
  id: number;
  shapeType: string;
  label: string;
  x: number;
  y: number;
  z: number;
  colorHex?: string;
};

function HomeTab() {
  const { data: session } = useSession();
  const [markers, setMarkers] = useState<MarkerItem[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchUserData = async () => {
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

        const response = await fetch(`${backendUrl}/api/SpatialEnvironment/markers`, {
          method: 'GET',
          headers,
        });

        if (!response.ok) {
          const errText = await response.text();
          throw new Error(`Error ${response.status}: ${errText || response.statusText}`);
        }

        const data: MarkerItem[] = await response.json();
        setMarkers(data);
      } catch (err: any) {
        console.error('Failed to fetch user data:', err);
        setError(err.message || 'Failed to load data.');
      } finally {
        setLoading(false);
      }
    };

    // Trigger fetch once session state is available
    if (session !== undefined) {
      fetchUserData();
    }
  }, [session]);

  return (
    <Box sx={{ p: 4, maxWidth: 600, mx: 'auto' }}>
      <Paper elevation={2} sx={{ p: 3, borderRadius: 2 }}>
        <Typography variant="h5" sx={{ mb: 1, fontWeight: 'bold' }}>
          Account Data Isolation Test
        </Typography>
        <Typography variant="body2" color="text.secondary" sx={{ mb: 3 }}>
          Displaying records fetched exclusively for the currently authenticated user session.
        </Typography>

        {loading ? (
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 2, py: 4 }}>
            <CircularProgress size={24} />
            <Typography variant="body2">Fetching user-specific records...</Typography>
          </Box>
        ) : error ? (
          <Box sx={{ p: 2, bgcolor: 'error.light', borderRadius: 1 }}>
            <Typography variant="body2" color="error.contrastText">
              {error}
            </Typography>
          </Box>
        ) : markers.length === 0 ? (
          <Typography variant="body2" sx={{ fontStyle: 'italic', color: 'text.secondary', py: 2 }}>
            No records found for this user account.
          </Typography>
        ) : (
          <List sx={{ border: '1px solid #e0e0e0', borderRadius: 1, p: 0 }}>
            {markers.map((item) => (
              <ListItem 
                key={item.id} 
                divider 
                sx={{ display: 'flex', justifyContent: 'space-between' }}
              >
                <ListItemText
                  primary={item.label || `${item.shapeType} #${item.id}`}
                  secondary={`Record ID: ${item.id} | Type: ${item.shapeType}`}
                />
                {item.colorHex && (
                  <Box
                    sx={{
                      width: 16,
                      height: 16,
                      borderRadius: '50%',
                      bgcolor: item.colorHex,
                      border: '1px solid #ccc',
                    }}
                  />
                )}
              </ListItem>
            ))}
          </List>
        )}
      </Paper>
    </Box>
  );
}

export default HomeTab;