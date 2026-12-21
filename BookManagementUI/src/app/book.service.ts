import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class BookService {

  private apiUrl = 'https://localhost:7076/api/Books'; 

  constructor(private http: HttpClient) { }

  getBooks(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  addBook(book: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, book);
  }

  deleteBook(id: number): Observable<any> {

    return this.http.delete(`${this.apiUrl}/${id}`);
  }

   updateBook(id: number, book: any) {
  return this.http.put(`${this.apiUrl}/${id}`, book);
}

}