// File: ContactsSidebarContent.tsx
'use client';

import Typography from '@mui/material/Typography';
import { Tag } from './ContactsApi';

type ContactsSidebarContentProps = {
    tags: Tag[];
    children?: React.ReactNode;
};

function ContactsSidebarContent(props: ContactsSidebarContentProps) {
    const { tags, children } = props;

    console.log('Sidebar content:', { tags });

    return (
        <div className="p-4">
            <Typography variant="h6">Contact Details</Typography>
            {children}
            
            <Typography variant="subtitle1" className="mt-4">
                Tags
            </Typography>
            {tags.length === 0 ? (
                <Typography color="text.secondary">No tags available</Typography>
            ) : (
                tags.map((tag) => (
                    <Typography key={tag.id}>{tag.title}</Typography>
                ))
            )}
        </div>
    );
}

export default ContactsSidebarContent;