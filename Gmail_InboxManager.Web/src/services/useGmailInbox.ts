import { useEffect, useState } from "react";
import { fetchLatestMessage } from "../api/gmailApi";
import type { GmailMessage } from "../models/GmailMessage";

export function useGmailInbox() {
  const [authorized, setAuthorized] = useState(false);
  const [loading, setLoading] = useState(true);
  const [message, setMessage] = useState<GmailMessage | null>(null);
  const [error, setError] = useState("");

  async function loadLatestMessage() {
    setError("");

    try {
      const result = await fetchLatestMessage();
      setAuthorized(result.authorized);
      setMessage(result.message);
    } catch (requestError: unknown) {
      setError(
        requestError instanceof Error
          ? requestError.message
          : "Wystąpił nieznany błąd podczas pobierania wiadomości."
      );
    }
  }

  async function checkStatus() {
    setLoading(true);
    setError("");

    try {
      await loadLatestMessage();
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    void checkStatus();
  }, []);

  return { authorized, loading, message, error, loadLatestMessage };
}
