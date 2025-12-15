import { Injectable } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ApiService } from './api.service';
import { LoggerService } from './logger.service';
import { AnalyticsService } from './analytics.service';
import {
  BlogPostListDto,
  BlogPostDetailDto,
  CategoryDto,
  PaginatedResult,
  BlogPageDataDto
} from '../models/blog.models';

/**
 * Blog Service for handling all blog-related API operations
 */
@Injectable({
  providedIn: 'root'
})
export class BlogService {
  private readonly basePath = 'blog';

  constructor(
    private api: ApiService,
    private logger: LoggerService,
    private analytics: AnalyticsService
  ) {}

  /**
   * Get paginated list of blog posts
   */
  getPosts(
    page: number = 1,
    pageSize: number = 6,
    categoryId?: number,
    searchTerm?: string
  ): Observable<PaginatedResult<BlogPostListDto>> {
    this.logger.log('BlogService: Fetching posts', { page, pageSize, categoryId, searchTerm });
    
    let params = new HttpParams()
      .set('page', page.toString())
      .set('pageSize', pageSize.toString());
    
    if (categoryId) {
      params = params.set('categoryId', categoryId.toString());
    }
    
    if (searchTerm) {
      params = params.set('search', searchTerm);
    }

    // Track page view in analytics (commented for example)
    // this.analytics.trackEvent('blog_list_view', { page, categoryId });

    return this.api.get<PaginatedResult<BlogPostListDto>>(`${this.basePath}/posts`, params);
  }

  /**
   * Get a single blog post by slug
   */
  getPostBySlug(slug: string): Observable<BlogPostDetailDto> {
    this.logger.log('BlogService: Fetching post by slug', { slug });
    
    // Track article view in analytics (commented for example)
    // this.analytics.trackEvent('article_view', { slug });

    return this.api.get<BlogPostDetailDto>(`${this.basePath}/posts/${slug}`);
  }

  /**
   * Get all categories
   */
  getCategories(): Observable<CategoryDto[]> {
    this.logger.log('BlogService: Fetching categories');
    return this.api.get<CategoryDto[]>(`${this.basePath}/categories`);
  }

  /**
   * Get page data (user header + categories)
   */
  getPageData(userId?: number): Observable<BlogPageDataDto> {
    this.logger.log('BlogService: Fetching page data', { userId });
    
    let params = new HttpParams();
    if (userId) {
      params = params.set('userId', userId.toString());
    }

    return this.api.get<BlogPageDataDto>(`${this.basePath}/page-data`, params);
  }
}

