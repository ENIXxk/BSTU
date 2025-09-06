import React from 'react';
import { useParams } from 'react-router-dom';
import styled from 'styled-components';

const PostContainer = styled.article`
  max-width: 800px;
  margin: 0 auto;
  padding: 40px 20px;
`;

const PostHeader = styled.header`
  margin-bottom: 40px;
  text-align: center;
`;

const PostMeta = styled.div`
  color: #666;
  margin: 20px 0;
`;

const PostContent = styled.div`
  line-height: 1.8;
  
  p {
    margin-bottom: 20px;
  }
  
  img {
    max-width: 100%;
    height: auto;
    margin: 20px 0;
    border-radius: 8px;
  }
`;

const BlogPostPage = () => {
  const { id } = useParams();
  
  const post = {
    title: "Новые игры этого месяца",
    date: "2024-04-01",
    author: "Игорь Сергеев",
    content: `
      <p>Подробный текст статьи...</p>
      <h2>Подзаголовок</h2>
      <p>Больше текста...</p>
    `
  };

  return (
    <PostContainer>
      <PostHeader>
        <h1>{post.title}</h1>
        <PostMeta>
          {new Date(post.date).toLocaleDateString()} • {post.author}
        </PostMeta>
      </PostHeader>
      <PostContent dangerouslySetInnerHTML={{ __html: post.content }} />
    </PostContainer>
  );
};

export default BlogPostPage;