export default function AutomationPanels() {
  return (
    <aside className="side-panels">
      <section className="panel-card" id="filters">
        <header className="card-header">
          <div>
            <p className="eyebrow">Automatyzacja</p>
            <h2>Filtry i reguły</h2>
          </div>
        </header>
        <div className="rule-list">
          <div className="rule-row">
            <span className="rule-icon" aria-hidden="true">◎</span>
            <div>
              <strong>Kody 2FA</strong>
              <small>Wykrywanie i propozycja usunięcia</small>
            </div>
            <span className="badge">Wkrótce</span>
          </div>
          <div className="rule-row">
            <span className="rule-icon" aria-hidden="true">⌕</span>
            <div>
              <strong>Niechciani nadawcy</strong>
              <small>Analiza zaangażowania</small>
            </div>
            <span className="badge">Wkrótce</span>
          </div>
          <div className="rule-row">
            <span className="rule-icon" aria-hidden="true">!</span>
            <div>
              <strong>Kwarantanna spamu</strong>
              <small>Ocena przed wykonaniem działania</small>
            </div>
            <span className="badge">Wkrótce</span>
          </div>
        </div>
      </section>

      <section className="panel-card privacy-card" id="security">
        <p className="eyebrow">Bezpieczeństwo</p>
        <h2>Kontrola należy do Ciebie</h2>
        <p>
          Każda propozycja filtrowania, blokady lub usunięcia powinna zostać
          potwierdzona przez użytkownika.
        </p>
      </section>
    </aside>
  );
}
