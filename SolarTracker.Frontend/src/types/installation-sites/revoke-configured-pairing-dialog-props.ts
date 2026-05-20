export type RevokeConfiguredPairingDialogProps = {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  siteName: string;
  pending: boolean;
  onConfirm: () => void;
};
