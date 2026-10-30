import { Routes } from '@angular/router';
import { authGuard, guestGuard, permissionGuard } from './core/auth/auth.guards';
import { Permissions as P } from './core/auth/permissions';

const placeholder = () => import('./features/placeholder/placeholder-page').then((m) => m.PlaceholderPage);

export const routes: Routes = [
  // The public home page arrives in Phase 7; until then the app starts at sign-in.
  { path: '', pathMatch: 'full', redirectTo: 'login' },
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/login/login').then((m) => m.LoginPage),
  },
  {
    path: 'app',
    canActivate: [authGuard],
    canActivateChild: [authGuard],
    loadComponent: () => import('./core/layout/shell/shell').then((m) => m.Shell),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      {
        path: 'dashboard',
        loadComponent: () => import('./features/dashboard/dashboard').then((m) => m.DashboardPage),
      },
      {
        path: 'villagers',
        canActivate: [permissionGuard],
        data: { permissions: [P.VillagersView] },
        loadComponent: () => import('./features/villagers/villager-list/villager-list').then((m) => m.VillagerListPage),
      },
      {
        path: 'villagers/new',
        canActivate: [permissionGuard],
        data: { permissions: [P.VillagersCreate] },
        loadComponent: () =>
          import('./features/villagers/register-family/register-family').then((m) => m.RegisterFamilyPage),
      },
      {
        path: 'villagers/:id',
        canActivate: [permissionGuard],
        data: { permissions: [P.VillagersView] },
        loadComponent: () =>
          import('./features/villagers/villager-profile/villager-profile').then((m) => m.VillagerProfilePage),
      },
      {
        path: 'eligibility',
        canActivate: [permissionGuard],
        data: { permissions: [P.EligibilityRun], titleKey: 'menu.eligibility', phase: 5 },
        loadComponent: placeholder,
      },
      {
        path: 'applications',
        canActivate: [permissionGuard],
        data: { permissions: [P.ApplicationsCreate, P.ApplicationsUpdate], titleKey: 'menu.applications', phase: 6 },
        loadComponent: placeholder,
      },
      {
        path: 'verification',
        canActivate: [permissionGuard],
        data: { permissions: [P.DocumentsVerify] },
        loadComponent: () =>
          import('./features/documents/verification-queue/verification-queue').then((m) => m.VerificationQueuePage),
      },
      {
        path: 'reports',
        canActivate: [permissionGuard],
        data: { permissions: [P.ReportsViewOwn, P.ReportsViewAll], titleKey: 'menu.reports', phase: 8 },
        loadComponent: placeholder,
      },
      {
        path: 'admin/schemes',
        canActivate: [permissionGuard],
        data: { permissions: [P.SchemesManage], titleKey: 'menu.admin-schemes', phase: 5 },
        loadComponent: placeholder,
      },
      {
        path: 'admin/users',
        canActivate: [permissionGuard],
        data: { permissions: [P.UsersManage], titleKey: 'menu.admin-users' },
        loadComponent: placeholder,
      },
      {
        path: 'forbidden',
        loadComponent: () => import('./features/forbidden/forbidden-page').then((m) => m.ForbiddenPage),
      },
    ],
  },
  { path: '**', redirectTo: 'login' },
];
