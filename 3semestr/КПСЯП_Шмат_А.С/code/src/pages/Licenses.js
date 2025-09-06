import React from 'react';
import styled from 'styled-components';

const LicensesContainer = styled.div`
  max-width: 900px;
  margin: 0 auto;
  padding: 40px 20px;
`;

const Section = styled.section`
  margin-bottom: 40px;
`;

const LicenseCard = styled.div`
  background: var(--container-bg);
  padding: 20px;
  border-radius: 8px;
  margin-bottom: 20px;
`;

const DependencyList = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(250px, 1fr));
  gap: 20px;
  margin-top: 20px;
`;

const Dependency = styled.div`
  background: #f8f8f8;
  padding: 15px;
  border-radius: 4px;
  
  h4 {
    margin: 0 0 10px 0;
  }
  
  p {
    margin: 5px 0;
    font-size: 14px;
  }
`;

const LicensesPage = () => {
  return (
    <LicensesContainer>
      <h1>Лицензии</h1>
      
      <Section>
        <h2>Лицензия Game Center</h2>
        <LicenseCard>
          <p>Copyright © 2024 Game Center</p>
          <p>Все права защищены. Использование платформы регулируется лицензионным соглашением.</p>
        </LicenseCard>
      </Section>

      <Section>
        <h2>Лицензии игр</h2>
        <p>Каждая игра на платформе имеет собственную лицензию. Подробности можно найти на странице конкретной игры.</p>
      </Section>

      <Section>
        <h2>Сторонние компоненты</h2>
        <DependencyList>
          <Dependency>
            <h4>React</h4>
            <p>Version: 18.2.0</p>
            <p>License: MIT</p>
          </Dependency>
          <Dependency>
            <h4>Redux</h4>
            <p>Version: 4.2.1</p>
            <p>License: MIT</p>
          </Dependency>
          <Dependency>
            <h4>Styled Components</h4>
            <p>Version: 5.3.10</p>
            <p>License: MIT</p>
          </Dependency>
        </DependencyList>
      </Section>

      <Section>
        <h2>Открытый исходный код</h2>
        <p>Некоторые компоненты нашей платформы используют открытый исходный код. Полный список лицензий можно найти в нашем репозитории на GitHub.</p>
      </Section>

      <Section>
        <h2>Товарные знаки</h2>
        <p>Все товарные знаки принадлежат их соответствующим владельцам.</p>
      </Section>
    </LicensesContainer>
  );
};

export default LicensesPage;