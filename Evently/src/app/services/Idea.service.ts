import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class IdeaService {
  private apiUrl = 'https://localhost:7029/api/EventIdeas';

  private ideasSubject = new BehaviorSubject<any[]>([]);
  private editSubject = new BehaviorSubject<any>(null);

  ideas$ = this.ideasSubject.asObservable();
  editIdea$ = this.editSubject.asObservable();

  constructor(private http: HttpClient) {}

  loadIdeas() {
    this.http.get<any[]>(this.apiUrl).subscribe(ideas => {
      this.ideasSubject.next(ideas);
    });
  }

  setEditIdea(idea: any) {
    this.editSubject.next(idea);
  }

  addIdea(idea: any) {
    this.http.post(this.apiUrl, idea).subscribe(() => {
      this.loadIdeas();
    });
  }

  deleteIdea(id: any) {
    this.http.delete(`${this.apiUrl}/${id}`).subscribe(() => {
      this.loadIdeas();
    });
  }

  updateIdea(updatedIdea: any) {
    this.http.put(`${this.apiUrl}/${updatedIdea.id}`, updatedIdea).subscribe(() => {
      this.loadIdeas();
    });
  }
}