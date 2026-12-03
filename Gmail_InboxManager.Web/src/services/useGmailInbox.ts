import { useEffect, useState } from "react";
import { disconnectGmail, fetchLatestMessage } from "../api/gmailApi";
import type { GmailMessage } from "../models/GmailMessage";

export function useGmailInbox() {
  const [authorized, setAuthorized] = useState(false);
  const [loading, setLoading] = useState(true);
  const [disconnecting, setDisconnecting] = useState(false);
  const [gmailAddress, setGmailAddress] = useState<string | null>(null);
  const [message, setMessage] = useState<GmailMessage | null>(null);
  const [error, setError] = useState("");

  async function loadLatestMessage() {
    setError("");

    try {
      const result = await fetchLatestMessage();
      setAuthorized(result.authorized);
      setGmailAddress(result.gmailAddress);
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

  async function logout() {
    setDisconnecting(true);
    setError("");

    try {
      await disconnectGmail();
      setAuthorized(false);
      setGmailAddress(null);
      setMessage(null);
    } catch (requestError: unknown) {
      setError(
        requestError instanceof Error
          ? requestError.message
          : "Wystąpił nieznany błąd podczas wylogowywania z Gmail."
      );
    } finally {
      setDisconnecting(false);
    }
  }

  useEffect(() => {
    void checkStatus();
  }, []);

  return {
    authorized,
    loading,
    disconnecting,
    gmailAddress,
    message,
    error,
    loadLatestMessage,
    logout
  };
}
