import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useSelector, useDispatch } from 'react-redux';
import './App.css';
import SnakeImage from './gams/snake/assets/375_375.jpeg';
import FlappyImage from './additional/21ZzpgClpiL.png';
import Unknown from './additional/question-mark-game-of-legends.jpg';
import Pfp from './additional/7ayjc8s4j2n61.png';
import { addFavorite, removeFavorite, setFavorites } from './store';
import styled from 'styled-components';

const DropdownContainer = styled.div`
  position: absolute; 
  background-color: white;
  border: 1px solid #ccc;
  border-radius: 5px;
  box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
  opacity: ${({ isVisible }) => (isVisible ? 1 : 0)};
  transform: translateY(${({ isVisible }) => (isVisible ? '0' : '-10px')});
  transition: opacity 0.3s ease, transform 0.3s ease;
  z-index: 10;
  pointer-events: ${({ isVisible }) => (isVisible ? 'auto' : 'none')};

  ${({ position }) => position === 'left' && `
    left: 20px;
    top: 60px; /* Отступ от верхней части */
  `}

  ${({ position }) => position === 'right' && `
    right: 0;
    top: 0px; /* Отступ от верхней части */
  `}
`;

const DropdownItem = styled(Link)`
  display: block;
  padding: 10px 15px;
  color: #333;
  text-decoration: none;

  &:hover {
    background-color: #f0f0f0;
  }
`;

const FavoriteButton = styled.button`
  width: 100;
  position: absolute;
  top: 10px;
  left: 20px; 
  background-color: #4CAF50;
  color: white;
  padding: 10px 20px;
  border: none;
  border-radius: 5px;
  cursor: pointer;
  font-size: 16px;
  @media (max-width: 570px) {
    width: 80px; 
    top: 65px; 
    left: 10px; 
    padding: 8px 12px; 
    font-size: 12px; 
  }
`;

const Footer = styled.footer`
  background-color: var(--container-bg);
  color: var(--text-color);
  padding: 40px 20px;
  margin-top: 40px;
  border-radius: 8px;
  box-shadow: 0 -2px 10px rgba(0,0,0,0.1);
`;

const FooterContent = styled.div`
  max-width: 1200px;
  margin: 0 auto;
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 40px;
`;

const FooterSection = styled.div`
  h3 {
    color: var(--accent-color);
    margin-bottom: 20px;
    font-size: 1.2rem;
  }

  ul {
    list-style: none;
    padding: 0;
  }

  li {
    margin-bottom: 10px;
  }

  a {
    color: var(--text-color);
    text-decoration: none;
    transition: color 0.3s ease;

    &:hover {
      color: var(--accent-color);
    }
  }
`;

const FooterBottom = styled.div`
  text-align: center;
  margin-top: 40px;
  padding-top: 20px;
  border-top: 1px solid var(--border-color);
  font-size: 0.9rem;
`;

