import { Routes } from '@angular/router';
import { authGuard, clientGuard, freelancerGuard } from './core/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'projects', pathMatch: 'full' },
  { path: 'projects', loadComponent: () => import('./pages/projects/projects').then(m => m.Projects) },
  { path: 'projects/:id', loadComponent: () => import('./pages/project-detail/project-detail').then(m => m.ProjectDetail) },
  { path: 'my-projects', canActivate: [clientGuard], loadComponent: () => import('./pages/my-projects/my-projects').then(m => m.MyProjects) },
  { path: 'my-proposals', canActivate: [freelancerGuard], loadComponent: () => import('./pages/my-proposals/my-proposals').then(m => m.MyProposals) },
  { path: 'users/:id', loadComponent: () => import('./pages/profile/profile').then(m => m.Profile) },
  { path: 'login', loadComponent: () => import('./pages/login/login').then(m => m.Login) },
  { path: 'register', loadComponent: () => import('./pages/register/register').then(m => m.Register) },
  { path: '**', redirectTo: 'projects' }
];
