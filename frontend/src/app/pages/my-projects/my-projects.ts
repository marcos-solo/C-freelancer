import { Component, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe, CurrencyPipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Project } from '../../models/project.models';

@Component({
  selector: 'app-my-projects',
  standalone: true,
  imports: [RouterLink, DatePipe, CurrencyPipe],
  templateUrl: './my-projects.html',
  styleUrl: './my-projects.css'
})
export class MyProjects implements OnInit {
  private readonly apiUrl = 'http://localhost:8080/api/Projects/mine';

  projects = signal<Project[]>([]);
  loading = signal(true);
  error = signal<string | null>(null);

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.http.get<Project[]>(this.apiUrl).subscribe({
      next: data => { this.projects.set(data); this.loading.set(false); },
      error: err => { this.error.set('Could not load your projects.'); this.loading.set(false); console.error(err); }
    });
  }
}
