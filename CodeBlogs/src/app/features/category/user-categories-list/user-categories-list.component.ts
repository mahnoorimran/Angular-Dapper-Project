import { Component } from '@angular/core';
import { AddCategory } from '../../../models/add-category';
import { CategoryService } from '../services/category.service';
import { AuthService } from '../../login/service/auth.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-user-categories-list',
  imports: [CommonModule],
  templateUrl: './user-categories-list.component.html',
  styleUrl: './user-categories-list.component.css'
})
export class UserCategoriesListComponent {
    categories: AddCategory[] = [];
    constructor(private categoryService:CategoryService,private authService: AuthService) {
      
      
    }
     ngOnInit(): void {
      this.getCategories();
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
   
}
