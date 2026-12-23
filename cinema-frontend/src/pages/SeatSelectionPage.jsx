
import { useEffect, useState } from 'react';
import { QRCodeSVG } from 'qrcode.react';
import { getSessionSeats, createBooking } from '../services/api';
import './SeatSelectionPage.css';

function SeatSelectionPage({ sessionId, onBack }) {
  const [seats, setSeats] = useState([]);
  const [selectedSeats, setSelectedSeats] = useState([]);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState('');
  const [error, setError] = useState('');
  const [customerName, setCustomerName] = useState('');
  const [email, setEmail] = useState('');
  const [phone, setPhone] = useState('');
  const [bookingLoading, setBookingLoading] = useState(false);
  const [confirmation, setConfirmation] = useState(null);

  async function loadSeats() {
    try {
      setLoadError('');
      const data = await getSessionSeats(sessionId);
      setSeats(data);
    } catch (err) {
      setLoadError(err.message || 'Не удалось загрузить места.');
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    setLoading(true);
    loadSeats();
  }, [sessionId]);

  function toggleSeat(seat) {
    if (!seat.isAvailable || bookingLoading) return;

    setError('');

    if (selectedSeats.includes(seat.id)) {
      setSelectedSeats(selectedSeats.filter((id) => id !== seat.id));
      return;
    }

    if (selectedSeats.length >= 5) {
      setError('Можно выбрать не более 5 мест в одном бронировании.');
      return;
    }

    setSelectedSeats([...selectedSeats, seat.id]);
  }

  async function handleBooking(event) {
    event.preventDefault();
    setError('');

    if (selectedSeats.length < 1 || selectedSeats.length > 5) {
      setError('Выберите от 1 до 5 мест.');
      return;
    }

    setBookingLoading(true);

    try {
      const result = await createBooking({
        sessionId: Number(sessionId),
        seatIds: selectedSeats,
        customerName: customerName.trim(),
        email: email.trim(),
        phone: phone.trim()
      });

      setConfirmation(result);
      setSelectedSeats([]);
      await loadSeats();
    } catch (err) {
      setError(err.message || 'Не удалось оформить бронирование.');
    } finally {
      setBookingLoading(false);
    }
  }

  function formatDate(date) {
    return new Date(date).toLocaleDateString('ru-RU', {
      day: 'numeric',
      month: 'long',
      year: 'numeric'
    });
  }

  function formatTime(date) {
    return new Date(date).toLocaleTimeString('ru-RU', {
      hour: '2-digit',
      minute: '2-digit'
    });
  }

  function printTicket() {
    window.print();
  }

  const rows = seats.reduce((groups, seat) => {
    groups[seat.rowNumber] ??= [];
    groups[seat.rowNumber].push(seat);
    return groups;
  }, {});

  if (confirmation) {
    return (
      <main className="seat-page ticket-page">
        <section className="ticket-card">
          <div className="ticket-header">
            <span className="ticket-brand">CINEMA BOOKING</span>
            <span className="ticket-status">
              БРОНИРОВАНИЕ ПОДТВЕРЖДЕНО
            </span>
          </div>

          <div className="ticket-success">
            <span className="ticket-success-icon">✓</span>
            <div>
              <h1>Ваш билет готов!</h1>
              <p>Бронирование успешно оформлено.</p>
            </div>
          </div>

          <div className="ticket-movie">
            <span className="ticket-label">ФИЛЬМ</span>
            <h2>
              {confirmation?.eventTitle || confirmation?.EventTitle || 'Название фильма не указано'}
            </h2>
          </div>

          <div className="ticket-details">
            <div className="ticket-detail">
              <span className="ticket-label">ДАТА</span>
              <strong>{formatDate(confirmation.sessionStartTime)}</strong>
            </div>

            <div className="ticket-detail">
              <span className="ticket-label">ВРЕМЯ</span>
              <strong>{formatTime(confirmation.sessionStartTime)}</strong>
            </div>

            <div className="ticket-detail">
              <span className="ticket-label">ЗАЛ</span>
              <strong>{confirmation.hallName}</strong>
            </div>

            <div className="ticket-detail">
              <span className="ticket-label">МЕСТА</span>
              <strong>{confirmation.seats.join(', ')}</strong>
            </div>
          </div>

          <div className="ticket-venue">
            <span className="ticket-label">КИНОТЕАТР</span>
            <strong>{confirmation.venueName}</strong>
            <span>{confirmation.venueAddress}</span>
          </div>

          <div className="ticket-divider">
            <span></span>
            <span></span>
          </div>

          <div className="ticket-bottom">
            <div className="ticket-qr">
              <QRCodeSVG
                value={`CINEMA-BOOKING:${confirmation.bookingCode}`}
                size={150}
                level="M"
                includeMargin
              />
              <span>QR-код бронирования</span>
            </div>

            <div className="ticket-code">
              <span className="ticket-label">КОД БРОНИРОВАНИЯ</span>
              <strong>{confirmation.bookingCode}</strong>

              <span className="ticket-customer">
                Посетитель: {confirmation.customerName}
              </span>
            </div>
          </div>

          <p className="ticket-note">
            Сохраните билет и предъявите QR-код или код бронирования
            при посещении кинотеатра.
          </p>
        </section>

        <div className="ticket-actions">
          <button className="ticket-print-button" onClick={printTicket}>
            <span>▣</span> Распечатать / сохранить PDF
          </button>

          <button className="back-button" onClick={onBack}>
            Вернуться к сеансам
          </button>
        </div>
      </main>
    );
  }

  return (
    <main className="seat-page">
      <button className="back-button" onClick={onBack}>
        ← Назад к сеансам
      </button>

      <h1>Выбор мест</h1>
      <p className="seat-subtitle">
        Выберите от 1 до 5 мест в зале
      </p>

      {loading && <p>Загружаем схему зала...</p>}

      {!loading && loadError && (
        <p className="status-message error">{loadError}</p>
      )}

      {error && <p className="status-message error">{error}</p>}

      {!loading && !loadError && (
        <>
          <div className="screen">ЭКРАН</div>

          <div className="seats-container">
            {Object.entries(rows)
              .sort(([a], [b]) => Number(a) - Number(b))
              .map(([rowNumber, rowSeats]) => (
                <div className="seat-row" key={rowNumber}>
                  <span className="row-number">{rowNumber}</span>

                  {rowSeats.map((seat) => {
                    const isSelected = selectedSeats.includes(seat.id);

                    return (
                      <button
                        key={seat.id}
                        type="button"
                        className={`seat ${
                          !seat.isAvailable
                            ? 'occupied'
                            : isSelected
                              ? 'selected'
                              : 'available'
                        }`}
                        disabled={!seat.isAvailable || bookingLoading}
                        onClick={() => toggleSeat(seat)}
                        title={`Ряд ${seat.rowNumber}, место ${seat.seatNumber}`}
                      >
                        {seat.seatLabel || seat.seatNumber}
                      </button>
                    );
                  })}
                </div>
              ))}
          </div>

          <div className="seat-legend">
            <span><i className="legend-seat available"></i> Свободно</span>
            <span><i className="legend-seat selected"></i> Выбрано</span>
            <span><i className="legend-seat occupied"></i> Занято</span>
          </div>

          <div className="selected-info">
            <h2>Ваш выбор</h2>
            <p>Выбрано мест: {selectedSeats.length} из 5</p>
          </div>

          <form onSubmit={handleBooking} className="booking-form">
            <h2>Контактные данные</h2>

            <input
              type="text"
              placeholder="Ваше имя"
              value={customerName}
              onChange={(e) => setCustomerName(e.target.value)}
              required
              maxLength={100}
            />

            <input
              type="email"
              placeholder="Email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
              maxLength={150}
            />

            <input
              type="tel"
              placeholder="Телефон"
              value={phone}
              onChange={(e) => setPhone(e.target.value)}
              required
              maxLength={30}
            />

            <button
              type="submit"
              disabled={bookingLoading || selectedSeats.length === 0}
            >
              {bookingLoading ? 'Оформляем...' : 'Забронировать места'}
            </button>
          </form>
        </>
      )}
    </main>
  );
}

export default SeatSelectionPage;