import { createGlobalStyle } from 'styled-components';

export const GlobalStyles = createGlobalStyle`
  :root {
    --primary-color: ${props => props.theme.primaryColor};
    --secondary-color: ${props => props.theme.secondaryColor};
    --accent-color: ${props => props.theme.accentColor};
    --background-color: ${props => props.theme.backgroundColor};
    --text-color: ${props => props.theme.textColor};
  }

  html, body {
    background-color: var(--background-color);
    color: var(--text-color);
    font-family: 'Inter', sans-serif;
    line-height: 1.6;
  }
`;
