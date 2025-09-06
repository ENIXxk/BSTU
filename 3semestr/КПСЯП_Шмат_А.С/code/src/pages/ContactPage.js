import React from 'react';
import styled from 'styled-components';

const ContactContainer = styled.div`
  max-width: 800px;
  margin: 0 auto;
  padding: 40px 20px;
  background: #f9f9f9;
  border-radius: 8px;
  box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
`;

const Title = styled.h1`
  text-align: center;
  margin-bottom: 30px;
  color: var(--primary-color);
`;

const ContactInfo = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 20px;
`;

const ContactItem = styled.div`
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 1px 5px rgba(0, 0, 0, 0.1);

  h3 {
    margin-bottom: 10px;
    color: var(--accent-color);
  }

  p {
    margin: 0;
    color: #555;
  }
`;

const ContactPage = () => {
  return (
    <ContactContainer>
      <Title>Связаться с нами</Title>
      <ContactInfo>
        <ContactItem>
          <h3>Email</h3>
          <p>support@gamecenter.com</p>
        </ContactItem>
        <ContactItem>
          <h3>Телефон</h3>
          <p>+375 (33) 567-89-01</p>
        </ContactItem>
        <ContactItem>
          <h3>Время работы</h3>
          <p>Пн-Пт: 9:00 - 18:00</p>
        </ContactItem>
        <ContactItem>
          <h3>Адрес</h3>
          <p>1234 Game Center St,<br />Minsk, Belarus</p>
        </ContactItem>
      </ContactInfo>
    </ContactContainer>
  );
};

export default ContactPage;