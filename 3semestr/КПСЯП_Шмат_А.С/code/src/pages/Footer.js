// src/components/Footer/Footer.js
import React from 'react';
import { Link } from 'react-router-dom';
import styled from 'styled-components';

const FooterContainer = styled.footer`
  background: var(--footer-bg);
  padding: 60px 0 30px;
  color: var(--footer-text);
`;

const FooterContent = styled.div`
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 20px;
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 40px;
`;

const FooterSection = styled.div`
  h3 {
    color: var(--footer-heading);
    margin-bottom: 20px;
  }

  ul {
    list-style: none;
    padding: 0;
  }

  li {
    margin-bottom: 10px;
  }

  a {
    color: var(--footer-link);
    text-decoration: none;
    transition: color 0.2s;
    
    &:hover {
      color: var(--footer-link-hover);
    }
  }
`;

const Copyright = styled.div`
  text-align: center;
  margin-top: 50px;
  padding-top: 20px;
  border-top: 1px solid var(--footer-border);
`;

const Footer = () => {
  return (
    <FooterContainer>
      <FooterContent>
        <FooterSection>
          <h3>О нас</h3>
          <ul>
            <li><Link to="/about">О Game Center</Link></li>
            <li><Link to="/team">Наша команда</Link></li>
            <li><Link to="/blog">Блог</Link></li>
          </ul>
        </FooterSection>
        
        <FooterSection>
          <h3>Поддержка</h3>
          <ul>
            <li><Link to="/faq">FAQ</Link></li>
            <li><Link to="/contact">Связаться с нами</Link></li>
            <li><Link to="/support">Центр поддержки</Link></li>
          </ul>
        </FooterSection>
        
        <FooterSection>
          <h3>Правовая информация</h3>
          <ul>
            <li><Link to="/terms">Условия использования</Link></li>
            <li><Link to="/privacy">Политика конфиденциальности</Link></li>
            <li><Link to="/cookies">Использование cookies</Link></li>
          </ul>
        </FooterSection>
        
        <FooterSection>
          <h3>Социальные сети</h3>
          <ul>
            <li><a href="https://twitter.com/gamecenter" target="_blank" rel="noopener noreferrer">Twitter</a></li>
            <li><a href="https://facebook.com/gamecenter" target="_blank" rel="noopener noreferrer">Facebook</a></li>
            <li><a href="https://instagram.com/gamecenter" target="_blank" rel="noopener noreferrer">Instagram</a></li>
          </ul>
        </FooterSection>
      </FooterContent>
      
      <Copyright>
        <p>&copy; 2024 Game Center. Все права защищены.</p>
      </Copyright>
    </FooterContainer>
  );
};

export default Footer;