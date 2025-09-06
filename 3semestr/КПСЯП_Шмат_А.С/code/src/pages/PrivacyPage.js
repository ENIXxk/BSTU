import React from 'react';
import styled from 'styled-components';

const PrivacyContainer = styled.div`
max-width: 1000px;
margin: 0 auto;
padding: 40px 20px;
background: #f9f9f9;
border-radius: 8px;
box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
`;

const Section = styled.section`
  margin-bottom: 30px;
`;

const PrivacyPage = () => {
  return (
    <PrivacyContainer>
      <h1>Политика конфиденциальности</h1>
      <Section>
        <h2>1. Сбор информации</h2>
        <p>Мы собираем следующие типы информации:</p>
        <ul>
          <li>Информация профиля (имя, email)</li>
          <li>Игровая статистика</li>
          <li>Технические данные (IP-адрес, тип браузера)</li>
        </ul>
      </Section>
      <Section>
        <h2>2. Использование информации</h2>
        <p>Собранная информация используется для:</p>
        <ul>
          <li>Улучшения качества сервиса</li>
          <li>Персонализации контента</li>
          <li>Обеспечения безопасности</li>
        </ul>
      </Section>
      <Section>
        <h2>3. Защита данных</h2>
        <p>Мы применяем современные методы шифрования и защиты для обеспечения безопасности ваших данных.</p>
      </Section>
    </PrivacyContainer>
  );
};

export default PrivacyPage;