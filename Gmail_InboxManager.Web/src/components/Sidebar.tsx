type SidebarProps = {
  authorized: boolean;
  loading: boolean;
};

export default function Sidebar({ authorized, loading }: SidebarProps) {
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
        <span>
          <strong>{authorized ? "Gmail połączony" : "Gmail rozłączony"}</strong>
          <small>
            {loading
              ? "Sprawdzanie..."
              : authorized
                ? "Synchronizacja aktywna"
                : "Wymagana autoryzacja"}
          </small>
        </span>
      </div>
    </aside>
  );
}
