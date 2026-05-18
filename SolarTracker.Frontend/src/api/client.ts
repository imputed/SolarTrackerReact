import axios from "axios";

type ProblemDetails = {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
};

const apiBaseUrl = "/api/v1";

export class ApiClientError extends Error {
  constructor(
    message: string,
    public readonly status?: number,
    public readonly retryAfter?: string,
  ) {
    super(message);
    this.name = "ApiClientError";
  }
}

export function isApiClientError(error: unknown): error is ApiClientError {
  return error instanceof ApiClientError;
}

function getErrorMessage(error: unknown): string {
  if (!axios.isAxiosError(error)) {
    return error instanceof Error ? error.message : "Unbekannter Fehler";
  }

  const responseData = error.response?.data as ProblemDetails | undefined;
  const validationErrors = responseData?.errors
    ? Object.values(responseData.errors).flat().join(" ")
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
    const status = axios.isAxiosError(error) ? error.response?.status : undefined;
    const retryAfter = axios.isAxiosError(error)
      ? error.response?.headers["retry-after"]
      : undefined;
    return Promise.reject(new ApiClientError(message, status, retryAfter));
  },
);
