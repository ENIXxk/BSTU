import React from 'react';
import styled from 'styled-components';

const FAQContainer = styled.div`
  max-width: 800px;
  margin: 0 auto;
  padding: 40px 20px;
`;

const FAQItem = styled.div`
  margin-bottom: 20px;
  padding: 20px;
  border-radius: 8px;
  background: var(--container-bg);
  box-shadow: 0 2px 10px rgba(0,0,0,0.1);

  h3 {
    margin-bottom: 10px;
    color: var(--accent-color);
  }
`;

const FAQPage = () => {
  const faqs = [
    {
      question: "Как начать играть?",
      answer: "Просто выберите игру из списка на главной странице и нажмите на неё. Все игры доступны бесплатно и не требуют установки."
    },
    {
      question: "Как сохраняется прогресс?",
      answer: "Прогресс автоматически сохраняется в вашем браузере. Вы можете не переживать за сохранность ваших данных."
    },
  ];

  return (
    <FAQContainer>
      <h1>Часто задаваемые вопросы</h1>
      {faqs.map((faq, index) => (
        <FAQItem key={index}>
          <h3>{faq.question}</h3>
          <p>{faq.answer}</p>
        </FAQItem>
      ))}
    </FAQContainer>
  );
};

export default FAQPage;