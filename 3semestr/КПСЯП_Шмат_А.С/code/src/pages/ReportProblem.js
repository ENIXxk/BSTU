import React, { useState } from 'react';
import styled from 'styled-components';

const ReportContainer = styled.div`
  max-width: 800px;
  margin: 0 auto;
  padding: 40px 20px;
`;

const ReportForm = styled.form`
  display: flex;
  flex-direction: column;
  gap: 20px;
`;

const FormGroup = styled.div`
  display: flex;
  flex-direction: column;
  gap: 8px;
`;

const Input = styled.input`
  padding: 12px;
  border: 1px solid #ddd;
  border-radius: 4px;
`;

const Select = styled.select`
  padding: 12px;
  border: 1px solid #ddd;
  border-radius: 4px;
`;

const TextArea = styled.textarea`
  padding: 12px;
  border: 1px solid #ddd;
  border-radius: 4px;
  height: 150px;
  resize: vertical;
`;

const FileInput = styled.input`
  background-color: white;
  padding: 12px;
  border: 1px solid #ddd;
  border-radius: 4px;
`;

const SubmitButton = styled.button`
  padding: 12px 24px;
  background: var(--secondary-color);
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  
  &:hover {
    opacity: 0.9;
  }
`;

const ReportProblemPage = () => {
  const [formData, setFormData] = useState({
    category: '',
    title: '',
    description: '',
    email: '',
    priority: 'normal'
  });

  const handleSubmit = (e) => {
    e.preventDefault();
    console.log(formData);
  };

  return (
    <ReportContainer>
      <h1>Сообщить о проблеме</h1>
      <ReportForm onSubmit={handleSubmit}>
        <FormGroup>
          <label htmlFor="category">Категория проблемы</label>
          <Select
            id="category"
            value={formData.category}
            onChange={(e) => setFormData({...formData, category: e.target.value})}
            required
          >
            <option value="">Выберите категорию</option>
            <option value="technical">Техническая проблема</option>
            <option value="account">Проблема с аккаунтом</option>
            <option value="payment">Проблема с оплатой</option>
            <option value="bug">Игровой баг</option>
            <option value="other">Другое</option>
          </Select>
        </FormGroup>

        <FormGroup>
          <label htmlFor="title">Краткое описание</label>
          <Input
            type="text"
            id="title"
            value={formData.title}
            onChange={(e) => setFormData({...formData, title: e.target.value})}
            required
          />
        </FormGroup>

        <FormGroup>
          <label htmlFor="description">Подробное описание</label>
          <TextArea
            id="description"
            value={formData.description}
            onChange={(e) => setFormData({...formData, description: e.target.value})}
            required
          />
        </FormGroup>

        <FormGroup>
          <label htmlFor="email">Email для связи</label>
          <Input
            type="email"
            id="email"
            value={formData.email}
            onChange={(e) => setFormData({...formData, email: e.target.value})}
            required
          />
        </FormGroup>

        <FormGroup>
          <label htmlFor="priority">Приоритет</label>
          <Select
            id="priority"
            value={formData.priority}
            onChange={(e) => setFormData({...formData, priority: e.target.value})}
          >
            <option value="low">Низкий</option>
            <option value="normal">Средний</option>
            <option value="high">Высокий</option>
            <option value="critical">Критический</option>
          </Select>
        </FormGroup>

        <FormGroup>
          <label htmlFor="attachments">Прикрепить файлы</label>
          <FileInput
            type="file"
            id="attachments"
            multiple
            accept="image/*,.pdf,.txt"
          />
        </FormGroup>

        <SubmitButton type="submit">Отправить отчёт</SubmitButton>
      </ReportForm>
    </ReportContainer>
  );
};

export default ReportProblemPage;