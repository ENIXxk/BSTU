import React from 'react';
import styled from 'styled-components';

const CookiesContainer = styled.div`
  max-width: 900px;
  margin: 0 auto;
  padding: 40px 20px;
`;

const Section = styled.section`
  margin-bottom: 40px;
`;

const Table = styled.table`
  width: 100%;
  border-collapse: collapse;
  margin: 20px 0;
  
  th, td {
    border: 1px solid #ddd;
    padding: 12px;
    text-align: left;
  }
  
  th {
    background: var(--container-bg);
  }
`;

const CookiesPolicyPage = () => {
  return (
    <CookiesContainer>
      <h1>Политика использования cookies</h1>
      
      <Section>
        <h2>Что такое cookies?</h2>
        <p>Cookies - это небольшие текстовые файлы, которые сохраняются на вашем устройстве при посещении нашего сайта. Они помогают нам улучшать работу сервиса и делать его более удобным для вас.</p>
      </Section>

      <Section>
        <h2>Какие cookies мы используем</h2>
        <Table>
          <thead>
            <tr>
              <th>Тип cookies</th>
              <th>Назначение</th>
              <th>Срок хранения</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td>Необходимые</td>
              <td>Обеспечивают работу основных функций сайта</td>
              <td>Сессия</td>
            </tr>
            <tr>
              <td>Функциональные</td>
              <td>Запоминают ваши предпочтения</td>
              <td>1 год</td>
            </tr>
            <tr>
              <td>Аналитические</td>
              <td>Помогают анализировать использование сайта</td>
              <td>2 года</td>
            </tr>
            <tr>
              <td>Рекламные</td>
              <td>Помогают показывать релевантную рекламу</td>
              <td>90 дней</td>
            </tr>
          </tbody>
        </Table>
      </Section>

      <Section>
        <h2>Управление cookies</h2>
        <p>Вы можете управлять настройками cookies в вашем браузере:</p>
        <ul>
          <li>Chrome: Настройки → Конфиденциальность и безопасность</li>
          <li>Firefox: Настройки → Приватность</li>
          <li>Safari: Настройки → Конфиденциальность</li>
        </ul>
      </Section>

      <Section>
        <h2>Последствия отключения cookies</h2>
        <p>При отключении cookies некоторые функции сайта могут работать некорректно:</p>
        <ul>
          <li>Автоматический вход</li>
          <li>Персонализированные рекомендации</li>
          <li>Сохранение настроек</li>
        </ul>
      </Section>
    </CookiesContainer>
  );
};

export default CookiesPolicyPage;