// File: src/app/(control-panel)/apps/contacts/contact-list/ContactsList.tsx
'use client';

import { motion } from 'framer-motion';
import Typography from '@mui/material/Typography';
import List from '@mui/material/List';
import Divider from '@mui/material/Divider';
import ObjectAGILoading from '@objectagi/core/ObjectAGILoading';
import ObjectAGIUtils from '@objectagi/utils';
import { useGetMessengerContactsQuery } from '../../messenger/MessengerApi';
import ContactListItem from './ContactListItem';
import { Contact } from '../ContactsApi';

type ContactsListProps = {
  searchText: string;
};

function ContactsList({ searchText }: ContactsListProps) {
  const { data: contacts = [], isLoading, error } = useGetMessengerContactsQuery();

  if (isLoading) {
    return <ObjectAGILoading />;
  }

  if (error) {
    return (
      <div className="flex flex-1 items-center justify-center h-full">
        <Typography color="error" variant="h5">
          Failed to load contacts.
        </Typography>
      </div>
    );
  }

  // Filter contacts based on search input
  const filteredContacts = searchText.length === 0
    ? contacts
    : ObjectAGIUtils.filterArrayByString([...contacts], searchText);

  if (!filteredContacts || filteredContacts.length === 0) {
    return (
      <div className="flex flex-1 items-center justify-center h-full">
        <Typography color="text.secondary" variant="h5">
          No eHumans found!
        </Typography>
      </div>
    );
  }

  // Group filtered contacts alphabetically
  const groupedContacts = filteredContacts.reduce((acc: Record<string, Contact[]>, contact: Contact) => {
    const firstLetter = (contact.name || 'E').charAt(0).toUpperCase();
    if (!acc[firstLetter]) {
      acc[firstLetter] = [];
    }
    acc[firstLetter].push(contact);
    return acc;
  }, {});

  return (
    <motion.div
      initial={{ y: 20, opacity: 0 }}
      animate={{ y: 0, opacity: 1, transition: { delay: 0.2 } }}
      className="flex flex-col flex-auto w-full max-h-full border-x-1 overflow-y-auto"
    >
      {Object.entries(groupedContacts).map(([letter, groupContacts]) => (
        <div key={letter} className="relative">
          <Typography color="text.secondary" className="px-8 py-1 text-base font-medium">
            {letter}
          </Typography>
          <Divider />
          <List className="w-full m-0 p-0">
            {groupContacts.map((item: Contact) => (
              <ContactListItem key={item.id} contact={item} />
            ))}
          </List>
        </div>
      ))}
    </motion.div>
  );
}

export default ContactsList;