import React from 'react';
import styled from 'styled-components';

const AboutContainer = styled.div`
max-width: 800px;
margin: 0 auto;
padding: 40px 20px;
background: #f9f9f9;
border-radius: 8px;
box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
`;

const AboutSection = styled.section`
  margin-bottom: 40px;
`;

const AboutPage = () => {
  return (
    <AboutContainer>
      <h1>О Game Center</h1>
      <AboutSection>
        <h2>Наша миссия</h2>
        <p>Game Center - это платформа, объединяющая любителей классических и современных браузерных игр. Мы стремимся создать уютное место для геймеров, где каждый может найти игру по душе и присоединиться к активному сообществу.</p>
      </AboutSection>
      <AboutSection>
        <h2>История проекта</h2>
        <p>Проект был основан в 2024 году группой энтузиастов, объединенных идеей создания качественной платформы для браузерных игр.</p>
      </AboutSection>
    </AboutContainer>
  );
};

export default AboutPage;