import { defineConfig, devices } from '@playwright/test';

export default defineConfig({
  testDir: './tests',
  fullyParallel: true,
  forbidOnly: !!process.env.CI,
  retries: process.env.CI ? 2 : 0,
  workers: process.env.CI ? 1 : undefined,
  reporter: 'html',
  expect: {
    timeout: 5000,
    toHaveScreenshot: {
      maxDiffPixels: 100, // Tillåt en liten skillnad i pixlar
      threshold: 0.2,     // Tröskelvärde för känslighet
    },
  },

  use: {
    baseURL: 'http://localhost:4000',
    trace: 'on-first-retry',
    screenshot: 'only-on-failure',
  },

  projects: [
    // Desktop
    {
      name: 'chromium-desktop-dark',
      use: { ...devices['Desktop Chrome'], colorScheme: 'dark' },
    },
    {
      name: 'chromium-desktop-light',
      use: { ...devices['Desktop Chrome'], colorScheme: 'light' },
    },
    // Tablet
    {
      name: 'chromium-tablet-dark',
      use: { ...devices['iPad (gen 7)'], browserName: 'chromium', colorScheme: 'dark' },
    },
    {
      name: 'chromium-tablet-light',
      use: { ...devices['iPad (gen 7)'], browserName: 'chromium', colorScheme: 'light' },
    },
    // Mobile
    {
      name: 'chromium-mobile-dark',
      use: { ...devices['Pixel 5'], colorScheme: 'dark' },
    },
    {
      name: 'chromium-mobile-light',
      use: { ...devices['Pixel 5'], colorScheme: 'light' },
    },
  ],

  webServer: {
    command: 'dotnet run --no-launch-profile --project BlogPownas/BlogPownas.csproj',
    url: 'http://localhost:4000',
    env: {
      ASPNETCORE_ENVIRONMENT: 'Development',
      ASPNETCORE_URLS: 'http://localhost:4000',
      BEVEL_PATH_BASE: '',
    },
    reuseExistingServer: !process.env.CI,
    timeout: 120 * 1000,
  },
});
