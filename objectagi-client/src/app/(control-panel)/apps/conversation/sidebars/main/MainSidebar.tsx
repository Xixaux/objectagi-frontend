'use client';

import ObjectAGIUtils from '@objectagi/utils';
import Input from '@mui/material/Input';
import List from '@mui/material/List';
import Paper from '@mui/material/Paper';
import Typography from '@mui/material/Typography';
import { motion } from 'motion/react';
import { useContext, useEffect, useMemo, useState } from 'react';
import clsx from 'clsx';
import ObjectAGISvgIcon from '@objectagi/core/ObjectAGISvgIcon';
import Box from '@mui/material/Box';
import { lighten } from '@mui/material/styles';
import { useRouter } from 'next/navigation';
import ContactListItem from './ContactListItem';
import UserAvatar from '../../components/UserAvatar';
import MainSidebarMoreMenu from './MainSidebarMoreMenu';
import ChatListItem from './ChatListItem';
import {
    useGetMessengerChatsQuery,
    useGetMessengerContactsQuery,
    useGetMessengerUserProfileQuery,
    useCreateMessengerChatMutation
} from '../../MessengerApi';
import MessengerAppContext from '@/app/(control-panel)/apps/messenger/contexts/MessengerAppContext';

/**
 * The main sidebar.
 */
function MainSidebar() {
    const { setUserSidebarOpen } = useContext(MessengerAppContext);
    const router = useRouter();
    const { data: contacts } = useGetMessengerContactsQuery();
    const { data: user } = useGetMessengerUserProfileQuery();
    const { data: chatList } = useGetMessengerChatsQuery();
    const [createChat] = useCreateMessengerChatMutation();

    const [searchText, setSearchText] = useState('');

    // Guest Auto-Initialization Hook: Automatically bind guest to the system bot
    useEffect(() => {
        async function initGuestChatSession() {
            // Check if user is a guest (profile email indicates local guest session)
            const isGuest = user?.email?.includes('guest@objectagi.local') || user?.id?.startsWith('guest_');

            if (isGuest && contacts && contacts.length > 0 && chatList) {
                const systemBot = contacts.find((c) => c.isSystem);
                if (systemBot) {
                    const existingChat = chatList.find((chat) => chat.contactIds.includes(systemBot.id));
                    if (existingChat) {
                        // If chat already exists, silently navigate into it if not already there
                        if (!window.location.pathname.includes(existingChat.id)) {
                            router.replace(`/apps/messenger/${existingChat.id}`);
                        }
                    } else {
                        // Create a new chat session with the system bot
                        try {
                            const newChat = await createChat({
                                contactIds: [systemBot.id],
                                unreadCount: 0,
                                muted: false,
                                lastMessage: '',
                                lastMessageAt: new Date().toISOString()
                            }).unwrap();
                            if (newChat?.id) {
                                router.replace(`/apps/messenger/${newChat.id}`);
                            }
                        } catch (err) {
                            console.error('Failed to initialize guest chat session:', err);
                        }
                    }
                }
            }
        }

        initGuestChatSession();
    }, [user, contacts, chatList, createChat, router]);

    function handleSearchText(event: React.ChangeEvent<HTMLInputElement>) {
        setSearchText(event.target.value);
    }

    return (
        <div className="flex flex-col flex-auto">
            <Box
                className="py-4 px-6 border-b-1 flex flex-col shrink-0 sticky top-0 z-10"
                sx={(theme) => ({
                    backgroundColor: lighten(theme.palette.background.default, 0.02),
                    ...theme.applyStyles('light', {
                        backgroundColor: lighten(theme.palette.background.default, 0.4)
                    })
                })}
            >
                <div className="flex justify-between items-center mb-4">
                    {user && (
                        <div
                            className="flex items-center cursor-pointer"
                            onClick={() => setUserSidebarOpen(true)}
                            onKeyDown={() => setUserSidebarOpen(true)}
                            role="button"
                            tabIndex={0}
                        >
                            <UserAvatar
                                className="relative"
                                user={user}
                            />
                            <Typography className="mx-4 font-medium">{user?.name}</Typography>
                        </div>
                    )}
                    <MainSidebarMoreMenu className="-mx-4" />
                </div>
                {useMemo(
                    () => (
                        <Paper className="flex p-1 items-center w-full px-2 py-1 border-1 rounded-lg h-9 shadow-none">
                            <ObjectAGISvgIcon color="action">heroicons-solid:magnifying-glass</ObjectAGISvgIcon>
                            <Input
                                placeholder="Search or start new chat"
                                className="flex flex-1"
                                disableUnderline
                                fullWidth
                                value={searchText}
                                inputProps={{
                                    'aria-label': 'Search'
                                }}
                                onChange={handleSearchText}
                            />
                        </Paper>
                    ),
                    [searchText]
                )}
            </Box>
            <div className="flex-auto">
                <List className="w-full">
                    {useMemo(() => {
                        if (!contacts || !chatList) {
                            return null;
                        }

                        function getFilteredArray<T>(arr: T[], _searchText: string): T[] {
                            if (_searchText.length === 0) {
                                return arr;
                            }

                            return ObjectAGIUtils.filterArrayByString(arr, _searchText);
                        }

                        const filteredContacts = getFilteredArray([...contacts], searchText);

                        const filteredChatList = chatList.filter((chat) =>
                            filteredContacts.some((contact) => chat.contactIds.includes(contact.id))
                        );

                        const container = {
                            show: {
                                transition: {
                                    staggerChildren: 0.02
                                }
                            }
                        };

                        const item = {
                            hidden: { opacity: 0, y: 10 },
                            show: { opacity: 1, y: 0 }
                        };

                        return (
                            <motion.div
                                className="flex flex-col shrink-0"
                                variants={container}
                                initial="hidden"
                                animate="show"
                            >
                                {filteredChatList.length > 0 && (
                                    <motion.div variants={item}>
                                        <Typography
                                            className="font-medium text-2xl px-6 pt-4"
                                            color="secondary.main"
                                        >
                                            Chats
                                        </Typography>
                                    </motion.div>
                                )}

                                {filteredChatList.map((chat, index) => (
                                    <motion.div
                                        variants={item}
                                        key={chat.id}
                                    >
                                        <div className={clsx(filteredChatList.length !== index + 1 && 'border-b-1')}>
                                            <ChatListItem item={chat} />
                                        </div>
                                    </motion.div>
                                ))}

                                {filteredContacts.length > 0 && (
                                    <motion.div variants={item}>
                                        <Typography
                                            className="font-medium text-2xl px-6 pt-4"
                                            color="secondary.main"
                                        >
                                            Contacts
                                        </Typography>
                                    </motion.div>
                                )}

                                {filteredContacts.map((contact, index) => (
                                    <motion.div
                                        variants={item}
                                        key={contact.id}
                                    >
                                        <div className={clsx(filteredContacts.length !== index + 1 && 'border-b-1')}>
                                            <ContactListItem item={contact} />
                                        </div>
                                    </motion.div>
                                ))}
                            </motion.div>
                        );
                    }, [contacts, chatList, searchText])}
                </List>
            </div>
        </div>
    );
}

export default MainSidebar;