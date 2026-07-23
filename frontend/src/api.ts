import type {
  Comment,
  CreateTicketRequest,
  Ticket,
  TicketStatus,
  UpdateTicketRequest,
  User,
} from './types';

const API_BASE = import.meta.env.VITE_API_URL ?? '';

async function handleResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    let message = `Request failed (${response.status})`;
    try {
      const body = await response.json();
      if (typeof body === 'object' && body !== null) {
        if ('message' in body && typeof body.message === 'string') {
          message = body.message;
        } else if ('errors' in body && typeof body.errors === 'object' && body.errors !== null) {
          const errors = body.errors as Record<string, string[]>;
          const details = Object.values(errors).flat().filter(Boolean);
          if (details.length > 0) {
            message = details.join(' ');
          } else if ('title' in body && typeof body.title === 'string') {
            message = body.title;
          }
        } else if ('title' in body && typeof body.title === 'string') {
          message = body.title;
        }
      }
    } catch {
      // ignore parse errors
    }
    throw new Error(message);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}

export async function fetchUsers(): Promise<User[]> {
  const response = await fetch(`${API_BASE}/api/users`);
  return handleResponse<User[]>(response);
}

export async function fetchTickets(keyword?: string, status?: TicketStatus): Promise<Ticket[]> {
  const params = new URLSearchParams();
  if (keyword?.trim()) {
    params.set('keyword', keyword.trim());
  }
  if (status) {
    params.set('status', status);
  }

  const query = params.toString();
  const response = await fetch(`${API_BASE}/api/tickets${query ? `?${query}` : ''}`);
  return handleResponse<Ticket[]>(response);
}

export async function fetchTicket(id: number): Promise<Ticket> {
  const response = await fetch(`${API_BASE}/api/tickets/${id}`);
  return handleResponse<Ticket>(response);
}

export async function createTicket(request: CreateTicketRequest): Promise<Ticket> {
  const response = await fetch(`${API_BASE}/api/tickets`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(request),
  });
  return handleResponse<Ticket>(response);
}

export async function updateTicket(id: number, request: UpdateTicketRequest): Promise<Ticket> {
  const response = await fetch(`${API_BASE}/api/tickets/${id}`, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(request),
  });
  return handleResponse<Ticket>(response);
}

export async function updateTicketStatus(id: number, status: TicketStatus): Promise<Ticket> {
  const response = await fetch(`${API_BASE}/api/tickets/${id}/status`, {
    method: 'PATCH',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ status }),
  });
  return handleResponse<Ticket>(response);
}

export async function fetchComments(ticketId: number): Promise<Comment[]> {
  const response = await fetch(`${API_BASE}/api/comments/ticket/${ticketId}`);
  return handleResponse<Comment[]>(response);
}

export async function addComment(
  ticketId: number,
  message: string,
  createdById: number,
): Promise<Comment> {
  const response = await fetch(`${API_BASE}/api/comments/ticket/${ticketId}`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ message, createdById }),
  });
  return handleResponse<Comment>(response);
}
