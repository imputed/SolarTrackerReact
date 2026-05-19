import type { SoCDevicePairingPending } from "@/lib/schemas";

export function partitionPendingPairings(pairings: ReadonlyArray<SoCDevicePairingPending>) {
  const newPairings: SoCDevicePairingPending[] = [];
  const reconnectingPairings: SoCDevicePairingPending[] = [];

  for (const pairing of pairings) {
    if (pairing.matchedDevice) {
      reconnectingPairings.push(pairing);
    } else {
      newPairings.push(pairing);
    }
  }

  return { newPairings, reconnectingPairings };
}
