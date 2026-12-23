import { defineConfig } from '@playwright/test';

/**
 * The real apps on the real API, with their own databases (ERP_SET), so a test never touches the data of a developer.
 * Each area runs in Arabic from right to left and in English from left to right.
 */
export const admin = 'http://localhost:4210';
export const adminSession = '../../.local/e2e/admin-session.json';
export const dashboard = 'http://localhost:4310';

const api = 'http://localhost:5081';
const env = { ERP_SET: 'e2e', ASPNETCORE_ENVIRONMENT: 'Development', DOTNET_ENVIRONMENT: 'Development', ASPNETCORE_URLS: api, ERP_API: api };
const root = '../..';

export default defineConfig({
  testDir: '.',
  timeout: 30_000,
  fullyParallel: true,
  forbidOnly: !!process.env['CI'],
  workers: 4,
  reporter: [['list'], ['html', { open: 'never' }]],
  use: { trace: 'retain-on-failure', viewport: { width: 1440, height: 900 } },
  projects: [
    // A code of the second step works once, so the platform admin signs in once for the whole run.
    { name: 'admin-session', testDir: 'kit', testMatch: 'admin-session.ts', metadata: { lang: 'ar' } },
    ...['foundation', 'settings'].flatMap((area) =>
      (['ar', 'en'] as const).map((lang) => ({ name: `${area}-${lang}`, testDir: area, metadata: { lang }, dependencies: ['admin-session'] })),
    ),
  ],
  webServer: [
    {
      command: 'dotnet run --project src/Hosts/Migrator -- --reset --seed test && dotnet run --project src/Hosts/Api --no-launch-profile',
      cwd: root, url: `${api}/health`, env, timeout: 180_000,
    },
    { command: 'npx ng serve admin --port 4210 --no-hmr', cwd: `${root}/web`, url: admin, env, timeout: 180_000 },
    { command: 'npx ng serve dashboard --port 4310 --no-hmr', cwd: `${root}/web`, url: dashboard, env, timeout: 180_000 },
  ],
});
