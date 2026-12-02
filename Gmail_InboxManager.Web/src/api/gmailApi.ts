import type { GmailMessage } from "../models/GmailMessage";

const API_BASE_URL = "https://localhost:7202";

export type LatestMessageResult = {
  authorized: boolean;
  message: GmailMessage | null;
};

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === "object" && value !== null;
}

export async function fetchLatestMessage(): Promise<LatestMessageResult> {
  const response = await fetch(`${API_BASE_URL}/api/test-gmail`);

  if (response.status === 401) {
    return { authorized: false, message: null };
  }

  if (!response.ok) {
    throw new Error(`Nie udało się pobrać wiadomości (${response.status}).`);
  }

  const contentType = response.headers.get("content-type") ?? "";
  if (!contentType.includes("application/json")) {
    return { authorized: false, message: null };
  }

  const payload: unknown = await response.json();
  const message =
    isRecord(payload) && typeof payload.id === "string"
      ? {
          id: payload.id,
          temat: typeof payload.temat === "string" ? payload.temat : undefined,
          tresc: typeof payload.tresc === "string" ? payload.tresc : undefined
        }
      : null;

  return { authorized: true, message };
}

export function connectGmail(): void {
  window.location.assign(`${API_BASE_URL}/login`);
}
