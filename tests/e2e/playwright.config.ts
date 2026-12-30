import { defineConfig } from '@playwright/test';

/**
 * The real apps on the real API, with their own databases (ERP_SET), so a test never touches the data of a developer.
 * The API has one more list, for the shared parts (tests/Kits/SampleApi).
 * Each area runs in Arabic from right to left and in English from left to right.
 *
 * Two runs at the same time, such as in two worktrees, need different places: E2E_SLOT=1 gives other ports and databases.
 */
const slot = Number(process.env['E2E_SLOT'] ?? 0);
export const set = slot ? `e2e${slot}` : 'e2e';
export const admin = `http://localhost:${4210 + slot}`;
export const adminSession = `../../.local/${set}/admin-session.json`;
export const dashboard = `http://localhost:${4310 + slot}`;
export const ownerSession = `../../.local/${set}/owner-session.json`;

const api = `http://localhost:${5081 + slot}`;
const env = { ERP_SET: set, ASPNETCORE_ENVIRONMENT: 'Development', DOTNET_ENVIRONMENT: 'Development', ASPNETCORE_URLS: api, ERP_API: api };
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
    // A code of the second step works once, and one address may not sign in too often. So most tests share these sessions.
    { name: 'sessions', testDir: 'kit', testMatch: 'sessions.ts', metadata: { lang: 'ar' } },
    ...['foundation', 'settings'].flatMap((area) =>
      (['ar', 'en'] as const).map((lang) => ({
        name: `${area}-${lang}`,
        testDir: area,
        metadata: { lang },
        // The settings of the platform are one for everybody, so there the two languages take turns.
        dependencies: area === 'settings' && lang === 'en' ? ['sessions', 'settings-ar'] : ['sessions'],
      })),
    ),
  ],
  webServer: [
    {
      command: 'dotnet run --project src/Hosts/Migrator -- --reset --seed test && dotnet run --project tests/Kits/SampleApi --no-launch-profile',
      cwd: root, url: `${api}/health`, env, timeout: 180_000,
    },
    { command: `npx ng serve admin --port ${4210 + slot} --no-hmr`, cwd: `${root}/web`, url: admin, env, timeout: 180_000 },
    { command: `npx ng serve dashboard --port ${4310 + slot} --no-hmr`, cwd: `${root}/web`, url: dashboard, env, timeout: 180_000 },
  ],
});
