import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ItemApi } from '../../services/item-api';
import { Item } from '../../models/item';

@Component({
  selector: 'app-home',
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home implements OnInit {
  private itemApi = inject(ItemApi);

  items = signal<Item[]>([]);
  error = signal('');

  available = computed(() => this.items().filter(i => i.status === 'Available').length);
  inRepair = computed(() => this.items().filter(i => i.status === 'InRepair').length);

  ngOnInit(): void {
    this.itemApi.getAll().subscribe({
      next: data => this.items.set(data),
      error: () => this.error.set('לא הצלחנו לטעון נתונים מהשרת')
    });
  }
}