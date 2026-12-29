import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ItemApi } from '../../services/item-api';
import { Item } from '../../models/item';

@Component({
  selector: 'app-item-list',
  imports: [RouterLink],
  templateUrl: './item-list.html',
  styleUrl: './item-list.css'
})
export class ItemList implements OnInit {
  private itemApi = inject(ItemApi);

  items = signal<Item[]>([]);
  loading = signal(true);
  error = signal('');
  message = signal('');              // result of delete (success or server error)

  searchText = signal('');           // what the user typed in the search box
  selectedCategory = signal('');     // '' = all categories

  // category names for the dropdown, taken from the items themselves
  categories = computed(() =>
    [...new Set(this.items().map(i => i.categoryName))].sort()
  );

  // the list that is actually shown = items after search + filter
  filteredItems = computed(() => {
    const text = this.searchText().trim().toLowerCase();
    const category = this.selectedCategory();

    return this.items().filter(item =>
      (text === '' ||
        item.name.toLowerCase().includes(text) ||
        item.serialNumber.toLowerCase().includes(text)) &&
      (category === '' || item.categoryName === category)
    );
  });

  ngOnInit(): void {
    this.loadItems();
  }

  loadItems(): void {
    this.loading.set(true);
    this.error.set('');

    this.itemApi.getAll().subscribe({
      next: data => {
        this.items.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('לא הצלחנו לטעון את רשימת הציוד. האם השרת רץ?');
        this.loading.set(false);
      }
    });
  }

  deleteItem(item: Item): void {
    if (!confirm(`למחוק את ${item.name}?`)) {
      return;                        // the user clicked "Cancel"
    }
    this.message.set('');

    this.itemApi.delete(item.itemId).subscribe({
      next: () => {
        // remove it from the list on the screen - no reload needed
        this.items.update(list => list.filter(i => i.itemId !== item.itemId));
        this.message.set(`${item.name} נמחק`);
      },
      error: err => {
        // e.g. 400 "Cannot delete an item that has loan history"
        this.message.set(typeof err.error === 'string' ? err.error : 'המחיקה נכשלה');
      }
    });
  }
}