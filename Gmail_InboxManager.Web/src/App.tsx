import OAuthResultPage from "./pages/OAuthResultPage";
import DashboardPage from "./pages/DashboardPage";

export default function App() {
  const searchParams = new URLSearchParams(window.location.search);
  const oauthStatus = searchParams.get("oauth");

  if (oauthStatus === "success" || oauthStatus === "error") {
    return (
      <OAuthResultPage
        status={oauthStatus}
        reason={searchParams.get("reason")}
      />
    );
  }

  return <DashboardPage />;
}
