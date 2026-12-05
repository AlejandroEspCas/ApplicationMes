import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadComponent: () =>
      import('./features/dashboard/dashboard.component').then((m) => m.DashboardComponent)
  },
  {
    path: 'customers',
    loadComponent: () =>
      import('./features/customers/customer-list.component').then((m) => m.CustomerListComponent)
  },
  {
    path: 'customers/new',
    loadComponent: () =>
      import('./features/customers/customer-form.component').then((m) => m.CustomerFormComponent)
  },
  {
    path: 'customers/:id/edit',
    loadComponent: () =>
      import('./features/customers/customer-form.component').then((m) => m.CustomerFormComponent)
  },
  {
    path: 'raw-materials',
    loadComponent: () =>
      import('./features/raw-materials/raw-material-list.component').then(
        (m) => m.RawMaterialListComponent
      )
  },
  {
    path: 'raw-materials/new',
    loadComponent: () =>
      import('./features/raw-materials/raw-material-form.component').then(
        (m) => m.RawMaterialFormComponent
      )
  },
  {
    path: 'raw-materials/:id/edit',
    loadComponent: () =>
      import('./features/raw-materials/raw-material-form.component').then(
        (m) => m.RawMaterialFormComponent
      )
  },
  {
    path: 'wip',
    loadComponent: () => import('./features/wip/wip-list.component').then((m) => m.WipListComponent)
  },
  {
    path: 'wip/new',
    loadComponent: () => import('./features/wip/wip-form.component').then((m) => m.WipFormComponent)
  },
  {
    path: 'wip/:id/edit',
    loadComponent: () => import('./features/wip/wip-form.component').then((m) => m.WipFormComponent)
  },
  {
    path: 'wip/:id/materials',
    loadComponent: () =>
      import('./features/wip/wip-materials.component').then((m) => m.WipMaterialsComponent)
  },
  { path: '**', redirectTo: '' }
];
