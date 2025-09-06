import React from 'react';
import styled from 'styled-components';

const TermsContainer = styled.div`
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

const TermsPage = () => {
  return (
    <TermsContainer>
      <h1>Условия использования</h1>
      <Section>
        <h2>1. Общие положения</h2>
        <p>Используя Game Center, вы соглашаетесь с настоящими условиями использования. Пожалуйста, внимательно прочитайте их.</p>
      </Section>
      <Section>
        <h2>2. Правила использования</h2>
        <p>Пользователи обязуются:</p>
        <ul>
          <li>Не нарушать права других пользователей</li>
          <li>Не использовать чужие аккаунты</li>
          <li>Не распространять вредоносное ПО</li>
        </ul>
      </Section>
    </TermsContainer>
  );
};

export default TermsPage;