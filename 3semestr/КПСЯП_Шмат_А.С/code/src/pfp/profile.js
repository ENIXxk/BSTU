import React, { useContext, useEffect } from 'react';
import { UserContext } from '../UserContext';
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

const ProfileContainer = styled.div`
  max-width: 500px;
  margin: 40px auto;
  padding: 20px;
  background-color: var(--background-color);
  border-radius: 5px;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);

  h1 {
    color: var(--primary-color);
    margin-bottom: 20px;
  }

  h2 {
    margin-top: 30px;
    margin-bottom: 10px;
  }

  p {
    margin-bottom: 15px;
  }

  ul {
    list-style-type: none;
    padding-left: 0;
  }

  li {
    margin-bottom: 5px;
    padding-left: 20px;
    position: relative;
  }

  li::before {
    content: '';
    position: absolute;
    left: 0;
    top: 50%;
    transform: translateY(-50%);
    width: 5px;
    height: 5px;
    background-color: var(--primary-color);
    border-radius: 50%;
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

const Profile = () => {
  const { userProfile } = useContext(UserContext);
  const { isDarkTheme } = useContext(ThemeContext); // Access the theme context

  useEffect(() => {
    document.documentElement.setAttribute('data-theme', isDarkTheme ? 'dark' : 'light');
  }, [isDarkTheme]);

  return (
    <>
      <GlobalStyle />
      <ProfileContainer>
        <h1>Информация о профиле</h1>
        <p>Имя: {userProfile.name}</p>
        <p>Электронная почта: {userProfile.email}</p>
        <p>Описание: {userProfile.bio}</p>
        <h2>Мои игры</h2>
        <ul>
          <li>Snake</li>
          <li>Game 2</li>
          <li>Game 3</li>
        </ul>
        <div style={{ display: 'flex', gap: '10px', marginTop: '20px' }}>
          <BackButton to={'/'}>Назад на главную</BackButton>
          <BackButton to={'/edit-profile'}>Редактировать профиль</BackButton>
        </div>
      </ProfileContainer>
    </>
  );
};

export default Profile;