import { Component, OnInit, OnDestroy, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subject, takeUntil, debounceTime, distinctUntilChanged } from 'rxjs';
import { HeaderComponent } from '../../shared/components/header/header.component';
import { BlogCardComponent } from '../../shared/components/blog-card/blog-card.component';
import { PaginationComponent } from '../../shared/components/pagination/pagination.component';
import { BlogService } from '../../core/services/blog.service';
import { SeoService } from '../../core/services/seo.service';
import { LoggerService } from '../../core/services/logger.service';
import { AnalyticsService } from '../../core/services/analytics.service';
import { 
  BlogPostListDto, 
  CategoryDto, 
  UserHeaderDto,
  PaginatedResult 
} from '../../core/models/blog.models';

/**
 * Blog Page Component
 * Main blog listing page with search, category filtering, and pagination
 */
@Component({
  selector: 'app-blog',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    HeaderComponent,
    BlogCardComponent,
    PaginationComponent
  ],
  templateUrl: './blog.component.html',
  styleUrl: './blog.component.scss'
})
export class BlogComponent implements OnInit, OnDestroy {
  // Signals for reactive state management
  posts = signal<BlogPostListDto[]>([]);
  categories = signal<CategoryDto[]>([]);
  userData = signal<UserHeaderDto | null>(null);
  
  currentPage = signal<number>(1);
  totalPages = signal<number>(1);
  totalCount = signal<number>(0);
  
  selectedCategoryId = signal<number | null>(null);
  searchTerm = signal<string>('');
  
  isLoading = signal<boolean>(true);
  error = signal<string | null>(null);

  // Computed values
  allCategories = computed(() => {
    const cats = this.categories();
    return [{ id: 0, name: 'All', nameHebrew: 'קטגוריה', slug: 'all', postCount: this.totalCount() }, ...cats];
  });

  private readonly pageSize = 6;
  private readonly destroy$ = new Subject<void>();
  private readonly searchSubject = new Subject<string>();

  constructor(
    private blogService: BlogService,
    private seoService: SeoService,
    private logger: LoggerService,
    private analytics: AnalyticsService
  ) {}

  ngOnInit(): void {
    this.logger.log('BlogComponent: Initializing');
    
    // Set SEO for blog list page
    this.seoService.setBlogListSeo();
    
    // Track page view (commented for example)
    // this.analytics.trackPageView('Blog', '/blog');

    // Initialize search debounce
    this.searchSubject.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      takeUntil(this.destroy$)
    ).subscribe(term => {
      this.searchTerm.set(term);
      this.currentPage.set(1);
      this.loadPosts();
      
      // Track search (commented for example)
      // if (term) {
      //   this.analytics.trackSearch(term, this.posts().length);
      // }
    });

    // Load initial data
    this.loadPageData();
    this.loadPosts();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  /**
   * Load page data (user header and categories)
   */
  private loadPageData(): void {
    this.blogService.getPageData().pipe(
      takeUntil(this.destroy$)
    ).subscribe({
      next: (data) => {
        this.userData.set(data.userHeader);
        this.categories.set(data.categories);
        this.logger.log('BlogComponent: Page data loaded', data);
      },
      error: (err) => {
        this.logger.error('BlogComponent: Failed to load page data', err);
      }
    });
  }

  /**
   * Load blog posts with current filters
   */
  loadPosts(): void {
    this.isLoading.set(true);
    this.error.set(null);

    const categoryId = this.selectedCategoryId() || undefined;
    const search = this.searchTerm() || undefined;

    this.blogService.getPosts(
      this.currentPage(),
      this.pageSize,
      categoryId,
      search
    ).pipe(
      takeUntil(this.destroy$)
    ).subscribe({
      next: (result: PaginatedResult<BlogPostListDto>) => {
        this.posts.set(result.items);
        this.totalPages.set(result.totalPages);
        this.totalCount.set(result.totalCount);
        this.isLoading.set(false);
        this.logger.log('BlogComponent: Posts loaded', { count: result.items.length, total: result.totalCount });
      },
      error: (err) => {
        this.error.set('Failed to load blog posts. Please try again.');
        this.isLoading.set(false);
        this.logger.error('BlogComponent: Failed to load posts', err);
      }
    });
  }

  /**
   * Handle search input
   */
  onSearchInput(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.searchSubject.next(value);
  }

  /**
   * Handle category selection
   */
  selectCategory(categoryId: number): void {
    const newCategoryId = categoryId === 0 ? null : categoryId;
    
    if (this.selectedCategoryId() !== newCategoryId) {
      this.selectedCategoryId.set(newCategoryId);
      this.currentPage.set(1);
      this.loadPosts();
      
      // Track category filter (commented for example)
      // const category = this.categories().find(c => c.id === categoryId);
      // if (category) {
      //   this.analytics.trackCategoryFilter(categoryId, category.nameHebrew);
      // }
    }
  }

  /**
   * Handle page change
   */
  onPageChange(page: number): void {
    this.currentPage.set(page);
    this.loadPosts();
    
    // Scroll to top
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  /**
   * Check if category is selected
   */
  isCategorySelected(categoryId: number): boolean {
    if (categoryId === 0) {
      return this.selectedCategoryId() === null;
    }
    return this.selectedCategoryId() === categoryId;
  }
}

