import { Component, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe, CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../core/auth.service';
import { Project, CreateProjectRequest } from '../../models/project.models';

@Component({
  selector: 'app-projects',
  standalone: true,
  imports: [RouterLink, DatePipe, CurrencyPipe, FormsModule],
  templateUrl: './projects.html',
  styleUrl: './projects.css'
})
export class Projects implements OnInit {
  private readonly apiUrl = 'http://localhost:8080/api/Projects';

  projects = signal<Project[]>([]);
  loading = signal(true);
  error = signal<string | null>(null);

  showCreateForm = signal(false);
  createError = signal<string | null>(null);

  newProject: CreateProjectRequest = {
    title: '',
    description: '',
    budgetMin: 100,
    budgetMax: 1000,
    deadline: ''
  };

  constructor(private http: HttpClient, public auth: AuthService) { }

  ngOnInit(): void {
    this.loadProjects();
  }

  loadProjects(): void {
    this.loading.set(true);
    this.error.set(null);
    this.http.get<Project[]>(this.apiUrl).subscribe({
      next: data => {
        this.projects.set(data);
        this.loading.set(false);
      },
      error: err => {
        this.error.set('Could not load projects.');
        this.loading.set(false);
        console.error(err);
      }
    });
  }

  toggleCreateForm(): void {
    this.showCreateForm.update(v => !v);
    this.createError.set(null);
  }

  createProject(): void {
    this.createError.set(null);

    if (this.newProject.budgetMin > this.newProject.budgetMax) {
      this.createError.set('Budget min must be less than or equal to budget max.');
      return;
    }

    this.http.post<Project>(this.apiUrl, this.newProject).subscribe({
      next: () => {
        this.showCreateForm.set(false);
        this.newProject = { title: '', description: '', budgetMin: 100, budgetMax: 1000, deadline: '' };
        this.loadProjects();
      },
      error: err => {
        console.error(err);
        const msg = err?.error?.title ?? err?.error ?? 'Failed to create project.';
        this.createError.set(typeof msg === 'string' ? msg : 'Failed to create project.');
      }
    });
  }
}
