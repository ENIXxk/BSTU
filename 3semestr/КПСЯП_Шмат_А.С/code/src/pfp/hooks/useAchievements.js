import { useState, useEffect } from 'react';

export const useAchievements = () => {
  const [unlockedAchievements, setUnlockedAchievements] = useState(() => {
    const savedAchievements = localStorage.getItem('unlockedAchievements');
    return savedAchievements ? JSON.parse(savedAchievements) : [];
  });

  const [progress, setProgress] = useState(() => {
    const savedProgress = localStorage.getItem('achievementsProgress');
    return savedProgress ? JSON.parse(savedProgress) : {};
  });

  const updateProgress = (achievementId, currentValue) => {
    const newProgress = {
      ...progress,
      [achievementId]: currentValue
    };
    setProgress(newProgress);
    localStorage.setItem('achievementsProgress', JSON.stringify(newProgress));
  };

  const checkAchievement = (achievementId, requirement, currentValue) => {
    if (!unlockedAchievements.includes(achievementId) && currentValue >= requirement) {
      const newAchievements = [...unlockedAchievements, achievementId];
      setUnlockedAchievements(newAchievements);
      localStorage.setItem('unlockedAchievements', JSON.stringify(newAchievements));
      return true;
    }
    return false;
  };

  return { 
    unlockedAchievements, 
    progress, 
    updateProgress, 
    checkAchievement 
  };
};