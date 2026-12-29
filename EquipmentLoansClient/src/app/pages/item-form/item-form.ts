import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ItemApi } from '../../services/item-api';
import { CategoryApi } from '../../services/category-api';
import { Category } from '../../models/category';
import { ItemInput } from '../../models/item';

@Component({
  selector: 'app-item-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './item-form.html',
  styleUrl: './item-form.css'
})
export class ItemForm implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private itemApi = inject(ItemApi);
  private categoryApi = inject(CategoryApi);

  itemId: number | null = null;          // null = add mode, a number = edit mode
  categories = signal<Category[]>([]);
  loading = signal(false);
  saving = signal(false);
  serverError = signal('');

  statuses = ['Available', 'InRepair', 'Retired'];

  // the form: 6 fields, each with its validators (like the [Required] etc. in ItemInputDto)
  form = this.fb.nonNullable.group({
    name:         ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    serialNumber: ['', [Validators.required, Validators.maxLength(50)]],
    categoryId:   [0,  [Validators.required, Validators.min(1)]],
    purchaseDate: ['', [Validators.required]],
    status:       ['Available', [Validators.required]],
    description:  ['', [Validators.maxLength(500)]]
  });

  ngOnInit(): void {
    // categories for the dropdown
    this.categoryApi.getAll().subscribe(data => this.categories.set(data));

    // is there an id in the URL?  /items/3/edit -> edit mode
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.itemId = Number(idParam);
      this.loading.set(true);

      this.itemApi.getById(this.itemId).subscribe({
        next: item => {
          // fill the form with the existing item
          this.form.patchValue({
            name: item.name,
            serialNumber: item.serialNumber,
            categoryId: item.categoryId,
            purchaseDate: item.purchaseDate,
            status: item.status,
            description: item.description ?? ''
          });
          this.loading.set(false);
        },
        error: () => {
          this.serverError.set('לא הצלחנו לטעון את הפריט');
          this.loading.set(false);
        }
      });
    }
  }

  // true when the field is invalid AND the user already touched it
  isInvalid(field: string): boolean {
    const control = this.form.get(field);
    return !!control && control.invalid && control.touched;
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();      // show the error messages of ALL fields
      return;                            // do not send anything to the server
    }

    this.serverError.set('');
    this.saving.set(true);

    const values = this.form.getRawValue();
    const data: ItemInput = {
      ...values,
      description: values.description.trim() === '' ? null : values.description
    };

    const handlers = {
      next: () => this.router.navigate(['/items']),     // success -> back to the list
      error: (err: any) => {
        this.serverError.set(this.errorText(err));       // e.g. "Serial number ... already exists"
        this.saving.set(false);
      }
    };

    if (this.itemId === null) {
      this.itemApi.create(data).subscribe(handlers);              // POST
    } else {
      this.itemApi.update(this.itemId, data).subscribe(handlers); // PUT
    }
  }

  private errorText(err: any): string {
    if (typeof err.error === 'string') {
      return err.error;                                  // BusinessException message from the BLL
    }
    if (err.error?.errors) {
      return Object.values(err.error.errors).flat().join(' ');   // [Required] etc. from the DTO
    }
    return 'השמירה נכשלה';
  }
}