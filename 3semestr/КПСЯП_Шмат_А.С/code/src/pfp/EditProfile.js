import styled, { createGlobalStyle } from 'styled-components';
import { Link } from 'react-router-dom';
import React, { useContext, useState, useEffect } from 'react';
import { UserContext } from '../UserContext';
import { useNavigate } from 'react-router-dom';
import { ThemeContext } from '../ThemeContext'; 

const GlobalStyle = createGlobalStyle`
  :root {
    --primary-color: #34C759;
    --secondary-color: #ecf0f1; 
    --text-color: #333; 
    --border-color: #bdc3c7; 
    --background-color: #ffffff; 
  }

  [data-theme='dark'] {
    --primary-color: #34C759;
    --secondary-color: #1a1a1a; 
    --text-color: #34C759;
    --border-color: #404040; 
    --background-color: #2d2d2d; 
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
  max-width: 400px;
  margin: 40px auto;
  padding: 20px;
  background-color: var(--background-color);
  border-radius: 5px;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);

  h1 {
    color: var(--primary-color);
    margin-bottom: 20px;
  }

  form {
    display: flex;
    flex-direction: column;
  }

  label {
    margin-bottom: 5px;
    font-weight: bold;
    color: var(--text-color);
  }

  input, textarea {
    width: 100%;
    padding: 10px;
    margin-bottom: 15px;
    border: 1px solid var(--border-color);
    border-radius: 3px;
    background-color: white; 
    color: var(--text-color); 
    transition: border-color 0.3s ease;
  }

  input:focus, textarea:focus {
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
    transition: background-color 0.3s ease, color 0.3s ease; 
  }
  
  button[type="submit"]:hover {
    background-color: var(--primary-color); 
    color: black; 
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

const EditProfile = () => {
  const { userProfile, setUserProfile } = useContext(UserContext);
  const navigate = useNavigate();
  const [formData, setFormData] = useState({
    name: userProfile.name,
    email: userProfile.email,
    bio: userProfile.bio
  });
  const { isDarkTheme } = useContext(ThemeContext); 

  useEffect(() => {
    document.documentElement.setAttribute('data-theme', isDarkTheme ? 'dark' : 'light');
  }, [isDarkTheme]);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: value
    }));
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    setUserProfile(formData);
    navigate('/profile'); 
  };

  return (
    <>
      <GlobalStyle />
      <Container>
        <h1>Редактирование профиля</h1>
        <form onSubmit={handleSubmit}>
          <div>
            <label>Имя:</label>
            <input
              type="text"
              name="name"
              value={formData.name}
              onChange={handleChange}
              placeholder="Введите ваше имя"
            />
          </div>
          <div>
            <label>Email:</label>
            <input
              type="email"
              name="email"
              value={formData.email}
              onChange={handleChange}
              placeholder="Введите ваш email"
            />
          </div>
          <div>
            <label>О себе:</label>
            <textarea
              name="bio"
              value={formData.bio}
              onChange={handleChange}
              placeholder="Напишите о себе"
            />
          </div>
          <button type="submit">Сохранить изменения</button>
        </form>
        <div style={{ marginTop: '20px' }}>
          <BackButton to={'/'}>Назад на главную</BackButton>
        </div>
      </Container>
    </>
  );
};

export default EditProfile;