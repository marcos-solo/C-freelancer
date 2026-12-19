import { Component, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DatePipe, CurrencyPipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { MyProposal } from '../../models/project.models';

@Component({
  selector: 'app-my-proposals',
  standalone: true,
  imports: [RouterLink, DatePipe, CurrencyPipe],
  templateUrl: './my-proposals.html',
  styleUrl: './my-proposals.css'
})
export class MyProposals implements OnInit {
  private readonly apiUrl = 'http://localhost:8080/api/proposals/mine';

  proposals = signal<MyProposal[]>([]);
  loading = signal(true);
  error = signal<string | null>(null);

  constructor(private http: HttpClient) { }

  ngOnInit(): void {
    this.http.get<MyProposal[]>(this.apiUrl).subscribe({
      next: data => { this.proposals.set(data); this.loading.set(false); },
      error: err => { this.error.set('Could not load your proposals.'); this.loading.set(false); console.error(err); }
    });
  }
}
