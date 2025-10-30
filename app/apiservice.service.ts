import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Movie } from './model';

@Injectable({
  providedIn: 'root'
})
export class ApiserviceService {
  private baseUrl = 'https://localhost:7256/api'; 

  constructor(private http: HttpClient) {}

  // LOGIN
  login(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/token/login`, data);
  }

  // GET ALL MOVIES
  getAllMovies(): Observable<any[]> {
   const movies= this.http.get<any[]>(`${this.baseUrl}/Main/movies`);
  //  console.log("movies service:",movies.forEach((m)=> console.log(m)));
  
    return movies;
  }

  // CREATE MOVIE
  createMovie(movie: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/Main/movies`, movie);
  }
}
