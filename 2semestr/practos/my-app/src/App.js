import React, { useState } from 'react';
import './App.css';

function App() {
  const [question, setQuestion] = useState('');
  const [answer, setAnswer] = useState('');
  const [isShaking, setIsShaking] = useState(false);

  const handleButtonClick = () => {
    const answers = [
      'Бесспорно', 'Предрешено', 'Никаких сомнений', 'Определённо да', 'Можешь быть уверен в этом',
      'Мне кажется - да', 'Вероятнее всего', 'Хорошие перспективы', 'Знаки говорят - да', 'Да',
      'Пока неясно, попробуй снова', 'Спроси позже', 'Лучше не рассказывать', 'Сейчас нельзя предсказать', 'Сконцентрируйся и спроси опять',
      'Даже не думай', 'Мой ответ - нет', 'По моим данным - нет', 'Перспективы не очень хорошие', 'Весьма сомнительно'
    ];

    const randomIndex = Math.floor(Math.random() * answers.length);
    setAnswer(answers[randomIndex]);

    setIsShaking(true);
    setTimeout(() => setIsShaking(false), 1500);
  };

  return (
    <div className="App">
      <div className="center">
        <h1>Ask Me Anything:</h1>
        <input
          type="text"
          placeholder="Введите ваш вопрос..."
          value={question}
          onChange={(e) => setQuestion(e.target.value)}
        />
        <button onClick={handleButtonClick} className="btn btn-primary">
          Задать вопрос
        </button>

      </div>
      <div className="row center-image">
        <img
          id="ball"
          alt="Magic 8 Ball"
          src="https://github.com/Carla-Codes/Magic8Ball/blob/master/8ball.png?raw=true"
          className={`${isShaking ? 'shake' : ''}`}
        />
      </div>
      {answer && <p id='txttext'>{answer}</p>}
    </div>
  );
}

export default App;
