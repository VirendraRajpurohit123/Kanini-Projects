import { Routes } from '@angular/router';
import { LoginComponent } from './pages/login/login.component';
import { MoviesComponent } from './pages/movies/movies.component';
import { CreateMovieComponent } from './pages/create-movie/create-movie.component';
import { authgGuard } from './guards/auth.guard';
import { roleGuard } from './guards/role.guard';


export const routes: Routes = [
  { path: '', component: LoginComponent },
  { path: 'movies', component: MoviesComponent, canActivate: [authgGuard, roleGuard], data: { role: 'Admin' } },
  { path: 'create-movie', component: CreateMovieComponent, canActivate: [authgGuard, roleGuard], data: { role: 'Admin' } }
];
