import { Component } from '@angular/core';
import { ApiserviceService } from '../../apiservice.service';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-create-movie',
  imports: [CommonModule, FormsModule],
  templateUrl: './create-movie.component.html',
  styleUrl: './create-movie.component.css'
})
export class CreateMovieComponent {
  title = '';
  genre = '';
  description = '';

  constructor(private service: ApiserviceService, private router: Router) {}

  createMovie() {
    const movie = {
      title: this.title,
      genre: this.genre,
      description: this.description
    };

    this.service.createMovie(movie).subscribe({
      next: () => {
        alert('Movie created successfully!');
        this.router.navigate(['/movies']);
      },
      error: (err) => console.error(err)
    });
  }
}
