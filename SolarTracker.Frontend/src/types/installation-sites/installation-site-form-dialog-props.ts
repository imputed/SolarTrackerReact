import type { UseFormReturn } from "react-hook-form";
import type { CreateInstallationSiteFormValues } from "@/lib/schemas";

export type InstallationSiteFormDialogProps = {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  form: UseFormReturn<CreateInstallationSiteFormValues>;
  onSubmit: (values: CreateInstallationSiteFormValues) => void;
  onCancelEdit: () => void;
  isEditing: boolean;
  isSubmitting: boolean;
  updateSitePending: boolean;
  createSitePending: boolean;
};
