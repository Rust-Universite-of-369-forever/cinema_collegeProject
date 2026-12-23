
import { useEffect, useState } from 'react';
import {
  getAdminSessions,
  getAdminBookings,
  cancelSession,
  cancelBooking
} from '../services/api';
import './AdminPanel.css';

function formatDate(value) {
  if (!value) return 'Не указано';

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) return 'Не указано';

  return date.toLocaleString('ru-RU', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  });
}

function AdminPanel({ token, username, onBack, onLogout }) {
  const [activeTab, setActiveTab] = useState('sessions');

  const [sessions, setSessions] = useState([]);
  const [bookings, setBookings] = useState([]);

  const [bookingStatus, setBookingStatus] = useState('');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [message, setMessage] = useState('');
  const [processingId, setProcessingId] = useState(null);

  async function loadData() {
    setLoading(true);
    setError('');

    try {
      const [sessionData, bookingData] = await Promise.all([
        getAdminSessions(token),
        getAdminBookings(token, bookingStatus)
      ]);

      setSessions(sessionData || []);
      setBookings(bookingData || []);
    } catch (err) {
      setError(err.message || 'Не удалось загрузить данные.');
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadData();
  }, [token, bookingStatus]);

  async function handleCancelSession(session) {
    const confirmed = window.confirm(
      `Отменить сеанс фильма «${session.eventTitle}»?\n\n` +
      `Дата: ${formatDate(session.startTime)}\n\n` +
      'Важно: существующие бронирования автоматически не отменятся. ' +
      'При необходимости отмените их отдельно во вкладке «Бронирования».'
    );

    if (!confirmed) return;

    setProcessingId(session.id);
    setMessage('');
    setError('');

    try {
      await cancelSession(session.id, token);
      setMessage(`Сеанс фильма «${session.eventTitle}» отменён.`);
      await loadData();
    } catch (err) {
      setError(err.message || 'Не удалось отменить сеанс.');
    } finally {
      setProcessingId(null);
    }
  }

  async function handleCancelBooking(booking) {
    const confirmed = window.confirm(
      `Отменить бронирование ${booking.bookingCode}?\n\n` +
      `Клиент: ${booking.customerName}\n` +
      `Фильм: ${booking.eventTitle}\n` +
      `Места: ${(booking.seats || []).join(', ')}\n\n` +
      'После отмены места снова станут доступны для бронирования.'
    );

    if (!confirmed) return;

    setProcessingId(booking.id);
    setMessage('');
    setError('');

    try {
      await cancelBooking(booking.id, token);
      setMessage(
        `Бронирование ${booking.bookingCode} успешно отменено.`
      );
      await loadData();
    } catch (err) {
      setError(err.message || 'Не удалось отменить бронирование.');
    } finally {
      setProcessingId(null);
    }
  }

  return (
    <div className="admin-page">
      <header className="admin-header">
        <div>
          <span className="admin-kicker">CINEMA BOOKING</span>
          <h1>Панель администратора</h1>
          <p>Здравствуйте, {username || 'Администратор'}</p>
        </div>

        <div className="admin-header-actions">
          <button className="admin-button secondary" onClick={onBack}>
            На главную
          </button>

          <button className="admin-button danger" onClick={onLogout}>
            Выйти
          </button>
        </div>
      </header>

      <main className="admin-content">
        <div className="admin-tabs">
          <button
            className={activeTab === 'sessions' ? 'active' : ''}
            onClick={() => setActiveTab('sessions')}
          >
            Сеансы
          </button>

          <button
            className={activeTab === 'bookings' ? 'active' : ''}
            onClick={() => setActiveTab('bookings')}
          >
            Бронирования
          </button>
        </div>

        {message && (
          <div className="admin-message success">{message}</div>
        )}

        {error && (
          <div className="admin-message error">{error}</div>
        )}

        {activeTab === 'sessions' && (
          <section className="admin-section">
            <div className="admin-section-heading">
              <div>
                <h2>Управление сеансами</h2>
                <p>Просмотр и отмена запланированных сеансов.</p>
              </div>

              <span className="admin-count">
                {sessions.length} сеансов
              </span>
            </div>

            {loading ? (
              <p className="admin-empty">Загружаем сеансы...</p>
            ) : sessions.length === 0 ? (
              <p className="admin-empty">Сеансов пока нет.</p>
            ) : (
              <div className="admin-list">
                {sessions.map((session) => (
                  <article className="admin-item" key={session.id}>
                    <div className="admin-item-main">
                      <h3>{session.eventTitle}</h3>

                      <p>
                        {formatDate(session.startTime)}
                      </p>

                      <p>
                        {session.venueName} · {session.hallName}
                      </p>

                      <span
                        className={
                          session.isCancelled
                            ? 'admin-status cancelled'
                            : 'admin-status active'
                        }
                      >
                        {session.isCancelled
                          ? 'Отменён'
                          : 'Активен'}
                      </span>
                    </div>

                    {!session.isCancelled && (
                      <button
                        className="admin-button danger"
                        disabled={processingId === session.id}
                        onClick={() => handleCancelSession(session)}
                      >
                        {processingId === session.id
                          ? 'Отменяем...'
                          : 'Отменить сеанс'}
                      </button>
                    )}
                  </article>
                ))}
              </div>
            )}
          </section>
        )}

        {activeTab === 'bookings' && (
          <section className="admin-section">
            <div className="admin-section-heading">
              <div>
                <h2>Управление бронированиями</h2>
                <p>Просмотр заказов и освобождение мест при отмене.</p>
              </div>

              <select
                className="admin-filter"
                value={bookingStatus}
                onChange={(event) => setBookingStatus(event.target.value)}
              >
                <option value="">Все бронирования</option>
                <option value="Active">Активные</option>
                <option value="Cancelled">Отменённые</option>
              </select>
            </div>

            {loading ? (
              <p className="admin-empty">Загружаем бронирования...</p>
            ) : bookings.length === 0 ? (
              <p className="admin-empty">
                Бронирований с таким статусом пока нет.
              </p>
            ) : (
              <div className="admin-list">
                {bookings.map((booking) => (
                  <article className="admin-item" key={booking.id}>
                    <div className="admin-item-main">
                      <div className="admin-booking-heading">
                        <h3>{booking.eventTitle}</h3>

                        <span
                          className={
                            booking.status === 'Cancelled'
                              ? 'admin-status cancelled'
                              : 'admin-status active'
                          }
                        >
                          {booking.status === 'Cancelled'
                            ? 'Отменено'
                            : 'Активно'}
                        </span>
                      </div>

                      <p>
                        <strong>Код:</strong> {booking.bookingCode}
                      </p>

                      <p>
                        <strong>Клиент:</strong> {booking.customerName}
                      </p>

                      <p>
                        <strong>Email:</strong> {booking.email}
                      </p>

                      <p>
                        <strong>Телефон:</strong> {booking.phone}
                      </p>

                      <p>
                        <strong>Сеанс:</strong>{' '}
                        {formatDate(booking.sessionStartTime)}
                      </p>

                      <p>
                        <strong>Зал:</strong> {booking.hallName}
                      </p>

                      <p>
                        <strong>Места:</strong>{' '}
                        {(booking.seats || []).join(', ') || 'Не указаны'}
                      </p>

                      <p>
                        <strong>Создано:</strong>{' '}
                        {formatDate(booking.createdAt)}
                      </p>
                    </div>

                    {booking.status === 'Active' && (
                      <button
                        className="admin-button danger"
                        disabled={processingId === booking.id}
                        onClick={() => handleCancelBooking(booking)}
                      >
                        {processingId === booking.id
                          ? 'Отменяем...'
                          : 'Отменить бронирование'}
                      </button>
                    )}
                  </article>
                ))}
              </div>
            )}
          </section>
        )}

        <button
          className="admin-button secondary admin-refresh"
          onClick={loadData}
          disabled={loading}
        >
          Обновить данные
        </button>
      </main>
    </div>
  );
}

export default AdminPanel;
