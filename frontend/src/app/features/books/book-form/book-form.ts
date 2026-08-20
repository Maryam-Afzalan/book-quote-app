import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { BookService } from '../../../core/services/book.service';

@Component({
  selector: 'app-book-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './book-form.html',
})
export class BookForm {
  private fb = inject(FormBuilder);
  private bookService = inject(BookService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  bookId = signal<number | null>(null);
  isEditMode = signal(false);
  loading = signal(false);
  errorMessage = signal<string | null>(null);

  form = this.fb.nonNullable.group({
    title: ['', Validators.required],
    author: ['', Validators.required],
    publishedDate: ['', Validators.required],
  });

  constructor() {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      const id = Number(idParam);
      this.bookId.set(id);
      this.isEditMode.set(true);
      this.loading.set(true);

      this.bookService.getById(id).subscribe({
        next: (book) => {
          this.form.patchValue({
            title: book.title,
            author: book.author,
            publishedDate: book.publishedDate.substring(0, 10),
          });
          this.loading.set(false);
        },
        error: () => {
          this.errorMessage.set('Kunde inte hämta boken.');
          this.loading.set(false);
        },
      });
    }
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.errorMessage.set(null);
    const value = this.form.getRawValue();

    const request$ = this.isEditMode()
      ? this.bookService.update(this.bookId()!, value)
      : this.bookService.create(value);

    request$.subscribe({
      next: () => {
        this.loading.set(false);
        this.router.navigate(['/books']);
      },
      error: () => {
        this.loading.set(false);
        this.errorMessage.set('Kunde inte spara boken. Försök igen.');
      },
    });
  }
}
