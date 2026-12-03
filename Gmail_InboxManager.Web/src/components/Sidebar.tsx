import "./Sidebar.css";

type SidebarProps = {
  authorized: boolean;
  loading: boolean;
  disconnecting: boolean;
  gmailAddress: string | null;
  onLogout: () => void;
};

export default function Sidebar({
  authorized,
  loading,
  disconnecting,
  gmailAddress,
  onLogout
}: SidebarProps) {
  return (
    <aside className="sidebar">
      <a className="brand" href="/" aria-label="Gmail Inbox Manager">
        <span className="brand-mark" aria-hidden="true">
          M
        </span>
        <span>
          <strong>Inbox Manager</strong>
          <small>Inteligentne filtrowanie</small>
        </span>
      </a>

      <nav className="navigation" aria-label="Nawigacja główna">
        <a className="nav-item nav-item-active" href="/">
          <span aria-hidden="true">⌂</span>
          Przegląd
        </a>
        <a className="nav-item" href="#messages">
          <span aria-hidden="true">✉</span>
          Wiadomości
        </a>
        <a className="nav-item" href="#filters">
          <span aria-hidden="true">≡</span>
          Filtry i reguły
        </a>
        <a className="nav-item" href="#security">
          <span aria-hidden="true">◆</span>
          Prywatność
        </a>
      </nav>

      <div className={`connection connection-${authorized ? "online" : "offline"}`}>
        <span className="status-dot" />
        <span className="connection-info">
          <strong>{authorized ? gmailAddress || "Gmail połączony" : "Gmail rozłączony"}</strong>
          <small>
            {disconnecting
              ? "Wylogowywanie..."
              : loading
              ? "Sprawdzanie..."
              : authorized
                ? "Połączone konto Gmail"
                : "Wymagana autoryzacja"}
          </small>
        </span>
        {authorized && (
          <button
            className="connection-logout"
            type="button"
            title="Wyloguj z aplikacji"
            aria-label="Wyloguj z aplikacji"
            onClick={onLogout}
            disabled={loading || disconnecting}
          >
            <svg
              aria-hidden="true"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              strokeWidth="1.8"
              strokeLinecap="round"
              strokeLinejoin="round"
            >
              <path d="M10 17l5-5-5-5M15 12H3" />
              <path d="M12 3h6a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2h-6" />
            </svg>
          </button>
        )}
      </div>
    </aside>
  );
}
