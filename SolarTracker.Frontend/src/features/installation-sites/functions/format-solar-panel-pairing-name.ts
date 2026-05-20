export function formatSolarPanelPairingName(
  panelId: number,
  pairingDeviceName: string | null | undefined,
) {
  const trimmed = pairingDeviceName?.trim();
  if (trimmed) {
    return trimmed;
  }

  return `#${panelId}`;
}
