export interface LoginRequest {
  username: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
  displayName: string;
  role: 'Client' | 'Freelancer';
}

export interface AuthResponse {
  token: string;
  userId: string;
  username: string;
  role: 'Client' | 'Freelancer';
}
