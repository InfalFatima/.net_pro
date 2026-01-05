import { Routes } from '@angular/router';
import { Home } from './home/home';
import { About } from './about/about';
import { Notfound } from './notfound/notfound';

export const routes: Routes = [
 { path: '', redirectTo: 'home', pathMatch: 'full' },   // 👈 DEFAULT ROUTE
  { path: 'home', component: Home },
  { path: 'about', component: About },
  { path: '**', component: Notfound }  
];
