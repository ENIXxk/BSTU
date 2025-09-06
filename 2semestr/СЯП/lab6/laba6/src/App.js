import React, { useState, useEffect } from 'react';

const ColorPicker = () => {
  const [selectedColor, setSelectedColor] = useState('');
  const [savedColors, setSavedColors] = useState([]);
  const [palette, setPalette] = useState([]);

  useEffect(() => {
    const storedColors = localStorage.getItem('savedColors');
    if (storedColors) {
      setSavedColors(JSON.parse(storedColors));
    }
  }, []);
  useEffect(() => {
    localStorage.setItem('savedColors', JSON.stringify(savedColors));
  }, [savedColors]);

  useEffect(() => {
    generatePalette();
  }, []);

  const getRandomColor = () => {
    const letters = '0123456789ABCDEF';
    let color = '#';
    for (let i = 0; i < 6; i++) {
      color += letters[Math.floor(Math.random() * 16)];
    }
    return color;
  };

  const generatePalette = () => {
    const newPalette = [...Array(10)].map(() => getRandomColor());
    setPalette(newPalette);
  };

  const handleColorSelect = (color) => {
    setSelectedColor(color);
  };

  const handleColorReset = () => {
    setSelectedColor('');
  };

  const handleColorSave = () => {
    if (selectedColor && !savedColors.includes(selectedColor)) {
      setSavedColors([...savedColors, selectedColor]);
    }
  };

  const loadFromLocalStorage = () => {
    const storedColors = localStorage.getItem('savedColors');
    if (storedColors) {
      setSavedColors(JSON.parse(storedColors));
    }
  };

  return (
    <div>
      <h2>Color Picker</h2>
      <div>
        <h3>Palette</h3>
        <div>
          {palette.map((color, index) => (
            <div
              key={index}
              style={{
                width: '50px',
                height: '50px',
                backgroundColor: color,
                display: 'inline-block',
              }}
              onClick={() => handleColorSelect(color)}
            />
          ))}
        </div>
      </div>
      <div>
        <h3>Selected Color</h3>
        {selectedColor ? (
          <div
            style={{
              width: '50px',
              height: '50px',
              backgroundColor: selectedColor,
            }}
          />
        ) : (
          <p>No color selected</p>
        )}
        <button onClick={handleColorReset}>Reset</button>
        <button onClick={handleColorSave}>Save</button>
        <button onClick={loadFromLocalStorage}>Загрузить данные из хранилища</button>
      </div>
      <div>
        <h3>Saved Colors</h3>
        {savedColors.length > 0 ? (
          savedColors.map((color, index) => (
            <div
              key={index}
              style={{
                width: '50px',
                height: '50px',
                backgroundColor: color,
                display: 'inline-block',
              }}
            />
          ))
        ) : (
          <p>No saved colors</p>
        )}
      </div>
    </div>
  );
};

export default ColorPicker;