import { createBrowserRouter } from "react-router-dom";
import { RootLayout } from "@/components/shared/RootLayout";
import { DashboardPage } from "@/pages/DashboardPage";
import { FilesPage } from "@/pages/FilesPage";
import { DetectionsPage } from "@/pages/DetectionsPage";
import { SettingsPage } from "@/pages/SettingsPage";

export const router = createBrowserRouter([
  {
    path: "/",
    element: <RootLayout />,
    children: [
      { index: true, element: <DashboardPage /> },
      { path: "installation-sites", element: <FilesPage /> },
      { path: "solar-panels", element: <DetectionsPage /> },
      { path: "configuration", element: <SettingsPage /> },
    ],
  },
]);
