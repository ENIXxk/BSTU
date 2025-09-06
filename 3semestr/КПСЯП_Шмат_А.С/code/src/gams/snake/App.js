import React, { useState, useEffect } from 'react';
import './snake.css';
import snakeStartImage from './assets/icon.png';
import snakeStartButton from './assets/tl.webp';
import { Link, useNavigate } from 'react-router-dom'
import { useAchievements } from '../../pfp/hooks/useAchievements';
import { ACHIEVEMENTS } from '../../pfp/hooks/constants';  
import styled from 'styled-components';
const AchievementPopup = styled.div`
  position: fixed;
  top: 20px;
  right: 30%;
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




const Snake = () => {
  const [notifications, setNotifications] = useState([]);
  const { unlockAchievement } = useAchievements();
  const { checkAchievement, updateProgress } = useAchievements();
  const navigate = useNavigate();
    const [snakePosition, setSnakePosition] = useState([[10, 10]]); 
    const [foodPosition, setFoodPosition] = useState([Math.floor(Math.random() * 20), Math.floor(Math.random() * 20)]); 
    const [direction, setDirection] = useState('right'); 
    const [score, setScore] = useState(0);
    const [speed, setSpeed] = useState(60);
    const [isStarted, setIsStarted] = useState(false);
    const [gameOver, setGameOver] = useState(false);
    const showNotification = (achievement) => {
      const id = Date.now();
      setNotifications(prev => [...prev, { id, achievement }]);
            setTimeout(() => {
        setNotifications(prev => prev.filter(notif => notif.id !== id));
      }, 3000);
    };
    useEffect(() => {
      updateProgress('FIRST_POINTS', score);
      updateProgress('SNAKE_MASTER', score);
      
      if (speed === 40) {
        updateProgress('SPEED_DEMON', score);
      }
  
      if (checkAchievement(ACHIEVEMENTS.FIRST_POINTS.id, ACHIEVEMENTS.FIRST_POINTS.requirement, score)) {
        console.log('Достижение разблокировано: Первые очки');
        showNotification(ACHIEVEMENTS.FIRST_POINTS);
      }
  
      if (checkAchievement(ACHIEVEMENTS.SNAKE_MASTER.id, ACHIEVEMENTS.SNAKE_MASTER.requirement, score)) {
        console.log('Достижение разблокировано: Мастер змейки');
        showNotification(ACHIEVEMENTS.SNAKE_MASTER);
      }
  
      if (speed === 40 && 
          checkAchievement(ACHIEVEMENTS.SPEED_DEMON.id, ACHIEVEMENTS.SPEED_DEMON.requirement, score)) {
        console.log('Достижение разблокировано: Скоростной демон');
        showNotification(ACHIEVEMENTS.SPEED_DEMON);
      }
    }, [score, speed, checkAchievement, updateProgress]);

    useEffect(() => {
      if (!isStarted) return;
      const interval = setInterval(moveSnake, speed); 
      return () => clearInterval(interval);
    }, [snakePosition, foodPosition, direction, speed, isStarted]);

    useEffect(() => {
      document.addEventListener('keydown', handleKeyDown);
      return () => {
        document.removeEventListener('keydown', handleKeyDown);
      };
    }, []);

  const moveSnake = () => {
    let newHead = [...snakePosition[0]]; 

    switch (direction) {
      case 'right':
        newHead[0] += 1;
        break;
      case 'left':
        newHead[0] -= 1;
        break;
      case 'up':
        newHead[1] -= 1;
        break;
      case 'down':
        newHead[1] += 1;
        break;
      default:
        return;
    }

    if (newHead[0] < 0 || newHead[0] > 19 || newHead[1] < 0 || newHead[1] > 19 || snakePosition.some(part => part[0] === newHead[0] && part[1] === newHead[1])) {
      setGameOver(true);
      return;
    }

    if (newHead[0] === foodPosition[0] && newHead[1] === foodPosition[1]) {
      setFoodPosition([Math.floor(Math.random() * 20), Math.floor(Math.random() * 20)]); 
      setScore(score + 1);

      setSnakePosition(prevState => [[...newHead], ...prevState]);
    } else {
      setSnakePosition(prevState => [[...newHead], ...prevState.slice(0, prevState.length - 1)]);
    }
    };
  const changeSpeed = (newSpeed) => {
    setSpeed(newSpeed);
  };

  const startGame = () => {
    setIsStarted(true); 
    setSnakePosition([[10, 10]]);
    setFoodPosition([Math.floor(Math.random() * 20), Math.floor(Math.random() * 20)]); 
    setDirection('right'); 
    setScore(0); 
    setGameOver(false); 
  };

  const handleKeyDown = (event) => {
    switch (event.key) {
      case 'ArrowRight':
        setDirection('right');
        break;
      case 'ArrowLeft':
        setDirection('left');
        break;
      case 'ArrowUp':
        setDirection('up');
        break;
      case 'ArrowDown':
        setDirection('down');
        break;
      default:
        return;
    }
  };
  return (
    <div className='game-container'>
        {notifications.map(({ id, achievement }) => (
        <AchievementNotification key={id} achievement={achievement} />
      ))}
      {!isStarted && !gameOver ? (
        <div className='start-screen'>
          <img id='snakeimg' style={{marginLeft:'10vh', marginRight:'10vh', width: '50vh', height: '50vh', display: 'flex', justifyContent: 'center', alignItems: 'center' }} src={snakeStartImage} alt="Snake Start" />
          <h1 className='text'>Змейка</h1>
          <div className='centered-button'>
            <img id='startButton' src={snakeStartButton} alt="Start Game" onClick={startGame} style={{ width: '20vh', height: '10vh', cursor: 'pointer' }} />
          </div>
          <div className='controls'>
            <button onClick={() => changeSpeed(40)}>Повышенная сложность</button>
            <button onClick={() => changeSpeed(60)}>Средняя сложность</button>
            <button onClick={() => changeSpeed(80)}>Уменьшенная сложность</button>
          </div>
          <Link to="/"><button className='menu-return-button'>Вернуться в центр</button></Link>
          
        </div>
      ) : gameOver ? (
        <div className='game-over-screen'>
          <h1 className='text'>GAME OVER</h1>
          <div className='centered-button'>
            <button id='over-button' onClick={startGame}>Начать заново</button>
          </div>
          <div className='centered-controls'>
            <div className='controls'>
              <button onClick={() => changeSpeed(40)}>Повышенная сложность</button>
              <button onClick={() => changeSpeed(60)}>Средняя сложность</button>
              <button onClick={() => changeSpeed(80)}>Уменьшенная сложность</button>
            </div>
          </div>
          <Link to="/"><button className='menu-return-button'>Вернуться в центр</button></Link>
        </div>
      ) : (
        <>
        <div className='forGB'>
          <div className='game-board' tabIndex="0" onKeyDown={handleKeyDown} style={{width: '400px', height: '400px', border: '3px solid red', overflow: 'hidden' }}>
            {snakePosition.map((part, index) => (
              <div
                key={index}
                style={{
                  width: '20px',
                  height: '20px',
                  backgroundColor: 'green',
                  borderRadius: '30%',
                  position: 'absolute',
                  left: `${part[0] * 20}px`,
                  top: `${part[1] * 20}px`,
                }}
              />
            ))}
            <div
              style={{
                width: '20px',
                height: '20px',
                backgroundColor: 'red',
                position: 'absolute',
                borderRadius: '50%',
                left: `${foodPosition[0] * 20}px`,
                top: `${foodPosition[1] * 20}px`,
              }}
            />
            <div style={{ position: 'absolute', bottom: '30%', fontSize:'3vh',left:'30%', color: 'yellowgreen' }}>Score: {score}</div>
          </div></div>
        </>
      )}
    </div>
  );
}

export default Snake;