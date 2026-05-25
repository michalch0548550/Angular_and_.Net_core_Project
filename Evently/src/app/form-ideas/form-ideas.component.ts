import { Component } from '@angular/core';
import { NgIf } from '@angular/common';
import { AbstractControl, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { IdeaService } from '../services/Idea.service';

@Component({
  selector: 'app-form-ideas',
  imports: [ReactiveFormsModule, NgIf],
  templateUrl: './form-ideas.component.html',
  styleUrl: './form-ideas.component.css'
})
export class FormIdeasComponent {

  myForm: FormGroup;
  private ideasList: any[] = [];
  editingId: any = null;

  constructor(private ideaService: IdeaService) {
    ideaService.ideas$.subscribe(ideas => this.ideasList = ideas);
    this.myForm = new FormGroup({
      Name: new FormControl('', [Validators.required, Validators.minLength(3), this.uniqueNameValidator.bind(this)]),
      id: new FormControl('', [Validators.required, this.uniqueIdValidator.bind(this)]),
      targetAudience: new FormControl('', Validators.required),
      activityType: new FormControl('', Validators.required),
      duration: new FormControl('', [Validators.required, Validators.min(1)]),
      status: new FormControl('pending')
    });
    ideaService.editIdea$.subscribe(idea => {
      if (idea) {
        this.editingId = idea.id;
        this.myForm.patchValue(idea);
        this.myForm.controls['id'].disable();
      }
    });
  }

  onSubmit() {
    if (this.myForm.valid) {
      if (this.editingId) {
        this.ideaService.updateIdea({ ...this.myForm.value, id: this.editingId });
        this.editingId = null;
        this.myForm.controls['id'].enable();
      } else {
        this.ideaService.addIdea(this.myForm.value);
      }
      this.myForm.reset({ status: 'pending' });
    }
  }

  uniqueNameValidator(control: AbstractControl) {
    return this.ideasList.find(i => i.Name === control.value) ? { notUnique: true } : null;
  }

  uniqueIdValidator(control: AbstractControl) {
    return this.ideasList.find(i => i.id === control.value) ? { notUnique: true } : null;
  }
}
