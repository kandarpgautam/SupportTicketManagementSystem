import { useCallback, useEffect, useState } from 'react';
import {
  addComment,
  createTicket,
  fetchComments,
  fetchTicket,
  fetchTickets,
  fetchUsers,
  updateTicket,
  updateTicketStatus,
} from './api';
import type {
  Comment,
  CreateTicketRequest,
  Ticket,
  TicketPriority,
  TicketStatus,
  User,
} from './types';
import { STATUS_TRANSITIONS } from './types';
import './App.css';

const ALL_STATUSES: TicketStatus[] = ['Open', 'InProgress', 'Resolved', 'Closed', 'Cancelled'];
const PRIORITIES: TicketPriority[] = ['Low', 'Medium', 'High', 'Critical'];

function formatStatus(status: string): string {
  return status.replace(/([A-Z])/g, ' $1').trim();
}

function formatDate(value: string): string {
  return new Date(value).toLocaleString();
}

export default function App() {
  const [users, setUsers] = useState<User[]>([]);
  const [tickets, setTickets] = useState<Ticket[]>([]);
  const [selectedTicket, setSelectedTicket] = useState<Ticket | null>(null);
  const [comments, setComments] = useState<Comment[]>([]);
  const [keyword, setKeyword] = useState('');
  const [statusFilter, setStatusFilter] = useState<TicketStatus | ''>('');
  const [loading, setLoading] = useState(true);
  const [detailLoading, setDetailLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [statusError, setStatusError] = useState<string | null>(null);
  const [showCreateForm, setShowCreateForm] = useState(false);
  const [newComment, setNewComment] = useState('');

  const [createForm, setCreateForm] = useState<CreateTicketRequest>({
    title: '',
    description: '',
    priority: 'Medium',
    createdById: 3,
    assignedToId: 2,
  });

  const loadTickets = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await fetchTickets(keyword, statusFilter || undefined);
      setTickets(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load tickets');
    } finally {
      setLoading(false);
    }
  }, [keyword, statusFilter]);

  const loadUsers = useCallback(async () => {
    try {
      const data = await fetchUsers();
      setUsers(data);
    } catch {
      // users are optional for display; seeded defaults used in forms
    }
  }, []);

  useEffect(() => {
    void loadUsers();
  }, [loadUsers]);

  useEffect(() => {
    void loadTickets();
  }, [loadTickets]);

  const openTicket = async (id: number) => {
    setDetailLoading(true);
    setStatusError(null);
    setError(null);
    try {
      const [ticket, ticketComments] = await Promise.all([
        fetchTicket(id),
        fetchComments(id),
      ]);
      setSelectedTicket(ticket);
      setComments(ticketComments);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load ticket');
    } finally {
      setDetailLoading(false);
    }
  };

  const handleCreateTicket = async (event: React.FormEvent) => {
    event.preventDefault();
    setError(null);
    try {
      const ticket = await createTicket(createForm);
      setShowCreateForm(false);
      setCreateForm({
        title: '',
        description: '',
        priority: 'Medium',
        createdById: 3,
        assignedToId: 2,
      });
      await loadTickets();
      await openTicket(ticket.id);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to create ticket');
    }
  };

  const handleStatusChange = async (status: TicketStatus) => {
    if (!selectedTicket) return;
    setStatusError(null);
    try {
      const updated = await updateTicketStatus(selectedTicket.id, status);
      setSelectedTicket(updated);
      await loadTickets();
    } catch (err) {
      setStatusError(err instanceof Error ? err.message : 'Status update failed');
    }
  };

  const handleAddComment = async (event: React.FormEvent) => {
    event.preventDefault();
    if (!selectedTicket || !newComment.trim()) return;
    setError(null);
    try {
      const comment = await addComment(selectedTicket.id, newComment.trim(), 3);
      setComments((prev) => [...prev, comment]);
      setNewComment('');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to add comment');
    }
  };

  const handleUpdateTicket = async (field: 'title' | 'description' | 'priority', value: string) => {
    if (!selectedTicket) return;
    try {
      const updated = await updateTicket(selectedTicket.id, { [field]: value });
      setSelectedTicket(updated);
      await loadTickets();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to update ticket');
    }
  };

  const allowedTransitions = selectedTicket
    ? STATUS_TRANSITIONS[selectedTicket.status]
    : [];

  return (
    <div className="app">
      <header className="header">
        <div>
          <h1>Support Ticket Management</h1>
          <p className="subtitle">Create, track, and resolve support requests</p>
        </div>
        <button type="button" className="btn primary" onClick={() => setShowCreateForm(true)}>
          New Ticket
        </button>
      </header>

      {error && <div className="banner error">{error}</div>}

      <div className="layout">
        <aside className="sidebar">
          <div className="filters">
            <label>
              Search
              <input
                type="search"
                placeholder="Keyword in title or description"
                value={keyword}
                onChange={(e) => setKeyword(e.target.value)}
              />
            </label>
            <label>
              Status
              <select
                value={statusFilter}
                onChange={(e) => setStatusFilter(e.target.value as TicketStatus | '')}
              >
                <option value="">All statuses</option>
                {ALL_STATUSES.map((status) => (
                  <option key={status} value={status}>
                    {formatStatus(status)}
                  </option>
                ))}
              </select>
            </label>
          </div>

          <section className="ticket-list">
            <h2>Tickets</h2>
            {loading && <p className="state">Loading tickets...</p>}
            {!loading && tickets.length === 0 && (
              <p className="state empty">No tickets match your filters.</p>
            )}
            {!loading && tickets.length > 0 && (
              <ul>
                {tickets.map((ticket) => (
                  <li key={ticket.id}>
                    <button
                      type="button"
                      className={`ticket-card ${selectedTicket?.id === ticket.id ? 'active' : ''}`}
                      onClick={() => void openTicket(ticket.id)}
                    >
                      <div className="ticket-card-header">
                        <strong>#{ticket.id}</strong>
                        <span className={`badge status-${ticket.status.toLowerCase()}`}>
                          {formatStatus(ticket.status)}
                        </span>
                      </div>
                      <p className="ticket-title">{ticket.title}</p>
                      <p className="ticket-meta">
                        {ticket.priority} · Updated {formatDate(ticket.updatedAt)}
                      </p>
                    </button>
                  </li>
                ))}
              </ul>
            )}
          </section>
        </aside>

        <main className="detail">
          {detailLoading && <p className="state">Loading ticket details...</p>}
          {!detailLoading && !selectedTicket && (
            <div className="state empty detail-empty">
              <h2>Select a ticket</h2>
              <p>Choose a ticket from the list or create a new one.</p>
            </div>
          )}

          {!detailLoading && selectedTicket && (
            <>
              <div className="detail-header">
                <h2>Ticket #{selectedTicket.id}</h2>
                <span className={`badge status-${selectedTicket.status.toLowerCase()}`}>
                  {formatStatus(selectedTicket.status)}
                </span>
              </div>

              <div className="detail-grid">
                <label>
                  Title
                  <input
                    value={selectedTicket.title}
                    onChange={(e) =>
                      setSelectedTicket({ ...selectedTicket, title: e.target.value })
                    }
                    onBlur={(e) => void handleUpdateTicket('title', e.target.value)}
                  />
                </label>
                <label>
                  Priority
                  <select
                    value={selectedTicket.priority}
                    onChange={(e) => {
                      const priority = e.target.value as TicketPriority;
                      setSelectedTicket({ ...selectedTicket, priority });
                      void handleUpdateTicket('priority', priority);
                    }}
                  >
                    {PRIORITIES.map((p) => (
                      <option key={p} value={p}>
                        {p}
                      </option>
                    ))}
                  </select>
                </label>
              </div>

              <label>
                Description
                <textarea
                  rows={4}
                  value={selectedTicket.description}
                  onChange={(e) =>
                    setSelectedTicket({ ...selectedTicket, description: e.target.value })
                  }
                  onBlur={(e) => void handleUpdateTicket('description', e.target.value)}
                />
              </label>

              <div className="meta-row">
                <span>Created by {selectedTicket.createdByName}</span>
                <span>
                  Assigned to {selectedTicket.assignedToName ?? 'Unassigned'}
                </span>
                <span>Updated {formatDate(selectedTicket.updatedAt)}</span>
              </div>

              <section className="status-section">
                <h3>Status transitions</h3>
                {statusError && <div className="banner error inline">{statusError}</div>}
                {allowedTransitions.length === 0 ? (
                  <p className="state">No further transitions available.</p>
                ) : (
                  <div className="status-actions">
                    {allowedTransitions.map((status) => (
                      <button
                        key={status}
                        type="button"
                        className="btn secondary"
                        onClick={() => void handleStatusChange(status)}
                      >
                        Move to {formatStatus(status)}
                      </button>
                    ))}
                  </div>
                )}
              </section>

              <section className="comments-section">
                <h3>Comments</h3>
                {comments.length === 0 && <p className="state empty">No comments yet.</p>}
                <ul className="comments">
                  {comments.map((comment) => (
                    <li key={comment.id}>
                      <p>{comment.message}</p>
                      <span>
                        {comment.createdByName} · {formatDate(comment.createdAt)}
                      </span>
                    </li>
                  ))}
                </ul>
                <form onSubmit={(e) => void handleAddComment(e)} className="comment-form">
                  <textarea
                    rows={3}
                    placeholder="Add a comment..."
                    value={newComment}
                    onChange={(e) => setNewComment(e.target.value)}
                    required
                  />
                  <button type="submit" className="btn primary">
                    Add Comment
                  </button>
                </form>
              </section>
            </>
          )}
        </main>
      </div>

      {showCreateForm && (
        <div className="modal-backdrop" role="presentation" onClick={() => setShowCreateForm(false)}>
          <div className="modal" role="dialog" onClick={(e) => e.stopPropagation()}>
            <h2>Create Ticket</h2>
            <form onSubmit={(e) => void handleCreateTicket(e)}>
              <label>
                Title
                <input
                  required
                  maxLength={200}
                  value={createForm.title}
                  onChange={(e) => setCreateForm({ ...createForm, title: e.target.value })}
                />
              </label>
              <label>
                Description
                <textarea
                  required
                  maxLength={4000}
                  rows={4}
                  value={createForm.description}
                  onChange={(e) => setCreateForm({ ...createForm, description: e.target.value })}
                />
              </label>
              <label>
                Priority
                <select
                  value={createForm.priority}
                  onChange={(e) =>
                    setCreateForm({ ...createForm, priority: e.target.value as TicketPriority })
                  }
                >
                  {PRIORITIES.map((p) => (
                    <option key={p} value={p}>
                      {p}
                    </option>
                  ))}
                </select>
              </label>
              <label>
                Created by
                <select
                  value={createForm.createdById}
                  onChange={(e) =>
                    setCreateForm({ ...createForm, createdById: Number(e.target.value) })
                  }
                >
                  {(users.length > 0
                    ? users
                    : [
                        { id: 1, name: 'Alice Admin' },
                        { id: 2, name: 'Bob Agent' },
                        { id: 3, name: 'Carol Customer' },
                      ]
                  ).map((user) => (
                    <option key={user.id} value={user.id}>
                      {user.name}
                    </option>
                  ))}
                </select>
              </label>
              <label>
                Assign to
                <select
                  value={createForm.assignedToId ?? ''}
                  onChange={(e) =>
                    setCreateForm({
                      ...createForm,
                      assignedToId: e.target.value ? Number(e.target.value) : null,
                    })
                  }
                >
                  <option value="">Unassigned</option>
                  {(users.length > 0
                    ? users
                    : [
                        { id: 1, name: 'Alice Admin' },
                        { id: 2, name: 'Bob Agent' },
                        { id: 3, name: 'Carol Customer' },
                      ]
                  ).map((user) => (
                    <option key={user.id} value={user.id}>
                      {user.name}
                    </option>
                  ))}
                </select>
              </label>
              <div className="modal-actions">
                <button type="button" className="btn secondary" onClick={() => setShowCreateForm(false)}>
                  Cancel
                </button>
                <button type="submit" className="btn primary">
                  Create
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
}
