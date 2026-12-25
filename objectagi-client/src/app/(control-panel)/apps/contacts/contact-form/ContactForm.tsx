// File: ContactForm.tsx
'use client';

import Button from '@mui/material/Button';
import Link from '@objectagi/core/Link';
import { useParams } from 'next/navigation';
import { useCallback, useEffect, useState } from 'react';
import ObjectAGILoading from '@objectagi/core/ObjectAGILoading';
import _ from 'lodash';
import { Controller, useForm } from 'react-hook-form';
import Box from '@mui/system/Box';
import ObjectAGISvgIcon from '@objectagi/core/ObjectAGISvgIcon';
import Avatar from '@mui/material/Avatar';
import TextField from '@mui/material/TextField';
import InputAdornment from '@mui/material/InputAdornment';
import IconButton from '@mui/material/IconButton';
import Autocomplete from '@mui/material/Autocomplete';
import Checkbox from '@mui/material/Checkbox';
import { z } from 'zod';
import { zodResolver } from '@hookform/resolvers/zod';
import { showMessage } from '@objectagi/core/ObjectAGIMessage/objectagiMessageSlice';
import { useAppDispatch } from 'src/store/hooks';
import useNavigate from '@objectagi/hooks/useNavigate';
import useUser from '@auth/useUser';
import { Contact, Tag, fetchTags } from '../ContactsApi';

type FormType = {
    avatar?: string;
    background?: string;
    name: string;
    notes?: string;
    tags?: string[];
};

const schema = z.object({
    avatar: z.string().optional(),
    background: z.string().optional(),
    name: z.string().min(1, { message: 'AI Name is required' }),
    notes: z.string().optional(),
    tags: z.array(z.string()).optional(),
});

type ContactFormProps = {
    isNew?: boolean;
};

