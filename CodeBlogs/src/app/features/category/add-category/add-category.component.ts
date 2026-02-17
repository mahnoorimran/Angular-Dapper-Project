import { Component, ViewChild } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { AddCategory } from '../../../models/add-category';
import { CategoryService } from '../services/category.service';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-add-category',
  imports: [FormsModule],
  templateUrl: './add-category.component.html',
  styleUrl: './add-category.component.css'
})
export class AddCategoryComponent {

  @ViewChild('form') form!: NgForm
  model: AddCategory = { name: '' };
  categoryId: number | null = null;
  isEditMode: boolean = false;
  
  constructor(private categoryService:CategoryService,
    private route: ActivatedRoute,
    private router: Router
   ) {}

   ngOnInit(): void {
    this.route.params.subscribe(params => {
      if (params['id']) {
        this.isEditMode = true;
        this.categoryId = +params['id'];
        this.loadCategory(this.categoryId);
      }
    });
  }
  

 

  canDeactivate(): boolean {
    return this.form?.pristine || confirm('You have unsaved changes! Do you really want to leave?');
  }

  loadCategory(id: number) {
    this.categoryService.getCategoryById(id).subscribe({
      next: (category) => {
        this.model = category;
      }
    });
  }

  onFormSubmit() {
    if (this.isEditMode && this.categoryId) {
      // Edit
      this.categoryService.updateCategory(this.categoryId, this.model).subscribe({
        next: () => {
          alert('Category updated successfully!');
          this.form.resetForm();
          this.router.navigate(['/admin/categories']);
        }
      });
    } else {
      // Add
      this.categoryService.addCategory(this.model).subscribe({
        next: () => {
          alert('Category added successfully!');
          this.form.resetForm();
          this.router.navigate(['/admin/categories']);
        }
      });
    }

  }

}
