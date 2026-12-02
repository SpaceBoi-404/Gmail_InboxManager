import AutomationPanels from "../components/AutomationPanels";
import MessagePanel from "../components/MessagePanel";
import SummaryCards from "../components/SummaryCards";
import DashboardLayout from "../layouts/DashboardLayout";
import { useGmailInbox } from "../services/useGmailInbox";

export default function DashboardPage() {
  const { authorized, loading, message, error, loadLatestMessage } = useGmailInbox();

  return (
    <DashboardLayout
      authorized={authorized}
      loading={loading}
      error={error}
      onRefresh={loadLatestMessage}
    >
      <SummaryCards hasMessage={Boolean(message?.id)} authorized={authorized} />
      <section className="content-grid">
        <MessagePanel authorized={authorized} loading={loading} message={message} />
        <AutomationPanels />
      </section>
    </DashboardLayout>
  );
}
