import { Component, OnInit, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { DatePipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { UserProfile, Review } from '../../models/project.models';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './profile.html',
  styleUrl: './profile.css'
})
export class Profile implements OnInit {
  private readonly apiBase = 'http://localhost:8080/api';

  userId = '';
  profile = signal<UserProfile | null>(null);
  reviews = signal<Review[]>([]);
  loading = signal(true);
  error = signal<string | null>(null);

  constructor(private route: ActivatedRoute, private http: HttpClient) { }

  ngOnInit(): void {
    this.userId = this.route.snapshot.paramMap.get('id') ?? '';
    this.http.get<UserProfile>(`${this.apiBase}/Users/${this.userId}`).subscribe({
      next: p => { this.profile.set(p); this.loading.set(false); },
      error: err => {
        this.error.set(err?.status === 404 ? 'User not found.' : 'Could not load profile.');
        this.loading.set(false);
      }
    });
    this.http.get<Review[]>(`${this.apiBase}/Reviews/user/${this.userId}`).subscribe({
      next: list => this.reviews.set(list),
      error: err => console.error(err)
    });
  }
}
