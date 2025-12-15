/**
 * Blog Post List Item Model
 */
export interface BlogPostListDto {
  id: number;
  title: string;
  titleHebrew: string;
  slug: string;
  excerpt: string;
  excerptHebrew: string;
  featuredImageUrl: string | null;
  publishedAt: string;
  categoryName: string;
  categoryNameHebrew: string;
  authorName: string;
}

/**
 * Blog Post Detail Model (extends list item)
 */
export interface BlogPostDetailDto extends BlogPostListDto {
  content: string;
  contentHebrew: string;
  metaTitle: string | null;
  metaDescription: string | null;
  metaKeywords: string | null;
  viewCount: number;
  authorAvatarUrl: string | null;
  authorBio: string | null;
}

/**
 * Category Model
 */
export interface CategoryDto {
  id: number;
  name: string;
  nameHebrew: string;
  slug: string;
  postCount: number;
}

/**
 * User Header Model
 */
export interface UserHeaderDto {
  id: number;
  fullName: string;
  avatarUrl: string | null;
  isLoggedIn: boolean;
}

/**
 * SEO Metadata Model
 */
export interface SeoMetadataDto {
  title: string;
  description: string;
  keywords: string;
  canonicalUrl: string;
  ogImage: string;
}

/**
 * Paginated Result Wrapper
 */
export interface PaginatedResult<T> {
  items: T[];
  currentPage: number;
  totalPages: number;
  totalCount: number;
  pageSize: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

/**
 * Blog Page Data (combined response)
 */
export interface BlogPageDataDto {
  userHeader: UserHeaderDto;
  categories: CategoryDto[];
}

