import "server-only";
import type { z, ZodTypeAny } from "zod";

export function getBackendBaseUrl(): string {
  const raw = process.env.API_BASE_URL?.trim();

  if (!raw) {
    throw new Error(
      "API_BASE_URL is not configured. Set API_BASE_URL on the Next.js server (e.g. http://backend:8080 in Docker Compose).",
    );
  }

  return raw.replace(/\/+$/, "");
}

export interface BackendFetchOptions {
  method?: "GET" | "POST" | "PUT" | "PATCH" | "DELETE";
  body?: unknown;
  searchParams?: Record<string, string | number | boolean | undefined>;
  revalidate?: number | false;
  signal?: AbortSignal;
  headers?: Record<string, string>;
}

function buildUrl(path: string, searchParams?: BackendFetchOptions["searchParams"]): string {
  const normalisedPath = path.startsWith("/") ? path : `/${path}`;
  const url = new URL(`${getBackendBaseUrl()}/api/v1${normalisedPath}`);

  if (searchParams) {
    for (const [key, value] of Object.entries(searchParams)) {
      if (value !== undefined) {
        url.searchParams.set(key, String(value));
      }
    }
  }

  return url.toString();
}

export async function backendFetch<TSchema extends ZodTypeAny>(
  path: string,
  schema: TSchema,
  options: BackendFetchOptions = {},
): Promise<z.infer<TSchema>> {
  const { method = "GET", body, searchParams, revalidate, signal, headers } = options;

  const response = await fetch(buildUrl(path, searchParams), {
    method,
    headers: {
      Accept: "application/json",
      ...(body !== undefined ? { "Content-Type": "application/json" } : {}),
      ...headers,
    },
    body: body === undefined ? undefined : JSON.stringify(body),
    next: revalidate === undefined ? undefined : { revalidate: revalidate === false ? false : revalidate },
    cache: revalidate === undefined ? "no-store" : undefined,
    signal,
  });

  if (!response.ok) {
    const text = await response.text();
    throw new Error(
      `Backend request failed (${response.status} ${response.statusText}) for ${method} ${path}: ${text.slice(0, 500)}`,
    );
  }

  if (response.status === 204) {
    return schema.parse(undefined);
  }

  const json = await response.json();
  return schema.parse(json);
}
