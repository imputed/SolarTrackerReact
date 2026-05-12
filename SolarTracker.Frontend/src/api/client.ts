import axios from "axios";

type ProblemDetails = {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
};

const apiBaseUrl = import.meta.env.VITE_API_BASE_URL?.trim() || "/api";

function getErrorMessage(error: unknown): string {
  if (!axios.isAxiosError(error)) {
    return error instanceof Error ? error.message : "Unbekannter Fehler";
  }

  const responseData = error.response?.data as ProblemDetails | undefined;
  const validationErrors = responseData?.errors
    ? Object.values(responseData.errors)
        .flat()
        .join(" ")
    : undefined;

  return (
    validationErrors ||
    responseData?.detail ||
    responseData?.title ||
    error.message ||
    "Unbekannter Fehler"
  );
}

export const apiClient = axios.create({
  baseURL: apiBaseUrl,
  headers: {
    "Content-Type": "application/json",
  },
  timeout: 15_000,
});

export function getApiBaseUrl(): string {
  return apiBaseUrl;
}

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    const message = getErrorMessage(error);
    console.error("[API Error]", message);
    return Promise.reject(new Error(message));
  }
);
