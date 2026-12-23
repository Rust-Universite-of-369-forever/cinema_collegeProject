import { useEffect, useMemo, useState } from 'react';
import {
  getEvents,
  getPopularMovies,
  getVenues,
  login,
  importMovie,
  deleteEvent,
  createSession
} from './services/api';
import './App.css';
import MoviePage from './pages/MoviePage';
import SeatSelectionPage from './pages/SeatSelectionPage';
import AdminPanel from './pages/AdminPanel';

const IMAGE_BASE = 'https://image.tmdb.org/t/p/w500';
const INITIAL_POPULAR_PAGES = 3;

function App() {
  const [adminPanelOpen, setAdminPanelOpen] = useState(false);
  const [sessionStartTime, setSessionStartTime] = useState('');

  const [selectedMovieId, setSelectedMovieId] = useState(null);
  const [selectedSessionId, setSelectedSessionId] = useState(null);

  const [movies, setMovies] = useState([]);
  const [popularMovies, setPopularMovies] = useState([]);
  const [venues, setVenues] = useState([]);

  const [loading, setLoading] = useState(true);
  const [popularLoading, setPopularLoading] = useState(true);
  const [popularLoadingMore, setPopularLoadingMore] = useState(false);

  const [error, setError] = useState('');
  const [popularError, setPopularError] = useState('');
  const [popularMoreError, setPopularMoreError] = useState('');

  const [popularPage, setPopularPage] = useState(0);
  const [popularTotalPages, setPopularTotalPages] = useState(1);

  const [token, setToken] = useState(() => localStorage.getItem('cinema_token') || '');
  const [username, setUsername] = useState(() => localStorage.getItem('cinema_username') || '');

  const [loginOpen, setLoginOpen] = useState(false);
  const [loginName, setLoginName] = useState('');
  const [loginPassword, setLoginPassword] = useState('');
  const [loginError, setLoginError] = useState('');
  const [loginLoading, setLoginLoading] = useState(false);

  const [selectedVenueId, setSelectedVenueId] = useState('');
  const [importingId, setImportingId] = useState(null);
  const [deletingId, setDeletingId] = useState(null);

  const [importMessage, setImportMessage] = useState('');
  const [deleteMessage, setDeleteMessage] = useState('');
  const [search, setSearch] = useState('');

  async function reloadCatalog() {
    const data = await getEvents();
    setMovies(data);
  }

  useEffect(() => {
    async function loadCatalog() {
      try {
        const [events, venueList] = await Promise.all([
          getEvents(),
          getVenues()
        ]);

        setMovies(events);
        setVenues(venueList);

        if (venueList.length) {
          setSelectedVenueId(String(venueList[0].id));
        }
      } catch (err) {
        setError(err.message || 'Не удалось загрузить каталог.');
      } finally {
        setLoading(false);
      }
    }

    async function loadPopular() {
      try {
        const firstPage = await getPopularMovies(1);

        let allMovies = firstPage.results || [];

        setPopularMovies(allMovies);
        setPopularPage(1);

        const totalPages = Number(firstPage.total_pages || 1);
        setPopularTotalPages(totalPages);

        const pagesToLoad = Math.min(
          INITIAL_POPULAR_PAGES,
          totalPages
        );

        for (let page = 2; page <= pagesToLoad; page++) {
          const data = await getPopularMovies(page);
          allMovies = [...allMovies, ...(data.results || [])];

          setPopularMovies(allMovies);
          setPopularPage(page);
        }
      } catch (err) {
        if (popularPage === 0) {
          setPopularError(err.message || 'Не удалось загрузить фильмы TMDB.');
        } else {
          setPopularMoreError(err.message || 'Не удалось загрузить следующую страницу.');
        }
      } finally {
        setPopularLoading(false);
      }
    }

    loadCatalog();
    loadPopular();
  }, []);

  const importedTmdbIds = useMemo(
    () => new Set(movies.map((movie) => movie.tmdbId).filter(Boolean)),
    [movies]
  );

  const filteredPopular = useMemo(() => {
    const normalized = search.trim().toLowerCase();

    if (!normalized) return popularMovies;

    return popularMovies.filter((movie) =>
      (movie.title || '').toLowerCase().includes(normalized)
    );
  }, [popularMovies, search]);

  async function handleLoadMore() {
    if (popularLoadingMore || popularPage >= popularTotalPages) return;

    const nextPage = popularPage + 1;

    setPopularLoadingMore(true);
    setPopularMoreError('');

    try {
      const data = await getPopularMovies(nextPage);
      const newMovies = data.results || [];

      setPopularMovies((previous) => {
        const existingIds = new Set(previous.map((movie) => movie.id));

        return [
          ...previous,
          ...newMovies.filter((movie) => !existingIds.has(movie.id))
        ];
      });

      setPopularPage(nextPage);

      if (data.total_pages) {
        setPopularTotalPages(Number(data.total_pages));
      }
    } catch (err) {
      setPopularMoreError(err.message || 'Не удалось загрузить следующую страницу.');
    } finally {
      setPopularLoadingMore(false);
    }
  }

  async function handleLogin(event) {
    event.preventDefault();

    setLoginError('');
    setLoginLoading(true);

    try {
      const result = await login(loginName.trim(), loginPassword);

      localStorage.setItem('cinema_token', result.token);
      localStorage.setItem('cinema_username', result.username);

      setToken(result.token);
      setUsername(result.username);
      setLoginPassword('');
      setLoginOpen(false);
    } catch (err) {
      setLoginError(err.message || 'Проверьте логин и пароль.');
    } finally {
      setLoginLoading(false);
    }
  }

  function logout() {
    localStorage.removeItem('cinema_token');
    localStorage.removeItem('cinema_username');

    setToken('');
    setUsername('');
  }

  async function handleImport(movie) {
  if (!token) {
    setLoginOpen(true);
    return;
  }

  if (!selectedVenueId) {
    setImportMessage('Сначала добавьте хотя бы один кинотеатр.');
    return;
  }

  if (!sessionStartTime) {
    setImportMessage('Укажите дату и время первого сеанса.');
    return;
  }

  setImportingId(movie.id);
  setImportMessage('');

  try {
    // 1. Импортируем фильм
    const imported = await importMovie(
      movie.id,
      Number(selectedVenueId),
      token
    );

    await reloadCatalog();

    // 2. Создаём первый сеанс в зале №1
    await createSession(
      imported.eventId,
      1,
      sessionStartTime,
      token
    );

    setImportMessage(
      `«${movie.title}» добавлен в афишу. Первый сеанс успешно создан!`
    );

    setSessionStartTime('');
  } catch (err) {
    setImportMessage(
      `Ошибка: ${err.message}. Если фильм уже появился в афише, проверьте наличие сеанса перед повторными действиями.`
    );

    // Обновляем каталог на случай, если фильм успел импортироваться
    try {
      await reloadCatalog();
    } catch {
      // Не заменяем первоначальную ошибку
    }
  } finally {
    setImportingId(null);
  }
}

  async function handleDelete(movie) {
    if (!token) {
      setLoginOpen(true);
      return;
    }

    const confirmed = window.confirm(
      `Убрать «${movie.title}» из афиши?\n\nФильм будет скрыт из каталога. История сеансов и бронирований сохранится.`
    );

    if (!confirmed) return;

    setDeletingId(movie.id);
    setDeleteMessage('');

    try {
      await deleteEvent(movie.id, token);
      await reloadCatalog();

      setDeleteMessage(`«${movie.title}» убран из афиши.`);
    } catch (err) {
      setDeleteMessage(err.message || 'Не удалось убрать фильм из афиши.');
    } finally {
      setDeletingId(null);
    }
  }

  if (selectedSessionId !== null) {
    return (
      <SeatSelectionPage
        sessionId={selectedSessionId}
        onBack={() => setSelectedSessionId(null)}
      />
    );
  }

  if (selectedMovieId !== null) {
    return (
      <MoviePage
        movieId={selectedMovieId}
        onBack={() => setSelectedMovieId(null)}
        onSelectSession={(sessionId) => setSelectedSessionId(sessionId)}
      />
    );
  }

  if (adminPanelOpen && token) {
  return (
    <AdminPanel
      token={token}
      username={username}
      onBack={() => setAdminPanelOpen(false)}
      onLogout={() => {
        logout();
        setAdminPanelOpen(false);
      }}
    />
    );
  }

  return (
    <div className="app">
      <header className="header">
        <a className="logo" href="#top">
          CINEMA<span>BOOKING</span>
        </a>

        <nav className="nav">
          <a href="#catalog">Каталог</a>
          <a href="#popular">Популярное</a>
        </nav>

        <div className="header-actions">
          {token ? (
            <>
              <span className="signed-user">
                {username || 'Администратор'}
              </span>

              <button
                className="header-button"
                onClick={() => setAdminPanelOpen(true)}
              >
                Управление
              </button>
              
              <button
                className="header-button secondary"
                onClick={logout}
              >
                Выйти
              </button>
            </>
          ) : (
            <button
              className="header-button"
              onClick={() => setLoginOpen(true)}
            >
              Вход для администратора
            </button>
          )}
        </div>
      </header>

      <main id="top">
        <section className="hero">
          <div className="hero-content">
            <span className="hero-label">
              ВАШ ВЕЧЕР НАЧИНАЕТСЯ ЗДЕСЬ
            </span>

            <h1>
              Большое кино.<br />
              <span>Ваши лучшие места.</span>
            </h1>

            <p>
              Выбирайте фильмы, находите удобный сеанс и бронируйте места онлайн.
            </p>

            <a href="#catalog" className="hero-button">
              Перейти к фильмам <span>→</span>
            </a>
          </div>

          <div className="hero-orbit orbit-one" />
          <div className="hero-orbit orbit-two" />
          <div className="hero-glow" />
        </section>

        <section className="content-section" id="catalog">
          <div className="section-heading">
            <div>
              <span className="section-kicker">
                УЖЕ ДОСТУПНЫ ДЛЯ БРОНИРОВАНИЯ
              </span>
              <h2>Афиша кинотеатра</h2>
            </div>

            <span className="section-count">
              {movies.length} фильмов
            </span>
          </div>

          {loading && (
            <p className="status">Загружаем афишу...</p>
          )}

          {error && (
            <p className="status error">{error}</p>
          )}

          {deleteMessage && (
            <p className="import-message">{deleteMessage}</p>
          )}

          {!loading && !error && movies.length === 0 && (
            <p className="status">
              В каталоге пока нет фильмов. Добавьте их из подборки ниже.
            </p>
          )}

          {!loading && movies.length > 0 && (
            <div className="movie-grid">
              {movies.map((movie) => (
                <article
                  className="movie-card"
                  key={movie.id}
                  onClick={() => setSelectedMovieId(movie.id)}
                >
                  <div className="poster-wrap">
                    {movie.posterUrl ? (
                      <img
                        src={movie.posterUrl}
                        alt={movie.title}
                        loading="lazy"
                      />
                    ) : (
                      <div className="poster-placeholder">CINEMA</div>
                    )}

                    <span className="age-badge">
                      {movie.ageRating}
                    </span>

                    <div className="poster-overlay">
                      <span>Подробнее →</span>
                    </div>
                  </div>

                  <div className="movie-card-body">
                    <h3>{movie.title}</h3>

                    <p className="movie-meta">
                      {movie.genre} <span>·</span> {movie.durationMinutes} мин.
                    </p>

                    <p className="movie-description">
                      {movie.description || 'Описание фильма скоро появится.'}
                    </p>

                    <button
                      className="card-action"
                      onClick={(event) => {
                        event.stopPropagation();
                        setSelectedMovieId(movie.id);
                      }}
                    >
                      Выбрать сеанс <span>→</span>
                    </button>

                    {token && (
                      <button
                        className="card-action"
                        disabled={deletingId === movie.id}
                        onClick={(event) => {
                          event.stopPropagation();
                          handleDelete(movie);
                        }}
                      >
                        {deletingId === movie.id
                          ? 'Убираем...'
                          : 'Убрать из афиши'}
                      </button>
                    )}
                  </div>
                </article>
              ))}
            </div>
          )}
        </section>

        <section className="content-section popular-section" id="popular">
          <div className="section-heading popular-heading">
            <div>
              <span className="section-kicker">
                НОВЫЕ ИДЕИ ДЛЯ ВАШЕЙ АФИШИ
              </span>

              <h2>Популярные фильмы</h2>

              <p className="section-subtitle">
                Подборка TMDB. Чтобы открыть бронирование, импортируйте фильм
                в афишу и добавьте сеанс.
              </p>
            </div>

            <div className="popular-tools">
  <input
    className="movie-search"
    value={search}
    onChange={(event) => setSearch(event.target.value)}
    placeholder="Найти фильм..."
  />

  {token && venues.length > 0 && (
    <>
      <select
        value={selectedVenueId}
        onChange={(event) => setSelectedVenueId(event.target.value)}
      >
        {venues.map((venue) => (
          <option key={venue.id} value={venue.id}>
            {venue.name}
          </option>
        ))}
      </select>

      <input
        type="datetime-local"
        value={sessionStartTime}
        onChange={(event) => setSessionStartTime(event.target.value)}
        aria-label="Дата и время первого сеанса"
      />

      <span className="session-hall-label">
        Зал №1
      </span>
    </>
  )}
</div>
          </div>

          {popularLoading && (
            <p className="status">
              Загружаем популярные фильмы TMDB...
            </p>
          )}

          {popularError && (
            <p className="status error">{popularError}</p>
          )}

          {importMessage && (
            <p className="import-message">{importMessage}</p>
          )}

          {!popularLoading && !popularError && (
            <>
              <div className="popular-grid">
                {filteredPopular.map((movie) => {
                  const alreadyImported = importedTmdbIds.has(movie.id);

                  return (
                    <article className="popular-card" key={movie.id}>
                      <div className="popular-poster">
                        {movie.poster_path ? (
                          <img
                            src={`${IMAGE_BASE}${movie.poster_path}`}
                            alt={movie.title}
                            loading="lazy"
                          />
                        ) : (
                          <div className="poster-placeholder">CINEMA</div>
                        )}
                      </div>

                      <div className="popular-info">
                        <h3>{movie.title}</h3>

                        <p>
                          {movie.release_date
                            ? movie.release_date.slice(0, 4)
                            : 'Год не указан'}
                          {' '}
                          <span>·</span> ★{' '}
                          {Number(movie.vote_average || 0).toFixed(1)}
                        </p>

                        <div className="popular-actions">
                          {alreadyImported ? (
                            <span className="imported-label">
                              ✓ Уже в афише
                            </span>
                          ) : (
                            <button
                              className="import-button"
                              disabled={importingId === movie.id}
                              onClick={() => handleImport(movie)}
                            >
                              {importingId === movie.id
                                ? 'Добавляем...'
                                : token
                                  ? 'Добавить в афишу'
                                  : 'Войти и добавить'}
                            </button>
                          )}
                        </div>
                      </div>
                    </article>
                  );
                })}
              </div>

              {filteredPopular.length === 0 && (
                <p className="status">
                  Ничего не найдено.
                </p>
              )}

              {popularMoreError && (
                <p className="status error">
                  {popularMoreError}
                </p>
              )}

              {popularPage < popularTotalPages && (
                <div className="load-more-wrap">
                  <button
                    className="header-button"
                    onClick={handleLoadMore}
                    disabled={popularLoadingMore}
                  >
                    {popularLoadingMore
                      ? 'Загружаем...'
                      : 'Показать ещё фильмы'}
                  </button>
                </div>
              )}

              <p className="status">
                Загружено фильмов: {popularMovies.length}
              </p>
            </>
          )}
        </section>
      </main>

      <footer className="footer">
        <strong>
          CINEMA<span>BOOKING</span>
        </strong>

        <p>© 2026 Cinema Booking. Данные о фильмах предоставлены TMDB.</p>

        <small>
          This product uses the TMDB API but is not endorsed or certified by TMDB.
        </small>
      </footer>

      {loginOpen && (
        <div
          className="modal-backdrop"
          onMouseDown={(event) => {
            if (event.target === event.currentTarget) {
              setLoginOpen(false);
            }
          }}
        >
          <form className="login-modal" onSubmit={handleLogin}>
            <button
              type="button"
              className="modal-close"
              onClick={() => setLoginOpen(false)}
            >
              ×
            </button>

            <span className="section-kicker">
              УПРАВЛЕНИЕ АФИШЕЙ
            </span>

            <h2>Вход администратора</h2>

            <p>
              Войдите, чтобы добавлять и убирать фильмы из афиши кинотеатра.
            </p>

            <label>
              Логин
              <input
                value={loginName}
                onChange={(event) => setLoginName(event.target.value)}
                required
                autoComplete="username"
              />
            </label>

            <label>
              Пароль
              <input
                type="password"
                value={loginPassword}
                onChange={(event) => setLoginPassword(event.target.value)}
                required
                autoComplete="current-password"
              />
            </label>

            {loginError && (
              <p className="error">{loginError}</p>
            )}

            <button
              className="header-button modal-submit"
              disabled={loginLoading}
            >
              {loginLoading ? 'Входим...' : 'Войти'}
            </button>
          </form>
        </div>
      )}
    </div>
  );
}

export default App;