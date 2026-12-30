import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';
import { BaseQueryFn, FetchArgs, FetchBaseQueryError, FetchBaseQueryMeta } from '@reduxjs/toolkit/query';
import { globalHeaders } from '@/utils/apiFetch';
import { getSession } from 'next-auth/react';

const getOrCreateGuestId = () => {
    if (typeof window === 'undefined') return '';
    let guestId = localStorage.getItem('objectagi_guest_id');
    if (!guestId) {
        guestId = 'guest_' + crypto.randomUUID();
        localStorage.setItem('objectagi_guest_id', guestId);
    }
    return guestId;
};

const baseQuery: BaseQueryFn<string | FetchArgs, unknown, FetchBaseQueryError, object, FetchBaseQueryMeta> = async (
    args,
    api,
    extraOptions
) => {
    let token: string | undefined = undefined;
    
    try {
        const session = await getSession() as any;
        if (session?.accessToken && typeof session.accessToken === 'string' && session.accessToken.length > 10) {
            token = session.accessToken;
        }
    } catch (e) {
        // Fallback if session fetch fails for guests
        token = undefined;
    }

    const guestId = getOrCreateGuestId();

    const apiBaseUrl =
        process.env.NEXT_PUBLIC_API_URL?.replace(/\/$/, '') ||
        'https://api.objectagi.com';

    const result = await fetchBaseQuery({
        baseUrl: apiBaseUrl,
        prepareHeaders: (headers) => {

            if (globalHeaders) {
                Object.entries(globalHeaders).forEach(([key, value]) => {
                    if (value) headers.set(key, value);
                });
            }

            // Strictly separate logged-in users from guests
            if (token) {
                headers.set('Authorization', `Bearer ${token}`);
            } else {
                // Ensure no bad/undefined bearer token leaks through
                headers.delete('Authorization');
                if (guestId) {
                    headers.set('X-Guest-Id', guestId);
                }
            }
            
            return headers;
        }
    })(args, api, extraOptions);

    return result;
};

export const apiService = createApi({
    baseQuery,
    endpoints: () => ({}),
    reducerPath: 'apiService'
});

export default apiService;