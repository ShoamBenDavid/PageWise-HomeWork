import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'blog',
    pathMatch: 'full'
  },
  {
    path: 'blog',
    loadComponent: () => import('./features/blog/blog.component').then(m => m.BlogComponent),
    title: 'בלוג | PageWise'
  },
  {
    path: 'blog/:slug',
    loadComponent: () => import('./features/article/article.component').then(m => m.ArticleComponent)
  },
  {
    path: '**',
    redirectTo: 'blog'
  }
];
