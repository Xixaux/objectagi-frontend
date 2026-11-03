'use client';

import { useState, useRef } from 'react';
import { Box, Typography, IconButton } from '@mui/material';
import ContentCopyIcon from '@mui/icons-material/ContentCopy';
import CheckIcon from '@mui/icons-material/Check';
import RefreshIcon from '@mui/icons-material/Refresh';
import { styled } from '@mui/material/styles';
import { 
  useGetMessengerChatsQuery, 
  useGetMessengerChatQuery, 
  useGetMessengerUserProfileQuery, 
  useGetProcessOutputQuery 
} from '../../apps/messenger/MessengerApi';

const ProcessOutput = styled('div')(({ theme }) => ({
  position: 'relative',
  display: 'flex',
  flexDirection: 'column',
  overflowY: 'auto',
  border: '1px solid #333',
  borderRadius: '4px',
  backgroundColor: '#000000',
  color: '#ffffff',
  fontFamily: '"Consolas", "Courier New", monospace',
  fontSize: '12px',
  lineHeight: '1.5',
  height: 'auto',
  maxHeight: '80vh',
  minHeight: '300px',
  padding: '32px 16px 16px',
  '&::-webkit-scrollbar': { width: '8px' },
  '&::-webkit-scrollbar-track': { background: '#111' },
  '&::-webkit-scrollbar-thumb': { background: '#444', borderRadius: '4px' },
  '&::-webkit-scrollbar-thumb:hover': { background: '#666' },
  scrollbarWidth: 'thin',
  scrollbarColor: '#444 #111',
}));

export default function RTReport() {
  const [copied, setCopied] = useState(false);
  const outputRef = useRef<HTMLPreElement>(null);

  // Fetch user profile and chats to reliably identify user messages vs bot messages
  const { data: user } = useGetMessengerUserProfileQuery();
  const { data: chatList } = useGetMessengerChatsQuery();
  const activeChatId = chatList?.[0]?.id;
  const { data: messages } = useGetMessengerChatQuery(activeChatId, { skip: !activeChatId });

  // Strictly find the last message sent by the logged-in user
  const lastUserMessage = messages?.slice().reverse().find((m: any) => 
    user ? m.contactId === user.id : !m.contactId?.startsWith('bot')
  )?.value;

  const { data: processOutputData, isLoading, error, refetch } = useGetProcessOutputQuery(lastUserMessage, {
    skip: !lastUserMessage,
    pollingInterval: 2000,
  });

  const copyToClipboard = () => {
    const text = outputRef.current?.innerText || '';
    if (text) {
      navigator.clipboard.writeText(text).then(() => {
        setCopied(true);
        setTimeout(() => setCopied(false), 1500);
      });
    }
  };

  const reportText = isLoading
    ? 'Loading system output report...'
    : error
    ? `Error loading system output: ${JSON.stringify(error)}`
    : processOutputData?.output || 'Waiting for system output...';

  return (
    <Box sx={{ p: 4, width: '100%', maxWidth: '1200px', mx: 'auto', backgroundColor: '#000000', minHeight: '100vh', color: '#ffffff' }}>
      <Typography variant="h4" sx={{ mb: 4, fontWeight: 'bold', color: '#ffffff' }}>
        Developer Runtime & System Output Report
      </Typography>

      <Box sx={{ width: '100%', mb: 4, position: 'relative' }}>
        <ProcessOutput>
          <Box sx={{ position: 'absolute', top: 8, right: 8, display: 'flex', gap: 1 }}>
            <IconButton
              size="small"
              onClick={() => refetch()}
              title="Refresh output"
              sx={{ color: '#888', '&:hover': { color: '#fff' } }}
            >
              <RefreshIcon fontSize="small" />
            </IconButton>
            <IconButton
              size="small"
              onClick={copyToClipboard}
              title="Copy to clipboard"
              sx={{ color: '#888', '&:hover': { color: '#fff' } }}
            >
              {copied ? <CheckIcon fontSize="small" /> : <ContentCopyIcon fontSize="small" />}
            </IconButton>
          </Box>
          <pre ref={outputRef} style={{ margin: 0, whiteSpace: 'pre-wrap', fontSize: '13px' }}>
            {reportText}
          </pre>
        </ProcessOutput>
      </Box>
    </Box>
  );
}