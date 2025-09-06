import React from 'react';
import styled from 'styled-components';
import { Link } from 'react-router-dom';

const BlogContainer = styled.div`
  max-width: 1200px;
  margin: 0 auto;
  padding: 40px 20px;
`;

const BlogGrid = styled.div`
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 30px;
  margin-top: 40px;
`;

const BlogPost = styled.article`
  border-radius: 8px;
  overflow: hidden;
  background: var(--container-bg);
  box-shadow: 0 2px 10px rgba(0,0,0,0.1);
  transition: transform 0.2s;
  
  &:hover {
    transform: translateY(-5px);
  }
`;

const PostImage = styled.div`
  height: 200px;
  background-color: #ddd;
  background-size: cover;
  background-position: center;
`;

const PostContent = styled.div`
  padding: 20px;
`;

const PostMeta = styled.div`
  color: #666;
  font-size: 14px;
  margin-bottom: 10px;
`;

const Title = styled.h1`
  display: block;
  background-color: #f9f9f9;
  color: #333;
  padding: 20px;
  border-radius: 8px;
  text-align: center;
  box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
  margin-bottom: 40px;
`;

const BlogPage = () => {
  const posts = [
    {
      id: 1,
      title: "Новые игры этого месяца",
      excerpt: "Обзор самых интересных игровых новинок, которые появились на нашей платформе.",
      date: "2024-04-01",
      author: "Игорь Сергеев",
      image: "path_to_image"
    },
    {
      id: 2,
      title: "Как стать лучшим игроком",
      excerpt: "Советы и стратегии для улучшения игровых навыков от профессионалов.",
      date: "2024-03-28",
      author: "Анна Волкова",
      image: "path_to_image"
    }
  ];

  return (
    <BlogContainer>
      <Title>Блог Game Center</Title>
      <BlogGrid>
        {posts.map(post => (
          <BlogPost key={post.id}>
            <Link to={`/blog/${post.id}`}>
              <PostImage style={{ backgroundImage: `url(${post.image})` }} />
              <PostContent>
                <PostMeta>
                  {new Date(post.date).toLocaleDateString()} • {post.author}
                </PostMeta>
                <h2>{post.title}</h2>
                <p>{post.excerpt}</p>
              </PostContent>
            </Link>
          </BlogPost>
        ))}
      </BlogGrid>
    </BlogContainer>
  );
};

export default BlogPage;