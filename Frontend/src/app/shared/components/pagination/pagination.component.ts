import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

/**
 * Pagination Component
 * Displays page navigation with numbered pages in groups of 5
 * Arrows navigate between groups (1-5, 6-10, 11-15, 16-20)
 */
@Component({
  selector: 'app-pagination',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './pagination.component.html',
  styleUrl: './pagination.component.scss'
})
export class PaginationComponent {
  @Input() currentPage: number = 1;
  @Input() totalPages: number = 20;
  @Input() pagesPerGroup: number = 5;
  @Input() maxPages: number = 20;
  
  @Output() pageChange = new EventEmitter<number>();

  /**
   * Get current group index (0-based)
   * Group 0: pages 1-5, Group 1: pages 6-10, etc.
   */
  get currentGroup(): number {
    return Math.floor((this.currentPage - 1) / this.pagesPerGroup);
  }

  /**
   * Get total number of groups
   */
  get totalGroups(): number {
    const effectiveTotal = Math.min(this.totalPages, this.maxPages);
    return Math.ceil(effectiveTotal / this.pagesPerGroup);
  }

  /**
   * Get array of page numbers to display for current group
   */
  get visiblePages(): number[] {
    const pages: number[] = [];
    const effectiveTotal = Math.min(this.totalPages, this.maxPages);
    const start = this.currentGroup * this.pagesPerGroup + 1;
    const end = Math.min(start + this.pagesPerGroup - 1, effectiveTotal);
    
    for (let i = start; i <= end; i++) {
      pages.push(i);
    }
    
    return pages;
  }

  /**
   * Check if previous group arrow should be visible
   */
  get hasPreviousGroup(): boolean {
    return this.currentGroup > 0;
  }

  /**
   * Check if next group arrow should be visible
   */
  get hasNextGroup(): boolean {
    return this.currentGroup < this.totalGroups - 1;
  }

  /**
   * Navigate to specific page
   */
  goToPage(page: number): void {
    const effectiveTotal = Math.min(this.totalPages, this.maxPages);
    if (page !== this.currentPage && page >= 1 && page <= effectiveTotal) {
      this.pageChange.emit(page);
    }
  }

  /**
   * Navigate to previous group (jump 5 pages back)
   */
  previousGroup(): void {
    if (this.hasPreviousGroup) {
      const newGroup = this.currentGroup - 1;
      const firstPageOfGroup = newGroup * this.pagesPerGroup + 1;
      this.goToPage(firstPageOfGroup);
    }
  }

  /**
   * Navigate to next group (jump 5 pages forward)
   */
  nextGroup(): void {
    if (this.hasNextGroup) {
      const newGroup = this.currentGroup + 1;
      const firstPageOfGroup = newGroup * this.pagesPerGroup + 1;
      this.goToPage(firstPageOfGroup);
    }
  }
}

