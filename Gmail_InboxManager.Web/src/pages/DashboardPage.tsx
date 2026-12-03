import AutomationPanels from "../components/AutomationPanels";
import MessagePanel from "../components/MessagePanel";
import SummaryCards from "../components/SummaryCards";
import DashboardLayout from "../layouts/DashboardLayout";
import { useGmailInbox } from "../services/useGmailInbox";

export default function DashboardPage() {
  const {
    authorized,
    loading,
    disconnecting,
    gmailAddress,
    message,
    error,
    loadLatestMessage,
    logout
  } = useGmailInbox();

  return (
    <DashboardLayout
      authorized={authorized}
      loading={loading}
      disconnecting={disconnecting}
      gmailAddress={gmailAddress}
      error={error}
      onRefresh={loadLatestMessage}
      onLogout={logout}
    >
      <SummaryCards hasMessage={Boolean(message?.id)} authorized={authorized} />
      <section className="content-grid">
        <MessagePanel authorized={authorized} loading={loading} message={message} />
        <AutomationPanels />
      </section>
    </DashboardLayout>
  );
}
