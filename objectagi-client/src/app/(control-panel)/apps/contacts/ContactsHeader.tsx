// File: src/app/(control-panel)/apps/contacts/ContactsHeader.tsx
'use client';

import Input from '@mui/material/Input';
import Typography from '@mui/material/Typography';
import { motion } from 'framer-motion';
import Button from '@mui/material/Button';
import NavLinkAdapter from '@objectagi/core/NavLinkAdapter';
import ObjectAGISvgIcon from '@objectagi/core/ObjectAGISvgIcon';
import Box from '@mui/material/Box';
import { ChangeEvent } from 'react';
import PageBreadcrumb from 'src/components/PageBreadcrumb';
import ObjectAGIUtils from '@objectagi/utils';
import { useGetMessengerContactsQuery } from '../messenger/MessengerApi';

type ContactsHeaderProps = {
  searchText: string;
  onSearchChange: (value: string) => void;
};

function ContactsHeader({ searchText, onSearchChange }: ContactsHeaderProps) {
  const { data: contacts = [] } = useGetMessengerContactsQuery();

  const filteredData = searchText.length === 0
    ? contacts
    : ObjectAGIUtils.filterArrayByString([...contacts], searchText);

  return (
    <div className="p-6 sm:p-8 w-full">
      <PageBreadcrumb className="mb-2" />

      <div className="flex flex-col space-y-1">
        <motion.span
          initial={{ x: -20 }}
          animate={{ x: 0, transition: { delay: 0.2 } }}
        >
          <Typography className="text-4xl font-extrabold leading-none tracking-tight">Contacts</Typography>
        </motion.span>
        <motion.span
          initial={{ y: -20, opacity: 0 }}
          animate={{ y: 0, opacity: 1, transition: { delay: 0.2 } }}
        >
          <Typography
            component={motion.span}
            className="text-base font-medium ml-0.5"
            color="text.secondary"
          >
            {`${filteredData?.length} eHumans`}
          </Typography>
        </motion.span>
      </div>
      <div className="flex flex-1 items-center mt-4 space-x-2">
        <Box
          component={motion.div}
          initial={{ y: -20, opacity: 0 }}
          animate={{ y: 0, opacity: 1, transition: { delay: 0.2 } }}
          className="flex flex-1 w-full sm:w-auto items-center px-3 border-1 rounded-lg h-9"
        >
          <ObjectAGISvgIcon color="action">heroicons-outline:magnifying-glass</ObjectAGISvgIcon>

          <Input
            placeholder="Search eHumans"
            className="flex flex-1"
            disableUnderline
            fullWidth
            value={searchText}
            inputProps={{
              'aria-label': 'Search',
            }}
            onChange={(ev: ChangeEvent<HTMLInputElement>) => onSearchChange(ev.target.value)}
          />
        </Box>
        <Button
          className=""
          variant="contained"
          color="secondary"
          component={NavLinkAdapter}
          to="/apps/contacts/new"
        >
          <ObjectAGISvgIcon size={20}>heroicons-outline:plus</ObjectAGISvgIcon>
          <span className="hidden sm:flex mx-2">Create New eHuman</span>
        </Button>
      </div>
    </div>
  );
}

export default ContactsHeader;