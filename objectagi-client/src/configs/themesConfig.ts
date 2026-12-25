import { ObjectAGIThemesType } from '@objectagi/core/ObjectAGISettings/ObjectAGISettings';

/**
 * The lightPaletteText object defines the text color palette for the light theme.
 */
export const lightPaletteText = {
  primary: 'rgb(17, 24, 39)',
  secondary: 'rgb(107, 114, 128)',
  disabled: 'rgb(149, 156, 169)',
};

/**
 * The darkPaletteText object defines the text color palette for the dark theme.
 */
export const darkPaletteText = {
  primary: 'rgb(255,255,255)',
  secondary: 'rgb(148, 163, 184)',
  disabled: 'rgb(156, 163, 175)',
};

const defaultLightTheme = {
  palette: {
    mode: 'light' as const,
    divider: 'rgba(214,214,214,0.7)',
    text: {
      primary: '#000000',
      secondary: '#5F6368',
    },
    common: {
      black: '#000000',
      white: '#FFFFFF',
    },
    primary: {
      light: '#536D89',
      main: '#111111',
      dark: '#00418A',
      contrastText: '#FFFFFF',
    },
    secondary: {
      light: '#6BC9F7',
      main: '#00A4EF',
      dark: '#0078D7',
      contrastText: '#FFFFFF',
    },
    background: {
      paper: '#FFFFFF',
      default: '#FAFAFA',
    },
    error: {
      light: '#FFCDD2',
      main: '#D32F2F',
      dark: '#B71C1C',
      contrastText: '#FFFFFF',
    },
  },
};

const defaultDarkTheme = {
  palette: {
    mode: 'dark' as const,
    divider: 'rgba(79,79,79,0.5)',
    text: {
      primary: '#1f1f1f',
      secondary: '#3A3A3A',
    },
    common: {
      black: '#000000',
      white: '#FFFFFF',
    },
    primary: {
      light: '#536D89',
      main: '#111111',
      dark: '#00418A',
      contrastText: '#FFFFFF',
    },
    secondary: {
      light: '#6BC9F7',
      main: '#00A4EF',
      dark: '#0078D7',
      contrastText: '#FFFFFF',
    },
    background: {
      paper: '#1E1E1E',
      default: '#111111',
    },
    error: {
      light: '#FFCDD2',
      main: '#D32F2F',
      dark: '#B71C1C',
      contrastText: '#FFFFFF',
    },
  },
};

/**
 * The themesConfig object is a configuration object for the color themes of the ObjectAGI application.
 */
export const themesConfig: ObjectAGIThemesType = {
  default: defaultLightTheme,
  defaultDark: defaultDarkTheme,
  
  // Aliased safely to prevent undefined property crashes in the settings UI
  slateCrimsonDark: defaultDarkTheme,
  indigoCoral: defaultLightTheme,
  indigoCoralDark: defaultDarkTheme,
  coolGreyPink: defaultLightTheme,
  coolGreyPinkDark: defaultDarkTheme,
  legacy: defaultLightTheme,
  light1: defaultLightTheme,
  light2: defaultLightTheme,
  light3: defaultLightTheme,
  light4: defaultLightTheme,
  light5: defaultLightTheme,
  dark1: defaultDarkTheme,
  dark2: defaultDarkTheme,
  dark3: defaultDarkTheme,
  dark4: defaultDarkTheme,
  dark5: defaultDarkTheme,
  dark6: defaultDarkTheme,
  dark7: defaultDarkTheme,
  greyDark: defaultDarkTheme,
};

export default themesConfig;