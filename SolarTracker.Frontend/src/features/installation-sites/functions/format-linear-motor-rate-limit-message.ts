export function formatLinearMotorRateLimitMessage(retryAfter: string | undefined) {
  const seconds = retryAfter ? Number.parseInt(retryAfter, 10) : 1;
  const safeSeconds = Number.isFinite(seconds) && seconds > 0 ? seconds : 1;
  return `Bitte warte ${safeSeconds} Sekunde, bevor du dieses Panel erneut bewegst.`;
}
