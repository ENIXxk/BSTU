import React, { useState } from 'react';
import styled from 'styled-components';
import { Link } from 'react-router-dom';

const HelpContainer = styled.div`
  max-width: 1200px;
  margin: 0 auto;
  padding: 40px 20px;
`;

const SearchSection = styled.div`
  background: var(--container-bg);
  padding: 40px;
  border-radius: 8px;
  text-align: center;
  margin-bottom: 40px;
`;

const SearchInput = styled.input`
  width: 100%;
  max-width: 600px;
  padding: 15px;
  border: 2px solid #ddd;
  border-radius: 25px;
  font-size: 16px;
  margin-top: 20px;
`;

const CategoriesGrid = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
  gap: 30px;
  margin-top: 40px;
`;

const CategoryCard = styled(Link)`
  background: var(--container-bg);
  padding: 25px;
  border-radius: 8px;
  text-decoration: none;
  color: inherit;
  transition: transform 0.2s;
  
  &:hover {
    transform: translateY(-5px);
  }
  
  h3 {
    margin-bottom: 15px;
    color: var(--primary-color);
  }
`;

const PopularTopics = styled.div`
  margin-top: 40px;
`;

const TopicsList = styled.ul`
  list-style: none;
  padding: 0;
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 15px;
`;

const HelpCenterPage = () => {
  const [searchQuery, setSearchQuery] = useState('');

  const categories = [
    {
      title: "Аккаунт и безопасность",
      description: "Управление аккаунтом, безопасность, восстановление доступа",
      link: "/help/account"
    },
    {
      title: "Оплата и подписки",
      description: "Способы оплаты, подписки, возвраты средств",
      link: "/help/payments"
    },
    {
      title: "Технические проблемы",
      description: "Решение технических проблем, системные требования",
      link: "/help/technical"
    },
    {
      title: "Игровой процесс",
      description: "Правила игр, достижения, рейтинги",
      link: "/help/gameplay"
    }
  ];

  const popularTopics = [
    "Как изменить пароль?",
    "Проблемы с входом в игру",
    "Как получить возврат средств",
    "Системные требования игр",
    "Настройка двухфакторной аутентификации",
    "Проблемы с производительностью"
  ];

  return (
    <HelpContainer>
      <SearchSection>
        <h1>Центр помощи</h1>
        <p>Найдите ответы на ваши вопросы</p>
        <SearchInput
          type="text"
          placeholder="Поиск по базе знаний..."
          value={searchQuery}
          onChange={(e) => setSearchQuery(e.target.value)}
        />
      </SearchSection>

      <h2>Категории</h2>
      <CategoriesGrid>
        {categories.map((category, index) => (
          <CategoryCard to={category.link} key={index}>
            <h3>{category.title}</h3>
            <p>{category.description}</p>
          </CategoryCard>
        ))}
      </CategoriesGrid>

      <PopularTopics>
        <h2>Популярные темы</h2>
        <TopicsList>
          {popularTopics.map((topic, index) => (
            <li key={index}>
              <Link to={`/help/topic/${index}`}>{topic}</Link>
            </li>
          ))}
        </TopicsList>
      </PopularTopics>
    </HelpContainer>
  );
};

export default HelpCenterPage;