import type { SoCDevicePairingPending } from "@/lib/schemas";

export type MatchedPairingReconnectCardProps = {
  pairing: SoCDevicePairingPending;
  busy: boolean;
  errorMessage: string | null;
};
