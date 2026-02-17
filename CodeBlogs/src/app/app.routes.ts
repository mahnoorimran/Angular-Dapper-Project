import { Routes } from '@angular/router';
import { CategoriesListComponent } from './features/category/categories-list/categories-list.component';
import { AddCategoryComponent } from './features/category/add-category/add-category.component';
import { LoginComponent } from './features/login/login/login.component';
import { AuthGuard } from './core/guard/auth.guard';
import { UnauthorizedComponent } from './features/login/unauthorized/unauthorized.component';
import { UserCategoriesListComponent } from './features/category/user-categories-list/user-categories-list.component';
import { HomeComponent } from './features/home/home.component';
import { CanDeactivateGuard } from './core/guard/deactive.guard';

export const routes: Routes = [
     { path: 'login', component: LoginComponent },
  { path: 'unauthorized', component: UnauthorizedComponent }, // ✅ This is required

  {
    path: 'admin/categories',
    component: CategoriesListComponent,
    canActivate: [AuthGuard],
    data: { roles: ['Admin'] }
  },
  {
    path: 'user/categories',
    component:UserCategoriesListComponent,
    canActivate: [AuthGuard],
    data: { roles: ['User'] } // Only User can access
  },

  
    {
        path:"admin/categories/add-category",
        component:AddCategoryComponent,
        canDeactivate: [CanDeactivateGuard]
    },
    {
      path: 'admin/categories/edit-category/:id',
      component: AddCategoryComponent,
      canDeactivate: [CanDeactivateGuard]
    },

    {
  path: 'home',
  component:HomeComponent,
  canActivate: [AuthGuard],
  data: { roles: ['Admin', 'User', 'Visitor'] } // ✅ Allow all roles including Visitor
},

    

  { path: '**', redirectTo: 'login' }
     

 
];
