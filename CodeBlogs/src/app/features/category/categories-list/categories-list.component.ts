import { Component } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { CategoryService } from '../services/category.service';
import { AddCategory } from '../../../models/add-category';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../login/service/auth.service';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-categories-list',
  imports: [RouterModule,CommonModule],
  templateUrl: './categories-list.component.html',
  styleUrl: './categories-list.component.css'
})
export class CategoriesListComponent {
  categories: AddCategory[] = [];
  constructor(private categoryService:CategoryService,
    private authService: AuthService,private router: Router,
    private changedetect:ChangeDetectorRef
  ) {
    
    
  }
   ngOnInit(): void {
    this.getCategories();
  }
   isAdmin() {
    return this.authService.getUserRole() === 'Admin';
  }

  getCategories(): void {
    this.categoryService.getAllCategories().subscribe({
      next: (data) => {
        this.categories = data;
      },
      error: (err) => {
        console.error('Error fetching categories:', err);
      }
    });
  }
  editCategory(category: AddCategory) {
  console.log('Edit clicked for:', category);
  this.router.navigate(['/admin/categories/edit-category', category.id]);
}

deleteCategory(category: AddCategory) {
  if (confirm(`Are you sure you want to delete category "${category.name}"?`)) {
    this.categoryService.deleteCategory(category.id!).subscribe({
      next: () => {
        // Remove the category from the list without reloading
        this.categories = this.categories.filter(c => c.id !== category.id);
       
        this.getCategories();
        
      },
      error: (err) => {
        console.error('Error deleting category:', err);
      }
    });
  }
}



}
