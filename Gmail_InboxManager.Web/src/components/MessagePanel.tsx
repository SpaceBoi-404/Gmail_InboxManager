import { connectGmail } from "../api/gmailApi";
import type { GmailMessage } from "../models/GmailMessage";

type MessagePanelProps = {
  authorized: boolean;
  loading: boolean;
  message: GmailMessage | null;
};

export default function MessagePanel({ authorized, loading, message }: MessagePanelProps) {
  return (
    <article className="panel-card message-panel" id="messages">
      <header className="card-header">
        <div>
          <p className="eyebrow">Szybki podgląd</p>
          <h2>Najnowsza wiadomość</h2>
        </div>
        {authorized && <span className="badge badge-success">Połączono</span>}
      </header>

      {!authorized && !loading ? (
        <div className="empty-state">
          <span className="empty-icon" aria-hidden="true">✉</span>
          <h3>Połącz aplikację z Gmail</h3>
          <p>Zaloguj się przez Google, aby pobrać najnowszą wiadomość ze swojej skrzynki.</p>
          <button className="button button-primary" type="button" onClick={connectGmail}>
            Rozpocznij logowanie
          </button>
        </div>
      ) : loading ? (
        <div className="empty-state">
          <span className="empty-icon" aria-hidden="true">…</span>
          <h3>Sprawdzanie połączenia</h3>
        </div>
      ) : message?.id ? (
        <div className="message-preview">
          <p className="message-id">ID: {message.id}</p>
          <h3>{message.temat || "(Brak tematu)"}</h3>
          <div className="message-body">{message.tresc || "(Brak treści)"}</div>
        </div>
      ) : (
        <div className="empty-state">
          <span className="empty-icon" aria-hidden="true">✓</span>
          <h3>Brak wiadomości do wyświetlenia</h3>
          <p>Połączona skrzynka nie zawiera wiadomości lub nie udało się ich pobrać.</p>
        </div>
      )}
    </article>
  );
}
