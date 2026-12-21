const API_BASE = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5080";
const TOKEN_KEY = "tilde_auth_token";
const LOGGED_OUT_KEY = "tilde_logged_out";
export const AUTH_EVENT = "tilde-auth-change";

export type AuthUser = {
  id: string;
  name: string;
  alias: string;
  email: string;
  age: number;
  role: string;
  needsPlacementChoice: boolean;
};

export type AuthResponse = {
  token: string;
  user: AuthUser;
};

export type RegisterResponse = {
  userId: string;
  name: string;
  alias: string;
  email: string;
  age: number;
  message: string;
};

export type SessionResponse = {
  authenticated: boolean;
  user: AuthUser | null;
};

export function getAuthToken(): string | null {
  if (typeof window === "undefined") return null;
  return window.localStorage.getItem(TOKEN_KEY);
}

export function isExplicitlyLoggedOut(): boolean {
  if (typeof window === "undefined") return false;
  return window.localStorage.getItem(LOGGED_OUT_KEY) === "1";
}

export function setAuthToken(token: string) {
  if (typeof window === "undefined") return;
  window.localStorage.setItem(TOKEN_KEY, token);
  window.localStorage.removeItem(LOGGED_OUT_KEY);
  window.dispatchEvent(new Event(AUTH_EVENT));
}

export function clearAuthToken() {
  if (typeof window === "undefined") return;
  window.localStorage.removeItem(TOKEN_KEY);
  window.localStorage.setItem(LOGGED_OUT_KEY, "1");
  window.dispatchEvent(new Event(AUTH_EVENT));
}

async function authFetch<T>(path: string, init?: RequestInit): Promise<T> {
  const token = getAuthToken();
  const response = await fetch(`${API_BASE}${path}`, {
    ...init,
    headers: {
      Accept: "application/json",
      ...(init?.body ? { "Content-Type": "application/json" } : {}),
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...init?.headers,
    },
    cache: "no-store",
  });

  if (!response.ok) {
    let message = `Error ${response.status}`;
    try {
      const problem = (await response.json()) as { detail?: string; title?: string };
      if (problem.detail) message = problem.detail;
      else if (problem.title) message = problem.title;
    } catch {
      // Mantiene el mensaje genérico.
    }
    throw new Error(message);
  }

  return (await response.json()) as T;
}

export const authApi = {
  async getSession(): Promise<SessionResponse> {
    return authFetch<SessionResponse>("/api/v1/auth/session");
  },
  async login(identifier: string, password: string): Promise<AuthResponse> {
    const res = await authFetch<AuthResponse>("/api/v1/auth/login", {
      method: "POST",
      body: JSON.stringify({ identifier, password }),
    });
    setAuthToken(res.token);
    return res;
  },
  async register(
    name: string,
    email: string,
    password: string,
    age: number,
    alias?: string,
  ): Promise<RegisterResponse> {
    return authFetch<RegisterResponse>("/api/v1/auth/register", {
      method: "POST",
      body: JSON.stringify({ name, email, password, age, alias: alias || null }),
    });
  },
  async logout(): Promise<void> {
    try {
      await authFetch<{ ok: boolean }>("/api/v1/auth/logout", { method: "POST" });
    } catch {
      // Si el servidor se reinició, limpia igualmente la sesión local.
    } finally {
      clearAuthToken();
    }
  },
};