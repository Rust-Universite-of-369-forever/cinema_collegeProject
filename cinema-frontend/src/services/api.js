const API_URL = '/api';

async function readResponse(response, fallback) {
  const text = await response.text();
  let data = null;

  try {
    data = text ? JSON.parse(text) : null;
  } catch {
    data = null;
  }

  if (!response.ok) {
    throw new Error(
      data?.message ||
      data?.Message ||
      `${fallback} (HTTP ${response.status})`
    );
  }

  return data;
}

export async function getEvents() {
  const response = await fetch(`${API_URL}/events`);
  return readResponse(response, 'Не удалось загрузить каталог');
}

export async function getPopularMovies(page = 1) {
  const response = await fetch(`${API_URL}/tmdb/popular?page=${page}`);
  return readResponse(response, 'Не удалось загрузить популярные фильмы TMDB');
}

export async function getVenues() {
  const response = await fetch(`${API_URL}/venues`);
  return readResponse(response, 'Не удалось загрузить кинотеатры');
}

export async function login(username, password) {
  const response = await fetch(`${API_URL}/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ username, password })
  });

  return readResponse(response, 'Не удалось войти');
}

export async function importMovie(tmdbId, venueId, token) {
  const response = await fetch(`${API_URL}/tmdb/import`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${token}`
    },
    body: JSON.stringify({ tmdbId, venueId })
  });

  return readResponse(response, 'Не удалось добавить фильм');
}

export async function createSession(eventId, hallId, startTime, token) {
  const response = await fetch(`${API_URL}/sessions`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${token}`
    },
    body: JSON.stringify({
      eventId,
      hallId,
      startTime
    })
  });

  return readResponse(response, 'Не удалось создать сеанс');
}

export async function deleteEvent(id, token) {
  const response = await fetch(`${API_URL}/events/${id}`, {
    method: 'DELETE',
    headers: {
      Authorization: `Bearer ${token}`
    }
  });

  return readResponse(response, 'Не удалось убрать фильм из афиши');
}

export async function getEventById(id) {
  const response = await fetch(`${API_URL}/events/${id}`);
  return readResponse(response, 'Не удалось загрузить фильм');
}

export async function getEventSessions(id) {
  const response = await fetch(`${API_URL}/events/${id}/sessions`);
  return readResponse(response, 'Не удалось загрузить сеансы');
}

export async function getSessionSeats(sessionId) {
  const response = await fetch(`${API_URL}/sessions/${sessionId}/seats`);
  return readResponse(response, 'Не удалось загрузить места');
}

export async function createBooking(bookingData) {
  const response = await fetch(`${API_URL}/bookings`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(bookingData)
  });

  return readResponse(response, 'Не удалось оформить бронирование');
}

export async function getAdminSessions(token) {
  const response = await fetch(`${API_URL}/sessions`, {
    headers: {
      Authorization: `Bearer ${token}`
    }
  });

  return readResponse(response, 'Не удалось загрузить список сеансов');
}

export async function cancelSession(id, token) {
  const response = await fetch(`${API_URL}/sessions/${id}`, {
    method: 'DELETE',
    headers: {
      Authorization: `Bearer ${token}`
    }
  });

  return readResponse(response, 'Не удалось отменить сеанс');
}

export async function getAdminBookings(token, status = '') {
  const params = new URLSearchParams();

  if (status) {
    params.set('status', status);
  }

  const query = params.toString();
  const url = `${API_URL}/bookings${query ? `?${query}` : ''}`;

  const response = await fetch(url, {
    headers: {
      Authorization: `Bearer ${token}`
    }
  });

  return readResponse(response, 'Не удалось загрузить бронирования');
}

export async function cancelBooking(id, token) {
  const response = await fetch(`${API_URL}/bookings/${id}`, {
    method: 'DELETE',
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${token}`
    },
    body: JSON.stringify({})
  });

  return readResponse(response, 'Не удалось отменить бронирование');
}