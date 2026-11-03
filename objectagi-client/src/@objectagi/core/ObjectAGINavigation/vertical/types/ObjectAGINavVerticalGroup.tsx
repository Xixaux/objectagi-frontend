'use client';
import NavLinkAdapter from '@objectagi/core/NavLinkAdapter';
import { alpha, styled } from '@mui/material/styles';
import clsx from 'clsx';
import { useMemo } from 'react';
import { ListItem, ListItemButtonProps, ListItemText } from '@mui/material';
import ObjectAGINavItem, { ObjectAGINavItemComponentProps } from '../../ObjectAGINavItem';

type ListItemButtonComponentProps = ListItemButtonProps & {
    itempadding: number;
};

const Root = styled(ListItem)<ListItemButtonComponentProps>(({ theme, ...props }) => ({
    minHeight: 36,
    width: '100%',
    borderRadius: '8px',
    margin: '28px 0 0 0',
    '&:first-of-type': {
        marginTop: 0
    },
    paddingRight: 16,
    paddingLeft: props.itempadding > 80 ? 80 : props.itempadding,
    paddingTop: 10,
    paddingBottom: 10,
    color: alpha(theme.palette.text.primary, 0.7),
    fontWeight: 500, 
    letterSpacing: '0.025em'
}));

/**
 * ObjectAGINavVerticalGroup is a component used to render a group of navigation items in a vertical layout.
 */
function ObjectAGINavVerticalGroup(props: ObjectAGINavItemComponentProps) {
    const { item, nestedLevel = 0, onItemClick, checkPermission } = props;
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
            <>
                <Root
                    component={component}
                    itempadding={itempadding}
                    className={clsx('objectagi-list-subheader flex items-center py-2.5', !item.url ? 'cursor-default' : '')}
                    onClick={() => onItemClick && onItemClick(item)}
                    sx={item.sx}
                    {...itemProps}
                >
                    <ListItemText
                        className="objectagi-list-subheader-text"
                        sx={{ margin: 0 }}
                        /* * Raw CSS Object Injection:
                         * Bypasses the theme engine completely to eliminate light/dark inversion conflicts.
                         */
                        primaryTypographyProps={{
                            style: {
                                fontSize: '12px',
                                color: '#000000',
                                fontWeight: 500,
                                textTransform: 'uppercase',
                                letterSpacing: '.05em',
                                lineHeight: '20px',
                                WebkitFontSmoothing: 'antialiased',
                                MozOsxFontSmoothing: 'grayscale',
                                textRendering: 'optimizeLegibility'
                            }
                        }}
                        secondaryTypographyProps={{
                            style: {
                                fontSize: '12px',
                                color: '#000000',
                                opacity: 0.7,
                                letterSpacing: '.06px',
                                fontWeight: 500,
                                lineHeight: '1.5',
                                WebkitFontSmoothing: 'antialiased',
                                MozOsxFontSmoothing: 'grayscale',
                                textRendering: 'optimizeLegibility'
                            }
                        }}
                        primary={item.title}
                        secondary={item.subtitle}
                    />
                </Root>
                {item.children && (
                    <>
                        {item.children.map((_item) => (
                            <ObjectAGINavItem
                                key={_item.id}
                                type={`vertical-${_item.type}`}
                                item={_item}
                                nestedLevel={nestedLevel}
                                onItemClick={onItemClick}
                                checkPermission={checkPermission}
                            />
                        ))}
                    </>
                )}
            </>
        ),
        [checkPermission, component, item, itemProps, itempadding, nestedLevel, onItemClick]
    );

    if (checkPermission && !item?.hasPermission) {
        return null;
    }

    return memoizedContent;
}

const NavVerticalGroup = ObjectAGINavVerticalGroup;

export default NavVerticalGroup;