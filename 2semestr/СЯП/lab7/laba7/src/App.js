import React, { useState } from 'react';

const Comments = () => {
 const [comments, setComments] = useState([]);
 const [secretWord, setSecretWord] = useState(''); // Инициализируем секретное слово пустой строкой

 const addComment = (comment) => {
    setComments([...comments, { ...comment, id: Date.now(), updatedAt: new Date().toLocaleString(), secretWord: comment.secretWord }]);
 };

 const updateComment = (id, newText) => {
    setComments(comments.map((comment) => (comment.id === id ? { ...comment, text: newText, updatedAt: new Date().toLocaleString() } : comment)));
 };

 const deleteComment = (id) => {
    if (window.prompt('Введите секретное слово:') === comments.find(comment => comment.id === id)?.secretWord) {
      setComments(comments.filter((comment) => comment.id !== id));
    } else {
      alert('Неверное секретное слово!');
    }
 };

 const viewInfo = (comment) => {
    alert(`Имя пользователя: ${comment.userName}\nДата изменения: ${comment.updatedAt}\nЭлектронная почта: ${comment.email}`);
 };

 return (
    <div>
      <h2>Комментарии</h2>
      {comments.map((comment) => (
        <div key={comment.id}>
          <h3>{comment.userName}</h3>
          <p>{comment.text}</p>
          <button onClick={() => updateComment(comment.id, prompt('Введите новый текст комментария:'))}>Изменить</button>
          <button onClick={() => deleteComment(comment.id)}>Удалить</button>
          <button onClick={() => viewInfo(comment)}>Просмотреть информацию</button>
        </div>
      ))}
      <form onSubmit={(e) => {
        e.preventDefault();
        const formData = new FormData(e.target);
        const newComment = {
          userName: formData.get('userName'),
          avatar: formData.get('avatar'),
          email: formData.get('email'),
          text: formData.get('text'),
          secretWord: formData.get('secretWord'), // Добавляем секретное слово в комментарий
        };
        addComment(newComment);
        e.target.reset();
      }}>
        <input id='field' type="text" name="userName" placeholder="Имя пользователя" required />
        <input id='field' type="text" name="avatar" placeholder="URL аватара" required />
        <input id='field' type="email" name="email" placeholder="Электронная почта" required />
        <textarea id='field' name="text" placeholder="Текст сообщения" required></textarea>
        <input id='field' type="text" name="secretWord" placeholder="Секретное слово" /> {/* Поле для ввода секретного слова */}
        <button type="submit">Добавить комментарий</button>
      </form>
    </div>
 );
};

export default Comments;
