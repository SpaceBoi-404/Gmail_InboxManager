import type { GmailMessage } from "../models/GmailMessage";

const API_BASE_URL = "https://localhost:7202";

export type LatestMessageResult = {
  authorized: boolean;
  gmailAddress: string | null;
  message: GmailMessage | null;
};

function isRecord(value: unknown): value is Record<string, unknown> {
  return typeof value === "object" && value !== null;
}

export async function fetchLatestMessage(): Promise<LatestMessageResult> {
  const response = await fetch(`${API_BASE_URL}/api/test-gmail`, {
    credentials: "include"
  });

  if (response.status === 401) {
    return { authorized: false, gmailAddress: null, message: null };
  }

  if (!response.ok) {
    throw new Error(`Nie udało się pobrać wiadomości (${response.status}).`);
  }

  const contentType = response.headers.get("content-type") ?? "";
  if (!contentType.includes("application/json")) {
    return { authorized: false, gmailAddress: null, message: null };
  }

  const payload: unknown = await response.json();
  const gmailAddress =
    isRecord(payload) && typeof payload.gmailAddress === "string"
      ? payload.gmailAddress
      : null;
  const message =
    isRecord(payload) && typeof payload.id === "string"
      ? {
          id: payload.id,
          temat: typeof payload.temat === "string" ? payload.temat : undefined,
          tresc: typeof payload.tresc === "string" ? payload.tresc : undefined
        }
      : null;

  return { authorized: true, gmailAddress, message };
}

export function connectGmail(): void {
  window.location.assign(`${API_BASE_URL}/login`);
}

export async function disconnectGmail(): Promise<void> {
  const response = await fetch(`${API_BASE_URL}/api/logout`, {
    method: "POST",
    credentials: "include",
    headers: {
      "X-Requested-With": "XMLHttpRequest"
    }
  });

  if (!response.ok) {
    throw new Error(`Nie udało się wylogować z Gmail (${response.status}).`);
  }
}
