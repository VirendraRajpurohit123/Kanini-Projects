
export interface LoginRequest {
  username: string;
  password: string;
}

export interface Movie {
  id?: number;
  title: string;
  description?: string;
  year?: number;
}
