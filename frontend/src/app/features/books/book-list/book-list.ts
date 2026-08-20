import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Book } from '../../../core/models/book.model';
import { BookService } from '../../../core/services/book.service';

@Component({
  selector: 'app-book-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './book-list.html',
})
export class BookList {
  private bookService = inject(BookService);

  books = signal<Book[]>([]);
  loading = signal(true);
  errorMessage = signal<string | null>(null);
  bookPendingDelete = signal<Book | null>(null);

  constructor() {
    this.loadBooks();
  }

  loadBooks(): void {
    this.loading.set(true);
    this.bookService.getAll().subscribe({
      next: (books) => {
        this.books.set(books);
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Kunde inte hämta böcker.');
        this.loading.set(false);
      },
    });
  }

  confirmDelete(book: Book): void {
    this.bookPendingDelete.set(book);
  }

  cancelDelete(): void {
    this.bookPendingDelete.set(null);
  }

  deleteConfirmed(): void {
    const book = this.bookPendingDelete();
    if (!book) return;

    this.bookService.delete(book.id).subscribe({
      next: () => {
        this.books.update((list) => list.filter((b) => b.id !== book.id));
        this.bookPendingDelete.set(null);
      },
      error: () => {
        this.errorMessage.set('Kunde inte ta bort boken.');
        this.bookPendingDelete.set(null);
      },
    });
  }
}
