import { Component } from '@angular/core';
import { ManegerIdeasComponent } from './maneger-ideas/maneger-ideas.component';

@Component({
  selector: 'app-root',
  imports: [ManegerIdeasComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'Evently';
}
