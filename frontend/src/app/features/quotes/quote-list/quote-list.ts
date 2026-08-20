import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Quote } from '../../../core/models/quote.model';
import { QuoteService } from '../../../core/services/quote.service';

@Component({
  selector: 'app-quote-list',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './quote-list.html',
})
export class QuoteList {
  private quoteService = inject(QuoteService);
  private fb = inject(FormBuilder);

  quotes = signal<Quote[]>([]);
  loading = signal(true);
  errorMessage = signal<string | null>(null);

  showModal = signal(false);
  editingQuote = signal<Quote | null>(null);
  saving = signal(false);
  quotePendingDelete = signal<Quote | null>(null);

  form = this.fb.nonNullable.group({
    text: ['', [Validators.required, Validators.maxLength(500)]],
    author: [''],
  });

  constructor() {
    this.loadQuotes();
  }

  loadQuotes(): void {
    this.loading.set(true);
    this.quoteService.getAll().subscribe({
      next: (quotes) => {
        this.quotes.set(quotes);
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Kunde inte hämta citat.');
        this.loading.set(false);
      },
    });
  }

  openAddModal(): void {
    this.editingQuote.set(null);
    this.form.reset({ text: '', author: '' });
    this.showModal.set(true);
  }

  openEditModal(quote: Quote): void {
    this.editingQuote.set(quote);
    this.form.reset({ text: quote.text, author: quote.author ?? '' });
    this.showModal.set(true);
  }

  closeModal(): void {
    this.showModal.set(false);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    const value = this.form.getRawValue();
    const editing = this.editingQuote();

    const request$ = editing
      ? this.quoteService.update(editing.id, value)
      : this.quoteService.create(value);

    request$.subscribe({
      next: (quote) => {
        if (editing) {
          this.quotes.update((list) => list.map((q) => (q.id === quote.id ? quote : q)));
        } else {
          this.quotes.update((list) => [quote, ...list]);
        }
        this.saving.set(false);
        this.showModal.set(false);
      },
      error: () => {
        this.saving.set(false);
        this.errorMessage.set('Kunde inte spara citatet.');
      },
    });
  }

  confirmDelete(quote: Quote): void {
    this.quotePendingDelete.set(quote);
  }

  cancelDelete(): void {
    this.quotePendingDelete.set(null);
  }

  deleteConfirmed(): void {
    const quote = this.quotePendingDelete();
    if (!quote) return;

    this.quoteService.delete(quote.id).subscribe({
      next: () => {
        this.quotes.update((list) => list.filter((q) => q.id !== quote.id));
        this.quotePendingDelete.set(null);
      },
      error: () => {
        this.errorMessage.set('Kunde inte ta bort citatet.');
        this.quotePendingDelete.set(null);
      },
    });
  }
}
