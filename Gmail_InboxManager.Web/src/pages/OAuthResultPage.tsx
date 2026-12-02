import { useEffect } from "react";
import { connectGmail } from "../api/gmailApi";

const REDIRECT_DELAY_MS = 3500;

type OAuthResultPageProps = {
  status: "success" | "error";
  reason: string | null;
};

export default function OAuthResultPage({ status, reason }: OAuthResultPageProps) {
  const succeeded = status === "success";

  useEffect(() => {
    const timeoutId = window.setTimeout(() => {
      window.location.replace("/");
    }, REDIRECT_DELAY_MS);

    return () => window.clearTimeout(timeoutId);
  }, []);

  return (
    <main className="oauth-result-page">
      <section
        className={`oauth-result-card ${succeeded ? "oauth-result-success" : "oauth-result-error"}`}
        role={succeeded ? "status" : "alert"}
        aria-live="polite"
      >
        <span className="oauth-result-icon" aria-hidden="true">
          {succeeded ? "✓" : "!"}
        </span>
        <p className="eyebrow">{succeeded ? "Autoryzacja zakończona" : "Problem z autoryzacją"}</p>
        <h1>{succeeded ? "Gmail został połączony" : "Nie udało się połączyć z Gmail"}</h1>
        <p className="oauth-result-description">
          {succeeded
            ? "Twoje konto zostało połączone. Za chwilę wrócisz do dashboardu."
            : reason === "access_denied"
              ? "Nie udzielono wymaganych uprawnień. Za chwilę wrócisz do dashboardu albo możesz spróbować ponownie."
              : "Wystąpił problem podczas autoryzacji. Za chwilę wrócisz do dashboardu albo możesz spróbować ponownie."}
        </p>
        <div className="oauth-result-actions">
          <button
            className="button button-primary"
            type="button"
            onClick={() => window.location.replace("/")}
          >
            {succeeded ? "Przejdź do dashboardu" : "Wróć do dashboardu"}
          </button>
          {!succeeded && (
            <button className="button button-secondary" type="button" onClick={connectGmail}>
              Spróbuj ponownie
            </button>
          )}
        </div>
        <div className="oauth-progress-track" aria-hidden="true">
          <span
            className="oauth-progress-bar"
            style={{ animationDuration: `${REDIRECT_DELAY_MS}ms` }}
          />
        </div>
      </section>
    </main>
  );
}
