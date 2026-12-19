import { Component, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { DatePipe, CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../core/auth.service';
import { Project, Proposal, CreateProposalRequest } from '../../models/project.models';

@Component({
  selector: 'app-project-detail',
  standalone: true,
  imports: [RouterLink, DatePipe, CurrencyPipe, FormsModule],
  templateUrl: './project-detail.html',
  styleUrl: './project-detail.css'
})
export class ProjectDetail implements OnInit {
  private readonly apiBase = 'http://localhost:8080/api';

  projectId = 0;
  project = signal<Project | null>(null);
  proposals = signal<Proposal[]>([]);
  loading = signal(true);
  error = signal<string | null>(null);
  actionError = signal<string | null>(null);

  newProposal: CreateProposalRequest = { amount: 100, coverNote: '' };
  submitting = signal(false);

  // Review form state
  reviewRating = 5;
  reviewComment = '';
  reviewSubmitting = signal(false);
  reviewMessage = signal<string | null>(null);
  hasReviewed = signal(false);

  constructor(
    private route: ActivatedRoute,
    private http: HttpClient,
    public auth: AuthService
  ) { }

  ngOnInit(): void {
    this.projectId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadProject();
  }

  loadProject(): void {
    this.loading.set(true);
    this.error.set(null);

    this.http.get<Project>(`${this.apiBase}/Projects/${this.projectId}`).subscribe({
      next: p => {
        this.project.set(p);
        this.loading.set(false);
        // If the current user owns this project, load proposals
        if (this.isOwner()) {
          this.loadProposals();
        }
      },
      error: err => {
        this.error.set(err?.status === 404 ? 'Project not found.' : 'Could not load project.');
        this.loading.set(false);
      }
    });
  }

  loadProposals(): void {
    this.http.get<Proposal[]>(`${this.apiBase}/Projects/${this.projectId}/proposals`).subscribe({
      next: list => this.proposals.set(list),
      error: err => console.error('Could not load proposals', err)
    });
  }

  isOwner(): boolean {
    const p = this.project();
    return !!p && this.auth.userId() === p.clientId;
  }

  canPropose(): boolean {
    return this.auth.role() === 'Freelancer' && this.project()?.status === 'Open';
  }

  canComplete(): boolean {
    return this.isOwner() && this.project()?.status === 'InProgress';
  }

  submitProposal(): void {
    this.actionError.set(null);
    this.submitting.set(true);

    this.http.post(`${this.apiBase}/projects/${this.projectId}/Proposals`, this.newProposal).subscribe({
      next: () => {
        this.submitting.set(false);
        this.newProposal = { amount: 100, coverNote: '' };
        this.loadProject();
        alert('Proposal submitted.');
      },
      error: err => {
        this.submitting.set(false);
        this.actionError.set(err?.error ?? 'Failed to submit proposal.');
      }
    });
  }

  acceptProposal(proposalId: number): void {
    this.actionError.set(null);
    this.http.post(`${this.apiBase}/projects/${this.projectId}/Proposals/${proposalId}/accept`, {}).subscribe({
      next: () => {
        this.loadProject();
        this.loadProposals();
      },
      error: err => this.actionError.set(err?.error ?? 'Failed to accept proposal.')
    });
  }

  completeProject(): void {
    this.actionError.set(null);
    this.http.post(`${this.apiBase}/Projects/${this.projectId}/complete`, {}).subscribe({
      next: () => this.loadProject(),
      error: err => this.actionError.set(err?.error ?? 'Failed to complete project.')
    });
  }

  // ---- Review logic ----

  canReview(): boolean {
    const p = this.project();
    if (!p || p.status !== 'Completed') return false;
    const uid = this.auth.userId();
    return uid === p.clientId || uid === p.acceptedFreelancerId;
  }

  /** The person this reviewer should review (the other party) */
  reviewTargetId(): string | null {
    const p = this.project();
    if (!p) return null;
    return this.auth.userId() === p.clientId
      ? (p.acceptedFreelancerId ?? null)
      : p.clientId;
  }

  reviewTargetName(): string {
    const p = this.project();
    if (!p) return '';
    return this.auth.userId() === p.clientId
      ? (p.acceptedFreelancerName ?? 'the freelancer')
      : p.clientName;
  }

  submitReview(): void {
    const target = this.reviewTargetId();
    if (!target) return;
    this.reviewSubmitting.set(true);
    this.reviewMessage.set(null);

    this.http.post(`${this.apiBase}/Reviews`, {
      projectId: this.projectId,
      revieweeId: target,
      rating: this.reviewRating,
      comment: this.reviewComment
    }).subscribe({
      next: () => {
        this.reviewSubmitting.set(false);
        this.hasReviewed.set(true);
        this.reviewMessage.set('Review submitted. Thank you!');
      },
      error: err => {
        this.reviewSubmitting.set(false);
        const msg = err?.error;
        this.reviewMessage.set(typeof msg === 'string' ? msg : 'Failed to submit review.');
      }
    });
  }
}
