import type { ReactNode } from "react";

export type PageHeaderProps = {
  title: string;
  description?: string;
  children?: ReactNode;
  className?: string;
};
