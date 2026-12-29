import { Routes } from '@angular/router';
import { Home } from './pages/home/home';
import { ItemList } from './pages/item-list/item-list';
import { ItemDetails } from './pages/item-details/item-details';
import { ItemForm } from './pages/item-form/item-form';
import { NotFound } from './pages/not-found/not-found';
import { Loans } from './pages/loans/loans';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'items', component: ItemList },
  { path: 'items/new', component: ItemForm },
  { path: 'items/:id', component: ItemDetails },
  { path: 'items/:id/edit', component: ItemForm },
    { path: 'loans', component: Loans },
  { path: '**', component: NotFound }
];