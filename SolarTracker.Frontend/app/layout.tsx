import type { Metadata } from "next";
import type { ReactNode } from "react";
import { Sidebar } from "@/components/shared/sidebar/Sidebar";
import { Providers } from "./providers";
import "./globals.css";

export const metadata: Metadata = {
  title: "SolarTracker Dashboard",
  description: "Dashboard fuer die SolarTracker Minimal API.",
};

export default function RootLayout({ children }: { children: ReactNode }) {
  return (
    <html lang="de" suppressHydrationWarning>
      <body>
        <Providers>
          <div className="flex h-screen overflow-hidden bg-background">
            <Sidebar />
            <main className="flex-1 overflow-y-auto scroll-smooth" data-main-scroll-container>
              <div className="p-8">{children}</div>
            </main>
          </div>
        </Providers>
      </body>
    </html>
  );
}
