type SummaryCardsProps = {
  hasMessage: boolean;
  authorized: boolean;
};

export default function SummaryCards({ hasMessage, authorized }: SummaryCardsProps) {
  return (
    <section className="summary-grid" aria-label="Podsumowanie skrzynki">
      <article className="summary-card">
        <span className="summary-icon summary-icon-blue" aria-hidden="true">✉</span>
        <div>
          <p>Najnowsza wiadomość</p>
          <strong>{hasMessage ? "Dostępna" : "Brak danych"}</strong>
        </div>
      </article>
      <article className="summary-card">
        <span className="summary-icon summary-icon-red" aria-hidden="true">⚠</span>
        <div>
          <p>Potencjalny spam</p>
          <strong>Do analizy</strong>
        </div>
      </article>
      <article className="summary-card">
        <span className="summary-icon summary-icon-green" aria-hidden="true">✓</span>
        <div>
          <p>Status połączenia</p>
          <strong>{authorized ? "Aktywne" : "Niepołączone"}</strong>
        </div>
      </article>
    </section>
  );
}
