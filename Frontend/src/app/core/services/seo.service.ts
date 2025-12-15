import { Injectable, Inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { Meta, Title } from '@angular/platform-browser';
import { Router } from '@angular/router';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { tap } from 'rxjs/operators';
import { ApiService } from './api.service';
import { LoggerService } from './logger.service';
import { SeoMetadataDto } from '../models/blog.models';

/**
 * SEO Service for managing page metadata
 * Handles title, meta tags, and Open Graph tags
 */
@Injectable({
  providedIn: 'root'
})
export class SeoService {
  private readonly defaultTitle = 'PageWise - בלוג';
  private readonly defaultDescription = 'קראו את המאמרים האחרונים שלנו בנושאי טכנולוגיה, עיצוב, עסקים ושיווק';
  private readonly defaultImage = '/assets/images/og-default.jpg';

  constructor(
    private meta: Meta,
    private titleService: Title,
    private router: Router,
    private api: ApiService,
    private logger: LoggerService,
    @Inject(PLATFORM_ID) private platformId: object
  ) {}

  /**
   * Update page title
   */
  setTitle(title: string): void {
    this.titleService.setTitle(title);
    this.logger.log('SEO: Title updated', { title });
  }

  /**
   * Update page description
   */
  setDescription(description: string): void {
    this.updateMetaTag('description', description);
    this.updateMetaTag('og:description', description, 'property');
    this.updateMetaTag('twitter:description', description);
  }

  /**
   * Update keywords
   */
  setKeywords(keywords: string): void {
    this.updateMetaTag('keywords', keywords);
  }

  /**
   * Update canonical URL
   */
  setCanonicalUrl(url: string): void {
    if (isPlatformBrowser(this.platformId)) {
      let linkElement = document.querySelector('link[rel="canonical"]') as HTMLLinkElement;
      
      if (!linkElement) {
        linkElement = document.createElement('link');
        linkElement.setAttribute('rel', 'canonical');
        document.head.appendChild(linkElement);
      }
      
      linkElement.setAttribute('href', url);
      this.logger.log('SEO: Canonical URL updated', { url });
    }
  }

  /**
   * Update Open Graph image
   */
  setOgImage(imageUrl: string): void {
    this.updateMetaTag('og:image', imageUrl, 'property');
    this.updateMetaTag('twitter:image', imageUrl);
  }

  /**
   * Set all SEO metadata at once
   */
  setSeoMetadata(metadata: SeoMetadataDto): void {
    this.logger.log('SEO: Updating all metadata', metadata);
    
    this.setTitle(metadata.title);
    this.setDescription(metadata.description);
    this.setKeywords(metadata.keywords);
    this.setCanonicalUrl(metadata.canonicalUrl);
    this.setOgImage(metadata.ogImage);

    // Additional Open Graph tags
    this.updateMetaTag('og:title', metadata.title, 'property');
    this.updateMetaTag('og:type', 'article', 'property');
    this.updateMetaTag('og:url', metadata.canonicalUrl, 'property');
    
    // Twitter Card tags
    this.updateMetaTag('twitter:card', 'summary_large_image');
    this.updateMetaTag('twitter:title', metadata.title);
  }

  /**
   * Reset to default SEO settings
   */
  resetToDefaults(): void {
    this.logger.log('SEO: Resetting to defaults');
    
    this.setTitle(this.defaultTitle);
    this.setDescription(this.defaultDescription);
    this.setOgImage(this.defaultImage);
    this.setKeywords('');
    
    const baseUrl = isPlatformBrowser(this.platformId) ? window.location.origin : '';
    this.setCanonicalUrl(`${baseUrl}${this.router.url}`);
  }

  /**
   * Set blog list page SEO
   */
  setBlogListSeo(): void {
    this.logger.log('SEO: Setting blog list SEO');
    
    this.setTitle('בלוג | PageWise');
    this.setDescription(this.defaultDescription);
    this.setKeywords('בלוג, טכנולוגיה, עיצוב, עסקים, שיווק');
    
    const baseUrl = isPlatformBrowser(this.platformId) ? window.location.origin : '';
    this.setCanonicalUrl(`${baseUrl}/blog`);
    this.setOgImage(this.defaultImage);
  }

  /**
   * Fetch and apply SEO metadata from API for a post
   */
  fetchAndApplyPostSeo(slug: string): Observable<SeoMetadataDto> {
    this.logger.log('SEO: Fetching post SEO metadata', { slug });
    
    return this.api.get<SeoMetadataDto>(`seo/post/${slug}`).pipe(
      tap(metadata => this.setSeoMetadata(metadata))
    );
  }

  /**
   * Update a single meta tag
   */
  private updateMetaTag(name: string, content: string, attribute: 'name' | 'property' = 'name'): void {
    const selector = attribute === 'name' ? `name="${name}"` : `property="${name}"`;
    
    if (this.meta.getTag(selector)) {
      this.meta.updateTag({ [attribute]: name, content });
    } else {
      this.meta.addTag({ [attribute]: name, content });
    }
  }
}

