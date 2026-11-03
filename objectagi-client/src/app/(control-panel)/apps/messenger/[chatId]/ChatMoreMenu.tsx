import { useContext, useState } from 'react';
import Link from 'next/link';
import IconButton from '@mui/material/IconButton';
import Menu from '@mui/material/Menu';
import MenuItem from '@mui/material/MenuItem';
import Divider from '@mui/material/Divider'; // Imported Divider for the horizontal line
import ObjectAGISvgIcon from '@objectagi/core/ObjectAGISvgIcon';
import MessengerAppContext from '@/app/(control-panel)/apps/messenger/contexts/MessengerAppContext';

type MainSidebarMoreMenuProps = {
    className?: string;
};

/**
 * The main sidebar more menu.
 */
function MainSidebarMoreMenu(props: MainSidebarMoreMenuProps) {
    const { setContactSidebarOpen } = useContext(MessengerAppContext);

    const { className } = props;

    const [moreMenuEl, setMoreMenuEl] = useState<HTMLElement | null>(null);

    function handleMoreMenuClick(event: React.MouseEvent<HTMLElement>) {
        setMoreMenuEl(event.currentTarget);
    }

    function handleMoreMenuClose() {
        setMoreMenuEl(null);
    }

    return (
        <div className={className}>
            <IconButton
                aria-haspopup="true"
                onClick={handleMoreMenuClick}
            >
                <ObjectAGISvgIcon>heroicons-outline:ellipsis-vertical</ObjectAGISvgIcon>
            </IconButton>
            <Menu
                id="chats-more-menu"
                anchorEl={moreMenuEl}
                open={Boolean(moreMenuEl)}
                onClose={handleMoreMenuClose}
            >
                <MenuItem
                    component={Link}
                    href="/dashboards/environment"
                    onClick={handleMoreMenuClose}
                >
                    Environment
                </MenuItem>

                <MenuItem
                    component={Link}
                    href="/apps/settings/account"
                    onClick={handleMoreMenuClose}
                >
                    My Account
                </MenuItem>

                <Divider />

                <MenuItem
                    onClick={() => {
                        // TODO: Implement Archive Chat action
                        handleMoreMenuClose();
                    }}
                >
                    Archive Chat
                </MenuItem>
            </Menu>
        </div>
    );
}

export default MainSidebarMoreMenu;