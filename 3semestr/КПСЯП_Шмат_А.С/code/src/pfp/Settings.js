import React, { useContext, useEffect, useState } from 'react';
import styled, { createGlobalStyle, ThemeProvider } from 'styled-components';
import { Link } from 'react-router-dom';
import { ThemeContext } from '../ThemeContext';

const lightTheme = {
  primaryColor: '#34C759',
  backgroundColor: '#ecf0f1',
  containerBg: 'white',
  textColor: '#333',
  borderColor: '#bdc3c7',
};

const darkTheme = {
  primaryColor: '#34C759',
  backgroundColor: '#1a1a1a',
  containerBg: '#2d2d2d',
  textColor: '#ffffff',
  borderColor: '#404040',
};

const GlobalStyle = createGlobalStyle`
  :root {
    --primary-color: ${props => props.theme.primaryColor};
    --secondary-color: ${props => props.theme.backgroundColor};
    --text-color: ${props => props.theme.textColor};
    --border-color: ${props => props.theme.borderColor};
  }

  body {
    font-family: Arial, sans-serif;
    line-height: 1.6;
    margin: 0;
    background-color: ${props => props.theme.backgroundColor};
    color: ${props => props.theme.textColor};
  }
`;

const Container = styled.div`
  max-width: 450px;
  margin: 40px auto;
  padding: 25px;
  background-color: ${props => props.theme.containerBg};
  border-radius: 5px;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);

  h1 {
    color: var(--primary-color);
    margin-bottom: 25px;
  }

  form {
    display: flex;
    flex-direction: column;
  }

  label {
    margin-bottom: 5px;
    font-weight: bold;
    color: ${props => props.theme.textColor};
  }

  select {
    width: 100%;
    padding: 10px;
    margin-bottom: 20px;
    border: 1px solid var(--border-color);
    border-radius: 3px;
    transition: border-color 0.3s ease;
    background-color: ${props => props.theme.containerBg};
    color: ${props => props.theme.textColor};
  }

  select:focus {
    outline: none;
    border-color: var(--primary-color);
  }

  button[type="submit"] {
    background-color: var(--primary-color);
    color: white;
    padding: 10px 20px;
    border: none;
    border-radius: 3px;
    cursor: pointer;
    transition: background-color 0.3s ease;
    margin-top: 20px;
  }

  button[type="submit"]:hover {
    opacity: 0.9;
  }
`;

const BackButton = styled(Link)`
  background-color: transparent;
  color: var(--primary-color);
  border: 2px solid var(--primary-color);
  padding: 10px 20px;
  border-radius: 3px;
  cursor: pointer;
  margin-top: 20px !important;
  transition: background-color 0.3s ease, color 0.3s ease;
  text-decoration: none;
  display: inline-block;

  &:hover {
    background-color: var(--primary-color);
    color: ${props => props.theme.containerBg};
  }
`;

const Settings = () => {
  const { isDarkTheme, setIsDarkTheme } = useContext(ThemeContext);
  const [tempSettings, setTempSettings] = useState({
    theme: isDarkTheme ? 'dark' : 'light',
    notifications: 'Включены'
  });

  useEffect(() => {
    document.documentElement.setAttribute('data-theme', isDarkTheme ? 'dark' : 'light');
  }, [isDarkTheme]);

  const handleThemeChange = (e) => {
    setTempSettings(prev => ({ ...prev, theme: e.target.value }));
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    setIsDarkTheme(tempSettings.theme === 'dark');
    localStorage.setItem('userSettings', JSON.stringify(tempSettings));
  };

  return (
    <ThemeProvider theme={isDarkTheme ? darkTheme : lightTheme}>
      <GlobalStyle />
      <Container>
        <h1>Настройки</h1>
        <form onSubmit={handleSubmit}>
          <div>
            <label>Выбор темы:</label>
            <select 
              value={tempSettings.theme}
              onChange={handleThemeChange}
            >
              <option value="light">Светлая</option>
              <option value="dark">Темная</option>
            </select>
          </div>
          <div>
            <label>Уведомления:</label>
            <select 
              value={tempSettings.notifications}
              onChange={(e) => setTempSettings(prev => ({ ...prev, notifications: e.target.value }))}
            >
              <option value="enabled">Включены</option>
              <option value="disabled">Выключены</option>
            </select>
          </div>
          <button type="submit">Сохранить настройки</button>
        </form>
        <div style={{ marginTop: '20px' }}>
          <BackButton to={'/'}>Назад на главную</BackButton>
        </div>
      </Container>
    </ThemeProvider>
  );
};

export default Settings;