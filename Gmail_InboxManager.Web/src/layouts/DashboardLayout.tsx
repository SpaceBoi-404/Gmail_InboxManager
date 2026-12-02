import type { ReactNode } from "react";
import { connectGmail } from "../api/gmailApi";
import Sidebar from "../components/Sidebar";

type DashboardLayoutProps = {
  authorized: boolean;
  loading: boolean;
  error: string;
  onRefresh: () => void;
  children: ReactNode;
};

export default function DashboardLayout({
  authorized,
  loading,
  error,
  onRefresh,
  children
}: DashboardLayoutProps) {
  return (
    <div className="app-shell">
      <Sidebar authorized={authorized} loading={loading} />

      <main className="main-content">
        <header className="topbar">
          <div>
            <p className="eyebrow">Panel zarządzania</p>
            <h1>Przegląd skrzynki</h1>
          </div>
          <div className="topbar-actions">
            {authorized ? (
              <button className="button button-secondary" type="button" onClick={onRefresh}>
                Odśwież
              </button>
            ) : (
              <button className="button button-primary" type="button" onClick={connectGmail}>
                Połącz z Gmail
              </button>
            )}
          </div>
        </header>

        {error && <p className="error">{error}</p>}
        {children}
      </main>
    </div>
  );
}
