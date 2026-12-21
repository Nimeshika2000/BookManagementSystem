import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { BookService } from './book.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class AppComponent implements OnInit {
  books: any[] = [];
  showEditModal = false;
  showViewModal = false;
  selectedBook: any = { id: 0, title: '', author: '' };

  constructor(private bookService: BookService) {}

  ngOnInit() { this.getBooks(); }

  getBooks() {
    this.bookService.getBooks().subscribe(res => this.books = res);
  }

  openViewModal(book: any) {
    this.selectedBook = book;
    this.showViewModal = true;
  }

  openEditModal(book: any) {
    this.selectedBook = { ...book };
    this.showEditModal = true;
  }

  closeModals() {
    this.showEditModal = false;
    this.showViewModal = false;
  }

  saveChanges() {
    if (this.selectedBook) {
      this.bookService.updateBook(this.selectedBook.id, this.selectedBook).subscribe(() => {
        this.getBooks();
        this.closeModals();
      });
    }
  }

  addBook(title: string, author: string) {
    if (!title || !author) return;
    const newBook = { title, author, isbn: 'N/A', publicationDate: new Date().toISOString() };
    this.bookService.addBook(newBook).subscribe(() => this.getBooks());
  }

  deleteBook(id: number) {
    if(confirm("Are you sure you want to delete this record?")) {
      this.bookService.deleteBook(id).subscribe(() => this.getBooks());
    }
  }
}