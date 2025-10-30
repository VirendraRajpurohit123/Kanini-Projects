import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { ApiserviceService } from '../../apiservice.service';
import { Movie } from '../../model';

@Component({
  selector: 'app-movies',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './movies.component.html',
  styleUrls: ['./movies.component.css']
})
export class MoviesComponent implements OnInit {
  movies: any[] = [];
  role = localStorage.getItem('role');

  constructor(private service: ApiserviceService, private router: Router) {}

  ngOnInit(): void {
    this.service.getAllMovies().subscribe((data: any[]) => {
      this.movies = data;
      console.log('Movies fetched:', this.movies);
    });
  }

  logout() {
    localStorage.clear();
    this.router.navigate(['/']);
  }

  goToCreateMovie() {
    this.router.navigate(['/create-movie']);
  }
}
