import React, { useContext, useEffect } from 'react';
import styled, { createGlobalStyle, ThemeProvider } from 'styled-components';
import { Link } from 'react-router-dom';
import { ThemeContext } from '../ThemeContext'; 

const GlobalStyle = createGlobalStyle`
  :root {
    --primary-color: #34C759; /* Основной цвет */
    --secondary-color: #ecf0f1; /* Вторичный цвет */
    --text-color: #333; /* Цвет текста */
    --border-color: #bdc3c7; /* Цвет границы */
    --background-color: #ffffff; /* Цвет фона для светлой темы */
  }

  [data-theme='dark'] {
    --primary-color: #34C759; /* Основной цвет */
    --secondary-color: #1a1a1a; /* Вторичный цвет для темной темы */
    --text-color: #ffffff; /* Цвет текста для темной темы */
    --border-color: #404040; /* Цвет границы для темной темы */
    --background-color: #2d2d2d; /* Цвет фона для темной темы */
  }

  body {
    font-family: Arial, sans-serif;
    line-height: 1.6;
    margin: 0;
    background-color: var(--background-color);
    color: var(--text-color);
  }
`;

const Container = styled.div`
  max-width: 450px;
  margin: 40px auto;
  padding: 25px;
  background-color: var(--background-color);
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
    display: flex;
    align-items: center;
    margin-bottom: 15px;
    cursor: pointer;
    color: var(--text-color); /* Updated for dark mode */
  }

  input[type="checkbox"] {
    appearance: none;
    width: 18px;
    height: 18px;
    background-color: white;
    border: 2px solid var(--border-color);
    border-radius: 3px;
    transition: background-color 0.3s ease, border-color 0.3s ease;
    margin-right: 10px;
  }

  input[type="checkbox"]:checked {
    background-color: var(--primary-color);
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
    background-color: var(--primary-color); /* Измените на нужный цвет при наведении */
  }

  @media (max-width: 600px) {
    margin: 20px;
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
  
  &:hover {
    background-color: var(--primary-color);
    color: white;
  }
`;

const PrivacySettings = () => {
  const { isDarkTheme } = useContext(ThemeContext); // Access the theme context

  useEffect(() => {
    document.documentElement.setAttribute('data-theme', isDarkTheme ? 'dark' : 'light');
  }, [isDarkTheme]);

  return (
    <>
      <GlobalStyle />
      <Container>
        <h1>Настройки конфиденциальности</h1>
        <form>
          <div>
            <label>
              <input type="checkbox" />
              Сделать профиль публичным
            </label>
          </div>
          <div>
            <label>
              <input type="checkbox" />
              Разрешить сообщения от незнакомцев
            </label>
          </div>
          <button type="submit">Сохранить настройки</button>
        </form>
        <div style={{ marginTop: '20px' }}>
          <BackButton to={'/'}>Назад на главную</BackButton>
        </div>
      </Container>
    </>
  );
};

export default PrivacySettings;