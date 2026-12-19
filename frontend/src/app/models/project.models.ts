export interface Project {
  id: number;
  title: string;
  description: string;
  budgetMin: number;
  budgetMax: number;
  deadline: string;
  status: string;
  clientId: string;
  clientName: string;
  acceptedFreelancerId?: string | null;
  acceptedFreelancerName?: string | null;
}

export interface CreateProjectRequest {
  title: string;
  description: string;
  budgetMin: number;
  budgetMax: number;
  deadline: string;
}

export interface Proposal {
  id: number;
  projectId: number;
  freelancerId: string;
  freelancerName: string;
  amount: number;
  coverNote: string;
  status: string;
}

export interface CreateProposalRequest {
  amount: number;
  coverNote: string;
}

export interface MyProposal {
  id: number;
  projectId: number;
  projectTitle: string;
  projectStatus: string;
  amount: number;
  coverNote: string;
  status: string;
  createdAt: string;
}

export interface UserProfile {
  id: string;
  displayName: string;
  headline: string;
  role: string;
  averageRating: number;
  reviewCount: number;
}

export interface Review {
  id: number;
  projectId: number;
  rating: number;
  comment: string;
  createdAt: string;
}
