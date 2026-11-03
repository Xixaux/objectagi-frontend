'use client';
import NavLinkAdapter from '@objectagi/core/NavLinkAdapter';
import { styled } from '@mui/material/styles';
import ListItemText from '@mui/material/ListItemText';
import clsx from 'clsx';
import { useMemo } from 'react';
import { ListItemButton, ListItemButtonProps } from '@mui/material';
import ObjectAGINavBadge from '../../ObjectAGINavBadge';
import ObjectAGISvgIcon from '../../../ObjectAGISvgIcon';
import { ObjectAGINavItemComponentProps } from '../../ObjectAGINavItem';

type ListItemButtonStyleProps = ListItemButtonProps & {
  itempadding: number;
};

const Root = styled(ListItemButton)<ListItemButtonStyleProps>(({ itempadding }) => ({
  minHeight: 32,
  width: '100%',
  borderRadius: '8px',
  margin: '0 0 2px 0',
  paddingRight: 16,
  paddingLeft: itempadding > 80 ? 80 : itempadding,
  paddingTop: 4,
  paddingBottom: 4,
  color: '#000000',
  display: 'flex',
  gap: '12px',
  fontSize: '14px',
  fontWeight: 500,
  '& .objectagi-list-item-text-primary': {
    color: '#000000',
  },
  '& .objectagi-list-item-text-secondary': {
    color: '#555555',
  },
}));

function ObjectAGINavVerticalItem(props: ObjectAGINavItemComponentProps) {
  const { item, nestedLevel = 0, onItemClick, checkPermission } = props;
  const itempadding = nestedLevel > 0 ? 38 + nestedLevel * 16 : 16;
  const component = item.url ? NavLinkAdapter : 'li';

  const itemProps = useMemo(
    () => ({
      ...(component !== 'li' && {
        disabled: item.disabled,
        to: item.url || '',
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
        component={component}
        className={clsx('objectagi-list-item', item.active && 'active')}
        onClick={() => onItemClick?.(item)}
        itempadding={itempadding}
        sx={item.sx}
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

        {item.badge && <ObjectAGINavBadge badge={item.badge} />}
      </Root>
    ),
    [component, item, itemProps, itempadding, onItemClick]
  );

  if (checkPermission && !item?.hasPermission) {
    return null;
  }

  return memoizedContent;
}

export default ObjectAGINavVerticalItem;