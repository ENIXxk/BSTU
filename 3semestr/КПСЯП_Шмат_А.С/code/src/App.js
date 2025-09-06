import React from 'react';
import { BrowserRouter as Router, Route, Routes } from 'react-router-dom';
import { Provider } from 'react-redux';
import store from './store'; 
import GameCenter from 'D:/labs/КПСЯП_Шмат_А.С/code/src/GameCenter.js';
import Snake from 'D:/labs/КПСЯП_Шмат_А.С/code/src/gams/snake/App.js';
import Profile from './pfp/profile'; 
import EditProfile from './pfp/EditProfile'; 
import PrivacySettings from './pfp/PrivacySettings'; 
import Settings from './pfp/Settings'; 
import Achievements from './pfp/Achievments'; 
import { UserProvider } from './UserContext';
import { ThemeProvider } from './ThemeContext';
import AboutPage from './pages/AboutPage';
import TeamPage from './pages/TeamPage';
import FAQPage from './pages/FAQPage';
import TermsPage from './pages/TermsPage';
import ContactPage from './pages/ContactPage';
import PrivacyPage from './pages/PrivacyPage';
import BlogPage from './pages/BlogPage';
import BlogPostPage from './pages/BlogPostPage';
import LicensesPage from './pages/Licenses';
import HelpCenterPage from './pages/HelpCentre';
import PolicyCookiesPage from './pages/PolicyCookies';
import CommunityGuidePage from './pages/CommunityGuide';
import ReportProblemPage from './pages/ReportProblem';



const App = () => {
  return (
    <Provider store={store}> {}
    <ThemeProvider>
        <UserProvider>
      <Router>
        <Routes>
          <Route path="/" element={<GameCenter />} />
          <Route path="/snake" element={<Snake />} />
          <Route path="/profile" element={<Profile />} />
          <Route path="/edit-profile" element={<EditProfile />} />
          <Route path="/privacy-settings" element={<PrivacySettings />} />
          <Route path="/settings" element={<Settings />} />
          <Route path="/achievements" element={<Achievements />} />
          <Route path="/about" element={<AboutPage />} />
          <Route path="/team" element={<TeamPage />} />
          <Route path="/faq" element={<FAQPage />} />
          <Route path="/terms" element={<TermsPage />} />
          <Route path="/contact" element={<ContactPage />} />
          <Route path="/terms" element={<TermsPage />} />
          <Route path="/privacy" element={<PrivacyPage />} />
          <Route path="/blog" element={<BlogPage />} />
          <Route path="/blog/:id" element={<BlogPostPage />} />
          <Route path="/help" element={<HelpCenterPage />} />
          <Route path="/rules" element={<CommunityGuidePage />} />
          <Route path="/report" element={<ReportProblemPage />} />
          <Route path="/cookies" element={<PolicyCookiesPage />} />
          <Route path="/licenses" element={<LicensesPage />} />
        </Routes>
      </Router>
      </UserProvider>
      </ThemeProvider>
    </Provider>
  );
};

export default App;