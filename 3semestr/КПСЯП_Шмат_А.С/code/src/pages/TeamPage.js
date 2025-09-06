import React from 'react';
import styled from 'styled-components';
import image1 from './Photos/834008962.jpg';
import image2 from './Photos/square_1280_c0b0c09b4e12b0d61c82704f6dc6f932.jpg';

const TeamContainer = styled.div`
  max-width: 1200px;
  margin: 0 auto;
  padding: 40px 20px;
`;

const TeamGrid = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 30px;
  margin-top: 40px;
`;

const TeamMember = styled.div`
  text-align: center;
  padding: 20px;
  border-radius: 8px;
  background: var(--container-bg);
  box-shadow: 0 2px 10px rgba(0,0,0,0.1);

  img {
    width: 150px;
    height: 150px;
    border-radius: 50%;
    margin-bottom: 15px;
  }
`;

const TeamPage = () => {
  const team = [
    {
      name: "Александр Петров",
      position: "Основатель и CEO",
      image: image2,
    },
    {
      name: "Мария Иванова",
      position: "Ведущий разработчик",
      image: image1,
    },
  ];

  return (
    <TeamContainer>
      <h1>Наша команда</h1>
      <TeamGrid>
        {team.map((member, index) => (
          <TeamMember key={index}>
            <img src={member.image} alt={member.name} />
            <h3>{member.name}</h3>
            <p>{member.position}</p>
          </TeamMember>
        ))}
      </TeamGrid>
    </TeamContainer>
  );
};

export default TeamPage;