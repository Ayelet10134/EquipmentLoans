import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { LoanApi } from '../../services/loan-api';
import { ItemApi } from '../../services/item-api';
import { MemberApi } from '../../services/member-api';
import { Loan } from '../../models/loan';
import { Item } from '../../models/item';
import { Member } from '../../models/member';

@Component({
  selector: 'app-loans',
  imports: [ReactiveFormsModule, DatePipe],
  templateUrl: './loans.html',
  styleUrl: './loans.css'
})
export class Loans implements OnInit {
  private fb = inject(FormBuilder);
  private loanApi = inject(LoanApi);
  private itemApi = inject(ItemApi);
  private memberApi = inject(MemberApi);

  loans = signal<Loan[]>([]);
  items = signal<Item[]>([]);
  members = signal<Member[]>([]);
  loading = signal(true);
  error = signal('');
  message = signal('');
  saving = signal(false);

  today = new Date().toLocaleDateString('sv-SE');   // today as "2026-12-17"

  form = this.fb.nonNullable.group({
    itemId:   [0,  [Validators.min(1)]],
    memberId: [0,  [Validators.min(1)]],
    dueDate:  ['', [Validators.required]]
  });

  ngOnInit(): void {
    this.itemApi.getAll().subscribe(data => this.items.set(data));
    this.memberApi.getAll().subscribe(data => this.members.set(data));

    this.loanApi.getAll().subscribe({
      next: data => {
        this.loans.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('לא הצלחנו לטעון את ההשאלות. האם השרת רץ?');
        this.loading.set(false);
      }
    });
  }

  isOverdue(loan: Loan): boolean {
    return loan.returnDate === null && loan.dueDate < this.today;
  }

  createLoan(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.message.set('');
    this.saving.set(true);

    this.loanApi.create(this.form.getRawValue()).subscribe({
      next: loan => {
        this.loans.update(list => [loan, ...list]);          // add to the top of the table
        this.message.set(`${loan.itemName} הושאל ל-${loan.memberName}`);
        this.form.reset();
        this.saving.set(false);
      },
      error: err => {
        // one of the 7 checks of CreateLoanAsync failed
        this.message.set(typeof err.error === 'string' ? err.error : 'ההשאלה נכשלה');
        this.saving.set(false);
      }
    });
  }

  returnLoan(loan: Loan): void {
    this.message.set('');

    this.loanApi.returnLoan(loan.loanId).subscribe({
      next: () => {
        // update only this row - no reload
        this.loans.update(list =>
          list.map(l => l.loanId === loan.loanId ? { ...l, returnDate: this.today } : l)
        );
        this.message.set(`${loan.itemName} הוחזר`);
      },
      error: err => this.message.set(typeof err.error === 'string' ? err.error : 'ההחזרה נכשלה')
    });
  }
}