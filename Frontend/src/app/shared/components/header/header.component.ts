import { Component, Input, HostListener } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { UserHeaderDto } from '../../../core/models/blog.models';

/**
 * Header Component
 * Displays site logo, navigation, and user actions
 * Hides on scroll down, shows on scroll up
 */
@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
export class HeaderComponent {
  @Input() userData: UserHeaderDto | null = null;

  readonly navLinks = [
    { label: 'Page A', path: '/page-a' },
    { label: 'Page B', path: '/page-b' },
    { label: 'Page C', path: '/page-c' }
  ];

  isHidden = false;
  private lastScrollTop = 0;
  private scrollThreshold = 50; // Minimum scroll before hiding

  @HostListener('window:scroll', [])
  onWindowScroll(): void {
    const currentScrollTop = window.pageYOffset || document.documentElement.scrollTop;
    
    // Only hide/show after passing threshold
    if (currentScrollTop > this.scrollThreshold) {
      // Scrolling down - hide header
      if (currentScrollTop > this.lastScrollTop) {
        this.isHidden = true;
      } 
      // Scrolling up - show header
      else {
        this.isHidden = false;
      }
    } else {
      // At top of page - always show header
      this.isHidden = false;
    }
    
    this.lastScrollTop = currentScrollTop;
  }
}

