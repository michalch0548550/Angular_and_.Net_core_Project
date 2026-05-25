import { Component } from '@angular/core';
import { IdeaService } from '../services/Idea.service'
import { NgFor, AsyncPipe } from '@angular/common';

@Component({
  selector: 'app-table-ideas',
  imports: [NgFor, AsyncPipe],
  templateUrl: './table-ideas.component.html',
  styleUrl: './table-ideas.component.css'
})
export class TableIdeasComponent {

  ideas$: any;

  constructor(private ideaService: IdeaService) {
    this.ideas$ = ideaService.ideas$;
  }

  onDelete(id: any) {
    if(confirm("האם למחוק רעיון זה?")) {
      this.ideaService.deleteIdea(id);
    }
  }

  onEdit(idea: any) {
    this.ideaService.setEditIdea(idea);
  }
}

