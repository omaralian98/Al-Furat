import {BaseEntity} from './BaseEntity';

export interface User extends BaseEntity {
  username: string;
  role?: string;
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  password: string;
}

export interface UpdateUser {
  id: number;
  newUsername?: string;
  newPassword?: string;
  currentPassword?: string;
}

export interface AuthResponse {
  token: string;
  user: User;
}
