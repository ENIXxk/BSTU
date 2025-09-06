import React from 'react';
import styled from 'styled-components';

const GuidelinesContainer = styled.div`
  max-width: 900px;
  margin: 0 auto;
  padding: 40px 20px;
`;

const Section = styled.section`
  margin-bottom: 40px;
`;

const Rule = styled.div`
  background: var(--container-bg);
  padding: 20px;
  border-radius: 8px;
  margin-bottom: 20px;
`;

const Consequences = styled.div`
  background: #fff4f4;
  padding: 20px;
  border-radius: 8px;
  margin-top: 40px;
`;

const CommunityGuidelinesPage = () => {
  return (
    <GuidelinesContainer>
      <h1>Правила сообщества</h1>
      
      <Section>
        <h2>Основные принципы</h2>
        <p>Наше сообщество основано на взаимном уважении и создании безопасной среды для всех игроков.</p>
      </Section>

      <Section>
        <h2>Правила поведения</h2>
        
        <Rule>
          <h3>1. Уважение к другим участникам</h3>
          <p>Запрещены любые формы дискриминации, оскорблений и враждебного поведения.</p>
        </Rule>

        <Rule>
          <h3>2. Честная игра</h3>
          <p>Запрещено использование читов, ботов и других способов получения нечестного преимущества.</p>
        </Rule>

        <Rule>
          <h3>3. Конфиденциальность</h3>
          <p>Запрещено разглашение личной информации других игроков.</p>
        </Rule>

        <Rule>
          <h3>4. Контент</h3>
          <p>Запрещено размещение неприемлемого, оскорбительного или незаконного контента.</p>
        </Rule>
      </Section>

      <Section>
        <h2>Коммуникация</h2>
        <ul>
          <li>Используйте соответствующий язык</li>
          <li>Избегайте спама и флуда</li>
          <li>Уважайте модераторов и администрацию</li>
          <li>Сообщайте о нарушениях</li>
        </ul>
      </Section>

      <Consequences>
        <h2>Последствия нарушений</h2>
        <p>В зависимости от серьезности нарушения могут применяться следующие меры:</p>
        <ul>
          <li>Предупреждение</li>
          <li>Временная блокировка</li>
          <li>Постоянная блокировка</li>
          <li>Удаление аккаунта</li>
        </ul>
      </Consequences>
    </GuidelinesContainer>
  );
};

export default CommunityGuidelinesPage;