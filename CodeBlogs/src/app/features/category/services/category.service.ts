import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { AddCategory } from '../../../models/add-category';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CategoryService {

  constructor(private http :HttpClient) { 

  }
  addCategory(model:AddCategory):Observable<void>{
    return this.http.post<void>('https://localhost:7226/api/category/create',model);

  }
   getAllCategories(): Observable<AddCategory[]> {
    return this.http.get<AddCategory[]>('https://localhost:7226/api/category/getallcategory');
  }
  updateCategory(id: number, category: any) {
  return this.http.put(`https://localhost:7226/api/Category`, category);
}
getCategoryById(id: number) {
  return this.http.get<AddCategory>(`https://localhost:7226/api/Category/GetByCatId/${id}`);
}
deleteCategory(id: number) {
  return this.http.delete(`https://localhost:7226/api/Category?id=${id}`);
}



}
