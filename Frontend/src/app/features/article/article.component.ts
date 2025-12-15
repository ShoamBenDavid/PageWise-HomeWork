import { Component, OnInit, OnDestroy, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { Subject, takeUntil, switchMap, tap } from 'rxjs';
import { HeaderComponent } from '../../shared/components/header/header.component';
import { BlogService } from '../../core/services/blog.service';
import { SeoService } from '../../core/services/seo.service';
import { LoggerService } from '../../core/services/logger.service';
import { AnalyticsService } from '../../core/services/analytics.service';
import { BlogPostDetailDto, UserHeaderDto } from '../../core/models/blog.models';

/**
 * Article Page Component
 * Displays full blog post content with SEO optimization
 */
@Component({
  selector: 'app-article',
  standalone: true,
  imports: [CommonModule, RouterModule, HeaderComponent],
  templateUrl: './article.component.html',
  styleUrl: './article.component.scss'
})
export class ArticleComponent implements OnInit, OnDestroy {
  // Signals for reactive state management
  article = signal<BlogPostDetailDto | null>(null);
  userData = signal<UserHeaderDto | null>(null);
  isLoading = signal<boolean>(true);
  error = signal<string | null>(null);

  private readonly destroy$ = new Subject<void>();

  constructor(
    private route: ActivatedRoute,
    private blogService: BlogService,
    private seoService: SeoService,
    private logger: LoggerService,
    private analytics: AnalyticsService
  ) {}

  ngOnInit(): void {
    this.logger.log('ArticleComponent: Initializing');
    
    // Load user data
    this.loadUserData();
    
    // Load article based on route param
    this.route.paramMap.pipe(
      takeUntil(this.destroy$),
      tap(() => {
        this.isLoading.set(true);
        this.error.set(null);
      }),
      switchMap(params => {
        const slug = params.get('slug');
        if (!slug) {
          throw new Error('Article slug is required');
        }
        this.logger.log('ArticleComponent: Loading article', { slug });
        return this.blogService.getPostBySlug(slug);
      })
    ).subscribe({
      next: (article) => {
        this.article.set(article);
        this.isLoading.set(false);
        this.logger.log('ArticleComponent: Article loaded', { title: article.titleHebrew });
        
        // Update SEO metadata
        this.updateSeo(article);
        
        // Track article view (commented for example)
        // this.analytics.trackArticleView(article.id, article.titleHebrew, article.categoryNameHebrew);
        // this.analytics.trackPageView(article.titleHebrew, `/blog/${article.slug}`);
      },
      error: (err) => {
        this.error.set('Failed to load article. Please try again.');
        this.isLoading.set(false);
        this.logger.error('ArticleComponent: Failed to load article', err);
      }
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  /**
   * Load user data for header
   */
  private loadUserData(): void {
    this.blogService.getPageData().pipe(
      takeUntil(this.destroy$)
    ).subscribe({
      next: (data) => {
        this.userData.set(data.userHeader);
      },
      error: (err) => {
        this.logger.error('ArticleComponent: Failed to load user data', err);
      }
    });
  }

  /**
   * Update SEO metadata for the article
   */
  private updateSeo(article: BlogPostDetailDto): void {
    this.seoService.setSeoMetadata({
      title: article.metaTitle || `${article.titleHebrew} | PageWise`,
      description: article.metaDescription || article.excerptHebrew,
      keywords: article.metaKeywords || '',
      canonicalUrl: `${window.location.origin}/blog/${article.slug}`,
      ogImage: article.featuredImageUrl || '/assets/images/og-default.jpg'
    });
  }

  /**
   * Format date to Hebrew format
   */
  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString('he-IL', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }

  /**
   * Go back to blog list
   */
  goBack(): void {
    window.history.back();
  }
}