const GameCenter = () => {
  const [dropdownVisible, setDropdownVisible] = useState(false);
  const [favoritesDropdownVisible, setFavoritesDropdownVisible] = useState(false);
  const favoriteGames = useSelector(state => state.favoriteGames);
  const dispatch = useDispatch();

  const games = [
    { name: "Snake", image: SnakeImage, route: "/snake" },
    { name: "Flappy Bird", image: FlappyImage, route: "/flappy" },
    { name: "New Game", image:Unknown, route: "#" },
    { name: "New Game", image:Unknown, route: "#" },
    { name: "New Game", image:Unknown, route: "#" },
    { name: "New Game", image:Unknown, route: "#" },
    { name: "New Game", image:Unknown, route: "#" },
    { name: "New Game", image:Unknown, route: "#" },  
  ];

  useEffect(() => {
    const storedFavorites = localStorage.getItem('favoriteGames');
    if (storedFavorites) {
      dispatch(setFavorites(JSON.parse(storedFavorites)));
    }
  }, [dispatch]);

  useEffect(() => {
    localStorage.setItem('favoriteGames', JSON.stringify(favoriteGames));
  }, [favoriteGames]);

  const toggleDropdown = () => {
    setDropdownVisible(prev => !prev);
  };

  const toggleFavoritesDropdown = () => {
    setFavoritesDropdownVisible(prev => !prev);
  };

  return (
    <div className="game-center">
      <div className="header" style={{ position: 'relative', padding: '10px' }}>
        <h1 className='head'>Game Center</h1>
        
        {}
        <FavoriteButton onClick={toggleFavoritesDropdown}>
          Избранное
        </FavoriteButton>
        
        <DropdownContainer isVisible={favoritesDropdownVisible} position="left">
          {favoriteGames.length > 0 ? (
            favoriteGames.map((game, index) => (
              <DropdownItem key={index} to="#" onClick={() => dispatch(removeFavorite(game))}>
                {game} (Удалить)
              </DropdownItem>
            ))
          ) : (
            <div style={{ padding: '10px' }}>Нет избранных игр</div>
          )}
        </DropdownContainer>

        <div className='profile' style={{ position: 'relative', marginLeft: 'auto' }}>
          <img 
            src={Pfp} 
            alt='Profile picture' 
            className='profile-pfp' 
            onClick={toggleDropdown} 
            style={{ cursor: 'pointer' }} 
          />
          <DropdownContainer isVisible={dropdownVisible} position="right">
            <DropdownItem to="/profile" onClick={toggleDropdown}>Информация о профиле</DropdownItem>
            <DropdownItem to="/edit-profile" onClick={toggleDropdown}>Редактирование профиля</DropdownItem>
            <DropdownItem to="/privacy-settings" onClick={toggleDropdown}>Конфиденциальность</DropdownItem>
            <DropdownItem to="/settings" onClick={toggleDropdown}>Настройки</DropdownItem>
            <DropdownItem to="/achievements" onClick={toggleDropdown}>Количество достижений</DropdownItem>
          </DropdownContainer>
        </div>
      </div>

      <div className='games'>
        <h2 className='gameText'>Игры</h2>
        <ul className='ListOfGames'>
          {games.map((game, index) => (
            <li key={index} className="game-item">
              <Link to={game.route}>
                <img src={game.image} alt={game.name} className="game-image" />
                <span className='nameGame'>{game.name}</span>
              </Link>
              {index < games.length - 1 && (
                <button 
                  onClick={() => {
                    if (favoriteGames.includes(game.name)) {
                      dispatch(removeFavorite(game.name));
                    } else {
                      dispatch(addFavorite(game.name));
                    }
                  }} 
                  className={`heart-shaped-button ${favoriteGames.includes(game.name) ? 'favorited' : ''}`}
                  aria-label={favoriteGames.includes(game.name) ? 'Удалить из избранного' : 'Добавить в избранное'}
                >
                  {favoriteGames.includes(game.name) ? '❤️' : '🤍'}
                </button>
              )}
            </li>
          ))}
        </ul>
      </div>
      <Footer>
      <FooterContent>
        <FooterSection>
          <h3>О нас</h3>
          <ul>
            <li><Link to="/about">О Game Center</Link></li>
            <li><Link to="/team">Наша команда</Link></li>
            <li><Link to="/contact">Свяжитесь с нами</Link></li>
            <li><Link to="/blog">Блог</Link></li>
          </ul>
        </FooterSection>

        <FooterSection>
          <h3>Поддержка</h3>
          <ul>
            <li><Link to="/faq">FAQ</Link></li>
            <li><Link to="/help">Центр помощи</Link></li>
            <li><Link to="/rules">Правила сообщества</Link></li>
            <li><Link to="/report">Сообщить о проблеме</Link></li>
          </ul>
        </FooterSection>

        <FooterSection>
          <h3>Правовая информация</h3>
          <ul>
            <li><Link to="/terms">Условия использования</Link></li>
            <li><Link to="/privacy">Политика конфиденциальности</Link></li>
            <li><Link to="/cookies">Политика использования cookies</Link></li>
            <li><Link to="/licenses">Лицензии</Link></li>
          </ul>
        </FooterSection>

        <FooterSection>
          <h3>Социальные сети</h3>
          <ul>
            <li><a href="https://twitter.com" target="_blank" rel="noopener noreferrer">Twitter</a></li>
            <li><a href="https://facebook.com" target="_blank" rel="noopener noreferrer">Facebook</a></li>
            <li><a href="https://instagram.com" target="_blank" rel="noopener noreferrer">Instagram</a></li>
            <li><a href="https://discord.com" target="_blank" rel="noopener noreferrer">Discord</a></li>
          </ul>
        </FooterSection>
      </FooterContent>

      <FooterBottom>
        <p>© 2024 Game Center. Все права защищены.</p>
      </FooterBottom>
    </Footer>
    </div>
  );
};

export default GameCenter;