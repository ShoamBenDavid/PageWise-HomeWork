-- PageWise Blog Database Schema
-- SQL Server compatible

-- Create database (run separately if needed)
-- CREATE DATABASE PageWiseDb;
-- GO
-- USE PageWiseDb;
-- GO

-- Users table
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    AvatarUrl NVARCHAR(500) NULL,
    Bio NVARCHAR(MAX) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    
    INDEX IX_Users_Email (Email),
    INDEX IX_Users_IsActive (IsActive)
);

-- Categories table
CREATE TABLE Categories (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    NameHebrew NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    Slug NVARCHAR(100) NOT NULL UNIQUE,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    
    INDEX IX_Categories_Slug (Slug),
    INDEX IX_Categories_IsActive (IsActive)
);

-- BlogPosts table
CREATE TABLE BlogPosts (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(255) NOT NULL,
    TitleHebrew NVARCHAR(255) NOT NULL,
    Slug NVARCHAR(255) NOT NULL UNIQUE,
    Excerpt NVARCHAR(500) NULL,
    ExcerptHebrew NVARCHAR(500) NULL,
    Content NVARCHAR(MAX) NULL,
    ContentHebrew NVARCHAR(MAX) NULL,
    FeaturedImageUrl NVARCHAR(500) NULL,
    MetaTitle NVARCHAR(255) NULL,
    MetaDescription NVARCHAR(500) NULL,
    MetaKeywords NVARCHAR(500) NULL,
    ViewCount INT NOT NULL DEFAULT 0,
    PublishedAt DATETIME2 NOT NULL,
    AuthorId INT NOT NULL,
    CategoryId INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    
    CONSTRAINT FK_BlogPosts_Author FOREIGN KEY (AuthorId) REFERENCES Users(Id),
    CONSTRAINT FK_BlogPosts_Category FOREIGN KEY (CategoryId) REFERENCES Categories(Id),
    
    INDEX IX_BlogPosts_Slug (Slug),
    INDEX IX_BlogPosts_PublishedAt (PublishedAt DESC),
    INDEX IX_BlogPosts_CategoryId (CategoryId),
    INDEX IX_BlogPosts_AuthorId (AuthorId),
    INDEX IX_BlogPosts_IsActive (IsActive)
);

-- Seed Data
-- Insert Users
INSERT INTO Users (FirstName, LastName, Email, AvatarUrl, Bio) VALUES
(N'יוסי', N'כהן', 'yossi@pagewise.com', '/assets/images/avatars/author1.jpg', N'כותב תוכן ומומחה לטכנולוגיה'),
(N'שרה', N'לוי', 'sarah@pagewise.com', '/assets/images/avatars/author2.jpg', N'עורכת ראשית ומומחית SEO');

-- Insert Categories
INSERT INTO Categories (Name, NameHebrew, Description, Slug) VALUES
('Technology', N'טכנולוגיה', 'Articles about technology', 'technology'),
('Design', N'עיצוב', 'Articles about design', 'design'),
('Business', N'עסקים', 'Articles about business', 'business'),
('Marketing', N'שיווק', 'Articles about marketing', 'marketing');

-- Insert Blog Posts
INSERT INTO BlogPosts (Title, TitleHebrew, Slug, Excerpt, ExcerptHebrew, Content, ContentHebrew, FeaturedImageUrl, MetaTitle, MetaDescription, MetaKeywords, AuthorId, CategoryId, PublishedAt, ViewCount) VALUES
('Getting Started with Angular 19', N'כותרת', 'getting-started-angular-19', 'Learn the basics of Angular 19', N'המשימה שלנו היא לצמצם את הפער בין הצורך למציאות', 'Full article content here...', N'תוכן המאמר המלא כאן...', '/assets/images/blog/post1.jpg', 'Getting Started with Angular 19 | PageWise', 'Learn the basics of Angular 19 and start building modern web applications', 'angular, angular 19, web development, frontend', 1, 1, '2024-12-01', 150),
('Modern UI Design Principles', N'כותרת', 'modern-ui-design-principles', 'Best practices for modern UI', N'המשימה שלנו היא לצמצם את הפער בין הצורך למציאות', 'Full article content here...', N'תוכן המאמר המלא כאן...', '/assets/images/blog/post2.jpg', 'Modern UI Design Principles | PageWise', 'Learn modern UI design principles for better user experience', 'ui design, ux, user experience, design principles', 2, 2, '2024-12-05', 89),
('Building Scalable APIs', N'כותרת', 'building-scalable-apis', 'How to build APIs that scale', N'המשימה שלנו היא לצמצם את הפער בין הצורך למציאות', 'Full article content here...', N'תוכן המאמר המלא כאן...', '/assets/images/blog/post3.jpg', 'Building Scalable APIs | PageWise', 'Learn how to build APIs that can handle millions of requests', 'api, rest api, scalability, backend', 1, 1, '2024-12-08', 234),
('SEO Best Practices 2024', N'כותרת', 'seo-best-practices-2024', 'Latest SEO strategies', N'המשימה שלנו היא לצמצם את הפער בין הצורך למציאות', 'Full article content here...', N'תוכן המאמר המלא כאן...', '/assets/images/blog/post4.jpg', 'SEO Best Practices 2024 | PageWise', 'Stay ahead with the latest SEO best practices for 2024', 'seo, search engine optimization, google, ranking', 2, 4, '2024-12-10', 312),
('Startup Growth Strategies', N'כותרת', 'startup-growth-strategies', 'Proven strategies for startups', N'המשימה שלנו היא לצמצם את הפער בין הצורך למציאות', 'Full article content here...', N'תוכן המאמר המלא כאן...', '/assets/images/blog/post5.jpg', 'Startup Growth Strategies | PageWise', 'Proven strategies to grow your startup quickly', 'startup, growth, business, entrepreneurship', 1, 3, '2024-12-12', 178),
('Color Theory in Web Design', N'כותרת', 'color-theory-web-design', 'Understanding color for web', N'המשימה שלנו היא לצמצם את הפער בין הצורך למציאות', 'Full article content here...', N'תוכן המאמר המלא כאן...', '/assets/images/blog/post6.jpg', 'Color Theory in Web Design | PageWise', 'Master color theory to create beautiful web designs', 'color theory, web design, colors, design', 2, 2, '2024-12-14', 95);

-- Verify data
SELECT 'Users' AS TableName, COUNT(*) AS RecordCount FROM Users
UNION ALL
SELECT 'Categories', COUNT(*) FROM Categories
UNION ALL
SELECT 'BlogPosts', COUNT(*) FROM BlogPosts;

