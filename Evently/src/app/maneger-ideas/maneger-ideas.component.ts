import { Component } from '@angular/core';
import { FormIdeasComponent } from '../form-ideas/form-ideas.component';
import { TableIdeasComponent } from '../table-ideas/table-ideas.component';

@Component({
  selector: 'app-maneger-ideas',
  imports: [FormIdeasComponent, TableIdeasComponent],
  templateUrl: './maneger-ideas.component.html',
  styleUrl: './maneger-ideas.component.css'
})
export class ManegerIdeasComponent {

}
