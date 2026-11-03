'use client';
import NavLinkAdapter from '@objectagi/core/NavLinkAdapter';
import { styled } from '@mui/material/styles';
import Collapse from '@mui/material/Collapse';
import IconButton from '@mui/material/IconButton';
import ListItemText from '@mui/material/ListItemText';
import List, { ListProps } from '@mui/material/List';
import clsx from 'clsx';
import { useMemo, useState } from 'react';
import { ListItemButton } from '@mui/material';
import usePathname from '@objectagi/hooks/usePathname';
import ObjectAGINavBadge from '../../ObjectAGINavBadge';
import ObjectAGINavItem, { ObjectAGINavItemComponentProps } from '../../ObjectAGINavItem';
import ObjectAGISvgIcon from '../../../ObjectAGISvgIcon';
import { ObjectAGINavItemType } from '../../types/ObjectAGINavItemType';
import isUrlInChildren from '../../isUrlInChildren'; 

type ListComponentProps = ListProps & {
    itempadding: number;
};

const Root = styled(List)<ListComponentProps>(({ itempadding }) => ({
    padding: 0,
    '& > .objectagi-list-item': {
        minHeight: 32,
        width: '100%',
        borderRadius: '8px',
        margin: '0 0 2px 0',
        paddingRight: 16,
        paddingLeft: itempadding > 80 ? 80 : itempadding,
        paddingTop: 4,
        paddingBottom: 4,
        display: 'flex',
        gap: '12px',
        fontSize: '14px',
        fontWeight: 500,
    }
}));

function needsToBeOpened(pathname: string, item: ObjectAGINavItemType) {
    return pathname && isUrlInChildren(item, pathname);
}

function ObjectAGINavVerticalCollapse(props: ObjectAGINavItemComponentProps) {
    const pathname = usePathname();
    const { item, nestedLevel = 0, onItemClick, checkPermission } = props;
    const [open, setOpen] = useState(() => needsToBeOpened(pathname, item));
    const itempadding = nestedLevel > 0 ? 38 + nestedLevel * 16 : 16;
    const component = item.url ? NavLinkAdapter : 'li';

    const itemProps = useMemo(
        () => ({
            ...(component !== 'li' && {
                disabled: item.disabled,
                to: item.url,
                end: item.end,
                role: 'button',
                exact: item?.exact
            })
        }),
        [item, component]
    );

    const memoizedContent = useMemo(
        () => (
            <Root
                className={clsx(open && 'open')}
                itempadding={itempadding}
                sx={item.sx}
            >
                <ListItemButton
                    component={component}
                    className="objectagi-list-item"
                    onClick={() => setOpen(!open)}
                    {...itemProps}
                >
                    {item.icon && (
                        <ObjectAGISvgIcon
                            className={clsx('objectagi-list-item-icon shrink-0', item.iconClass)}
                        >
                            {item.icon}
                        </ObjectAGISvgIcon>
                    )}

                    <ListItemText
                        className="objectagi-list-item-text"
                        primary={item.title}
                        secondary={item.subtitle}
                        primaryTypographyProps={{ fontSize: '14px', fontWeight: 500 }}
                        secondaryTypographyProps={{ fontSize: '12px' }}
                    />

                    {item.badge && (
                        <ObjectAGINavBadge
                            className="mx-1"
                            badge={item.badge}
                        />
                    )}

                    <IconButton
                        disableRipple
                        className="-mx-3 h-5 w-5 p-0 hover:bg-transparent focus:bg-transparent arrow-icon-container"
                        onClick={(ev) => {
                            ev.preventDefault();
                            ev.stopPropagation();
                            setOpen(!open);
                        }}
                    >
                        <ObjectAGISvgIcon size={13} className="arrow-icon">
                            {open ? 'heroicons-solid:chevron-down' : 'heroicons-solid:chevron-right'}
                        </ObjectAGISvgIcon>
                    </IconButton>
                </ListItemButton>

                {item.children && (
                    <Collapse in={open} className="collapse-children">
                        {item.children.map((_item) => (
                            <ObjectAGINavItem
                                key={_item.id}
                                type={`vertical-${_item.type}`}
                                item={_item}
                                nestedLevel={nestedLevel + 1}
                                onItemClick={onItemClick}
                                checkPermission={checkPermission}
                            />
                        ))}
                    </Collapse>
                )}
            </Root>
        ),
        [component, item, itemProps, itempadding, nestedLevel, onItemClick, checkPermission, open]
    );

    if (checkPermission && !item?.hasPermission) {
        return null;
    }

    return memoizedContent;
}

export default ObjectAGINavVerticalCollapse;