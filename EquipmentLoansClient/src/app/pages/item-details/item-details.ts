import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { DatePipe } from '@angular/common';
import { ItemApi } from '../../services/item-api';
import { Item } from '../../models/item';

@Component({
  selector: 'app-item-details',
  imports: [RouterLink, DatePipe],
  templateUrl: './item-details.html',
  styleUrl: './item-details.css'
})
export class ItemDetails implements OnInit {
  private route = inject(ActivatedRoute);     // info about the current URL
  private itemApi = inject(ItemApi);

  item = signal<Item | null>(null);          // null = not loaded yet
  loading = signal(true);
  error = signal('');

  ngOnInit(): void {
    // the ":id" part of the URL  ->  /items/3  ->  3
    const id = Number(this.route.snapshot.paramMap.get('id'));

    this.itemApi.getById(id).subscribe({
      next: data => {
        this.item.set(data);
        this.loading.set(false);
      },
      error: err => {
        // 404 from the server = there is no item with this id
        this.error.set(err.status === 404 ? 'הפריט לא נמצא' : 'לא הצלחנו לטעון את הפריט');
        this.loading.set(false);
      }
    });
  }
}