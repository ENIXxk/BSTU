import React from 'react';
import styled, { createGlobalStyle } from 'styled-components';
import { Link } from 'react-router-dom';
import { ACHIEVEMENTS } from './hooks/constants';
import { useAchievements } from './hooks/useAchievements';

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
    --text-color: #34C759; /* Цвет текста для темной темы */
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
  max-width: 500px;
  margin: 40px auto;
  padding: 25px;
  background-color: var(--background-color);
  border-radius: 5px;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);

  h1 {
    color: var(--primary-color);
    margin-bottom: 25px;
  }

  ul {
    list-style-type: none;
    padding-left: 0;
  }

  li {
    margin-bottom: 15px;
    padding-left: 30px;
    position: relative;
  }

  li::before {
    content: '\\2713'; /* Unicode символ галочки */
    position: absolute;
    left: 0;
    top: 50%;
    transform: translateY(-50%);
    color: var(--primary-color);
    font-size: 16px;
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

const AchievementItem = styled.li`
  display: flex;
  align-items: center;
  margin-bottom: 15px;
  padding: 10px;
  background-color: ${props => props.unlocked ? '#e8f5e9' : '#f5f5f5'};
  border-radius: 5px;

  &::before {
    content: ${props => props.unlocked ? '"\\2713"' : '""'}; /* Галочка для разблокированных достижений */
    color: ${props => props.unlocked ? 'var(--primary-color)' : 'transparent'}; /* Прозрачный цвет для неразблокированных */
  }
`;

const AchievementTitle = styled.span`
  font-weight: bold;
  margin-right: 10px;
`;

const AchievementDescription = styled.span`
  color: #666;
  font-size: 0.9em;
`;

const AchievementPopup = styled.div`
  position: fixed;
  top: 20px;
  right: 20px;
  background-color: rgba(52, 199, 89, 0.9);
  color: white;
  padding: 15px 20px;
  border-radius: 8px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
  z-index: 1000;
  animation: slideIn 0.5s ease-out, fadeOut 0.5s ease-out 2.5s forwards;

  @keyframes slideIn {
    from {
      transform: translateX(100%);
      opacity: 0;
    }
    to {
      transform: translateX(0);
      opacity: 1;
    }
  }

  @keyframes fadeOut {
    from {
      opacity: 1;
    }
    to {
      opacity: 0;
    }
  }
`;

const AchievementIcon = styled.span`
  margin-right: 10px;
  font-size: 1.2em;
`;

const AchievementNotification = ({ achievement }) => {
  return (
    <AchievementPopup>
      <AchievementIcon>🏆</AchievementIcon>
      <strong>Достижение разблокировано!</strong>
      <br />
      {achievement.name}
    </AchievementPopup>
  );
};

const Achievements = () => {
  const { unlockedAchievements, progress } = useAchievements();

  return (
    <>
      <GlobalStyle />
      <Container>
        <h1>Достижения</h1>
        <ul>
          {Object.values(ACHIEVEMENTS).map((achievement) => (
            <AchievementItem 
              key={achievement.id}
              unlocked={unlockedAchievements.includes(achievement.id)}
            >
              <AchievementTitle>{achievement.name}</AchievementTitle>
              <AchievementDescription>
                {achievement.description}
                {!unlockedAchievements.includes(achievement.id) && (
                  ` (${progress[achievement.id] || 0}/${achievement.requirement})`
                )}
              </AchievementDescription>
            </AchievementItem>
          ))}
        </ul>
        <BackButton to="/">Назад на главную</BackButton>
      </Container>
    </>
  );
};

export default Achievements;