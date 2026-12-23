
import { useEffect, useState } from 'react';
import { getEventById, getEventSessions } from '../services/api';

const IMAGE_BASE = 'https://image.tmdb.org/t/p/w500';

function MoviePage({ movieId, onBack, onSelectSession }) {
  const [movie, setMovie] = useState(null);
  const [sessions, setSessions] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    async function loadMovie() {
      try {
        setLoading(true);
        setError('');

        const [movieData, sessionsData] = await Promise.all([
          getEventById(movieId),
          getEventSessions(movieId)
        ]);

        setMovie(movieData);
        setSessions(sessionsData);
      } catch {
        setError('Не удалось загрузить информацию о фильме.');
      } finally {
        setLoading(false);
      }
    }

    loadMovie();
  }, [movieId]);

  function formatSessionDate(date) {
    return new Date(date).toLocaleDateString('ru-RU', {
      day: 'numeric',
      month: 'long',
      year: 'numeric'
    });
  }

  function formatSessionTime(date) {
    return new Date(date).toLocaleTimeString('ru-RU', {
      hour: '2-digit',
      minute: '2-digit'
    });
  }

  return (
    <main className="movie-page">
      <button className="movie-back-button" onClick={onBack}>
        ← Вернуться к афише
      </button>

      {loading && (
        <div className="movie-state">Загружаем информацию о фильме...</div>
      )}

      {error && (
        <div className="movie-state movie-error">{error}</div>
      )}

      {!loading && !error && movie && (
        <>
          <section className="movie-detail-card">
            <div className="movie-poster-container">
              {movie.posterUrl ? (
                <img
                  className="movie-detail-poster"
                  src={movie.posterUrl.startsWith('/')
                    ? `${IMAGE_BASE}${movie.posterUrl}`
                    : movie.posterUrl}
                  alt={movie.title}
                />
              ) : (
                <div className="movie-poster-placeholder">
                  CINEMA BOOKING
                </div>
              )}
            </div>

            <div className="movie-detail-info">
              <span className="movie-section-label">ФИЛЬМ</span>

              <h1>{movie.title}</h1>

              <div className="movie-tags">
                <span>{movie.ageRating}</span>
                <span>{movie.durationMinutes} мин.</span>
                <span>{movie.genre}</span>
              </div>

              <p className="movie-detail-description">
                {movie.description || 'Описание фильма скоро появится.'}
              </p>

              <div className="movie-venue-info">
                <div>
                  <span className="venue-icon">⌂</span>
                  <div>
                    <small>Кинотеатр</small>
                    <strong>{movie.venueName}</strong>
                  </div>
                </div>

                <div>
                  <span className="venue-icon">⌖</span>
                  <div>
                    <small>Адрес</small>
                    <strong>{movie.venueAddress}</strong>
                  </div>
                </div>
              </div>
            </div>
          </section>

          <section className="movie-sessions-section">
            <div className="sessions-heading">
              <span className="movie-section-label">РАСПИСАНИЕ</span>
              <h2>Выберите сеанс</h2>
              <p>Выберите удобное время и забронируйте места.</p>
            </div>

            {sessions.length === 0 ? (
              <div className="no-sessions">
                <span>◷</span>
                <h3>Пока нет доступных сеансов</h3>
                <p>Попробуйте заглянуть позже.</p>
              </div>
            ) : (
              <div className="movie-sessions-grid">
                {sessions.map((session) => (
                  <button
                    className="movie-session-card"
                    key={session.id}
                    onClick={() => onSelectSession(session.id)}
                  >
                    <span className="session-hall">
                      {session.hallName}
                    </span>

                    <strong className="session-time">
                      {formatSessionTime(session.startTime)}
                    </strong>

                    <span className="session-date">
                      {formatSessionDate(session.startTime)}
                    </span>

                    <span className="session-action">
                      Выбрать места <span>→</span>
                    </span>
                  </button>
                ))}
              </div>
            )}
          </section>
        </>
      )}
    </main>
  );
}

export default MoviePage;