function ContactForm(props: ContactFormProps) {
    const { isNew = true } = props;
    const navigate = useNavigate();
    const dispatch = useAppDispatch();
    const routeParams = useParams<{ contactId: string }>();
    const { contactId } = routeParams;

    const { data: user } = useUser();

    const [contact, setContact] = useState<Contact | null>(null);
    const [tags, setTags] = useState<Tag[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    const { control, watch, reset, handleSubmit, formState } = useForm<FormType>({
        mode: 'all',
        resolver: zodResolver(schema),
        defaultValues: {
            avatar: '',
            background: '',
            name: '',
            notes: '',
            tags: [],
        },
    });

    const { isValid, dirtyFields, errors } = formState;

    useEffect(() => {
        async function loadData() {
            try {
                const tagsData = await fetchTags();
                setTags(tagsData);

                if (!isNew && contactId && contactId !== 'new') {
                    const res = await fetch(`/api/MessengerContacts/${contactId}`);
                    if (!res.ok) {
                        throw new Error(`Failed to fetch contact metadata status: ${res.status}`);
                    }
                    const contactData: Contact = await res.json();
                    
                    setContact(contactData);
                    reset({
                        avatar: contactData.avatar || '',
                        background: contactData.background || '',
                        name: contactData.name || '',
                        notes: contactData.notes || '',
                        tags: contactData.contactTags?.$values?.map((ct) => ct.tagId) || [],
                    });
                } else {
                    reset({
                        avatar: '',
                        background: '',
                        name: '',
                        notes: '',
                        tags: [],
                    });
                }
                setLoading(false);
            } catch (err: any) {
                setError('Failed to load data: ' + err.message);
                setLoading(false);
            }
        }
        loadData();
    }, [contactId, isNew, reset]);

    const onSubmit = useCallback(
        async (data: FormType) => {
            try {
                const payload = {
                    id: isNew ? crypto.randomUUID() : contactId,
                    userId: user?.id || null,
                    status: 'online',
                    about: data.notes || '',
                    avatar: data.avatar || '',
                    background: data.background || '',
                    name: data.name || '',
                    emails: [],
                    phoneNumbers: [],
                    title: '',
                    company: '',
                    birthday: '',
                    address: '',
                    notes: data.notes || '',
                    contactTags: data.tags?.map((tagId) => ({
                        contactId: isNew ? crypto.randomUUID() : contactId,
                        tagId,
                    })) || [],
                };

                const method = isNew ? 'POST' : 'PUT';
                const url = isNew
                    ? '/api/MessengerContacts'
                    : `/api/MessengerContacts/${contactId}`;

                const response = await fetch(url, {
                    method,
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(payload),
                });

                if (!response.ok) {
                    const errorText = await response.text();
                    throw new Error(`HTTP error! Status: ${response.status}, Body: ${errorText}`);
                }

                navigate('/apps/contacts');
            } catch (err: any) {
                console.error('Submit error:', err);
                dispatch(showMessage({ message: `Failed to ${isNew ? 'create' : 'update'} eHuman: ${err.message}` }));
            }
        },
        [contactId, isNew, navigate, dispatch, user?.id]
    );

    const handleRemoveContact = async () => {
        if (!contactId || contactId === 'new') return;
        try {
            const response = await fetch(`/api/MessengerContacts/${contactId}`, {
                method: 'DELETE',
                headers: { 'Content-Type': 'application/json' },
            });
            if (!response.ok) {
                throw new Error(`HTTP error! Status: ${response.status}`);
            }
            navigate('/apps/contacts');
        } catch (err: any) {
            dispatch(showMessage({ message: 'Failed to delete eHuman: ' + err.message }));
        }
    };

    const background = watch('background');
    const name = watch('name');

    if (loading) {
        return <ObjectAGILoading className="min-h-screen" />;
    }

    if (error && !isNew) {
        setTimeout(() => {
            navigate('/apps/contacts');
            dispatch(showMessage({ message: 'NOT FOUND' }));
        }, 0);
        return null;
    }

    return (
        <div className="flex flex-col min-h-full">
            {/* Cover / Background banner */}
            <Box
                className="relative w-full h-44 sm:h-56"
                sx={{ backgroundColor: 'background.default' }}
            >
                {background && (
                    <img className="absolute inset-0 object-cover w-full h-full" src={background} alt="user background" />
                )}
            </Box>

            {/* MAIN CONTENT CONTAINER */}
            <div className="relative flex flex-col flex-auto px-6 sm:px-12 max-w-4xl w-full mx-auto pb-12">
                {/* Avatar Section */}
                <div className="flex items-end -mt-20 mb-6">
                    <Controller
                        control={control}
                        name="avatar"
                        render={({ field: { onChange, value } }) => (
                            <Box
                                sx={{ borderWidth: 4, borderStyle: 'solid', borderColor: 'background.paper' }}
                                className="relative flex items-center justify-center w-32 h-32 rounded-full overflow-hidden shadow-md"
                            >
                                <div className="absolute inset-0 bg-black/50 z-10" />
                                <div className="absolute inset-0 flex items-center justify-center z-20">
                                    <div>
                                        <label htmlFor="button-avatar" className="flex p-2 cursor-pointer">
                                            <input
                                                accept="image/*"
                                                className="hidden"
                                                id="button-avatar"
                                                type="file"
                                                onChange={async (e) => {
                                                    function readFileAsync() {
                                                        return new Promise((resolve, reject) => {
                                                            const file = e?.target?.files?.[0];
                                                            if (!file) return;
                                                            const reader = new FileReader();
                                                            reader.onload = () => {
                                                                if (typeof reader.result === 'string') {
                                                                    resolve(`data:${file.type};base64,${btoa(reader.result)}`);
                                                                } else {
                                                                    reject(new Error('File reading did not result in a string.'));
                                                                }
                                                            };
                                                            reader.onerror = reject;
                                                            reader.readAsBinaryString(file);
                                                        });
                                                    }
                                                    const newImage = await readFileAsync();
                                                    onChange(newImage);
                                                }}
                                            />
                                            <ObjectAGISvgIcon className="text-white">heroicons-outline:camera</ObjectAGISvgIcon>
                                        </label>
                                    </div>
                                    <div>
                                        <IconButton
                                            onClick={() => {
                                                onChange('');
                                            }}
                                        >
                                            <ObjectAGISvgIcon className="text-white">heroicons-solid:trash</ObjectAGISvgIcon>
                                        </IconButton>
                                    </div>
                                </div>
                                <Avatar
                                    sx={{ backgroundColor: 'background.default', color: 'text.secondary' }}
                                    className="object-cover w-full h-full text-16 font-bold"
                                    src={value}
                                    alt={name}
                                >
                                    {name?.charAt(0)}
                                </Avatar>
                            </Box>
                        )}
                    />
                </div>

                {/* Form Fields with clean wrapper spacing */}
                <div className="flex flex-col">
                    {/* AI Name field */}
                    <div className="mb-6">
                        <Controller
                            control={control}
                            name="name"
                            render={({ field }) => (
                                <TextField
                                    {...field}
                                    label="AI Name"
                                    placeholder="Enter AI name"
                                    id="name"
                                    error={!!errors.name}
                                    helperText={errors?.name?.message}
                                    variant="outlined"
                                    required
                                    fullWidth
                                    InputProps={{
                                        startAdornment: (
                                            <InputAdornment position="start">
                                                <ObjectAGISvgIcon size={20}>heroicons-solid:user-circle</ObjectAGISvgIcon>
                                            </InputAdornment>
                                        ),
                                    }}
                                />
                            )}
                        />
                    </div>

                    {/* Tags field */}
                    <div className="mb-6">
                        <Controller
                            control={control}
                            name="tags"
                            render={({ field: { onChange, value } }) => (
                                <Autocomplete
                                    multiple
                                    id="tags"
                                    options={tags}
                                    disableCloseOnSelect
                                    getOptionLabel={(option) => option.title}
                                    renderOption={(props, option, { selected }) => (
                                        <li {...props}>
                                            <Checkbox style={{ marginRight: 8 }} checked={selected} />
                                            {option.title}
                                        </li>
                                    )}
                                    value={value ? value.map((id) => tags.find((t) => t.id === id) || { id, title: '' }) : []}
                                    onChange={(_event, newValue) => {
                                        onChange(newValue.map((item) => item.id));
                                    }}
                                    fullWidth
                                    renderInput={(params) => (
                                        <TextField {...params} label="Tags" placeholder="Select tags" />
                                    )}
                                />
                            )}
                        />
                    </div>

                    {/* Notes field */}
                    <div>
                        <Controller
                            control={control}
                            name="notes"
                            render={({ field }) => (
                                <TextField
                                    {...field}
                                    label="Notes"
                                    placeholder="Add notes..."
                                    id="notes"
                                    error={!!errors.notes}
                                    helperText={errors?.notes?.message}
                                    variant="outlined"
                                    fullWidth
                                    multiline
                                    minRows={5}
                                    maxRows={10}
                                    InputProps={{
                                        startAdornment: (
                                            <InputAdornment className="mt-4 self-start" position="start">
                                                <ObjectAGISvgIcon size={20}>heroicons-solid:bars-3-bottom-left</ObjectAGISvgIcon>
                                            </InputAdornment>
                                        ),
                                    }}
                                />
                            )}
                        />
                    </div>
                </div>
            </div>

            {/* Bottom Action Footer */}
            <Box className="flex items-center mt-auto py-4 px-6 sm:px-12 border-t" sx={{ backgroundColor: 'background.default' }}>
                {!isNew && (
                    <Button color="error" onClick={handleRemoveContact}>
                        Delete
                    </Button>
                )}
                <Button component={Link} className="ml-auto" to="/apps/contacts">
                    Cancel
                </Button>
                <Button
                    className="ml-3"
                    variant="contained"
                    color="secondary"
                    disabled={_.isEmpty(dirtyFields) || !isValid}
                    onClick={handleSubmit(onSubmit)}
                >
                    Create eHuman
                </Button>
            </Box>
        </div>
    );
}

export default ContactForm;