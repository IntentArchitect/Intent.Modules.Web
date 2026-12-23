// End-to-end test of per-area Layouts: clicks every link in AngularAreasApp and checks the Page, its area's Layout and
// its route. Signs in through sign-in-server.mjs, which it starts when nothing is listening yet.
// Usage: node areas-e2e.mjs [frontendUrl] [evidenceDir]
import { chromium } from 'playwright';
import path from 'node:path';
import { USERS, startSignInServer } from './sign-in-server.mjs';

const BASE = (process.argv[2] ?? 'http://localhost:4200').replace(/\/$/, '');
const EVIDENCE = process.argv[3];
const DENIED = { route: '/account/access-denied', title: 'Access denied', layout: null };

// Each Page Home links to. `needs` holds the roles its area and the Page require together.
const PAGES = [
  { link: 'Home', route: '/', title: 'Home page', layout: 'Public', needs: [] },
  { link: 'Not found', route: '/does-not-exist', title: 'Not found page', layout: 'Public', needs: [] },
  { link: 'Admin dashboard', route: '/admin', title: 'Admin dashboard page', layout: 'Admin', needs: ['Admin'] },
  { link: 'Users', route: '/admin/users', title: 'Users page', layout: 'Admin', needs: ['Admin'] },
  { link: 'Usage report', route: '/admin/reports/usage', title: 'Usage report page', layout: 'Admin', needs: ['Admin'] },
  { link: 'Tenants', route: '/admin/tenants', title: 'Tenants page', layout: 'Admin', needs: ['Admin', 'SuperAdmin'] },
  { link: 'Carriers', route: '/partner/carriers', title: 'Carriers page', layout: 'Partner', needs: ['CarrierUser'] },
  { link: 'Quarry details', route: '/partner/quarries/42', title: 'Quarry details page', layout: 'Partner', needs: ['QuarryUser'], shows: 'Showing quarry 42' },
  { link: 'Sign in', route: '/account/sign-in', title: 'Sign in page', layout: null, needs: [] },
  { link: 'Register', route: '/account/register', title: 'Register page', layout: null, needs: [] },
  { link: 'Access denied', route: '/account/access-denied', title: 'Access denied', layout: null, needs: [] },
  { link: 'Example page', route: '/example-page/hello', title: 'Example page', layout: null, needs: [], shows: 'hello' }
];
const pageAt = route => PAGES.find(p => p.route === route);

// The menu each Layout shows a user with every role, and the Page to see it from.
const MENUS = [
  { layout: 'Public', from: '/', routes: ['/', '/partner/carriers', '/admin'] },
  { layout: 'Admin', from: '/admin', routes: ['/', '/admin', '/admin/reports/usage', '/admin/tenants', '/admin/users'] },
  { layout: 'Partner', from: '/partner/carriers', routes: ['/', '/partner/carriers'] }
];
const MENU_LINKS = '.layout-header a, .layout-sider a';

const results = [];
async function check(name, action) {
  try {
    await action();
    results.push(true);
    console.log(`PASS  ${name}`);
  } catch (error) {
    results.push(false);
    console.log(`FAIL  ${name}  (${String(error?.message ?? error).split('\n')[0]})`);
  }
}
function assertEqual(actual, expected, what) {
  if (JSON.stringify(actual) !== JSON.stringify(expected)) {
    throw new Error(`${what}: expected ${JSON.stringify(expected)}, got ${JSON.stringify(actual)}`);
  }
}

let signInServer = null;
try {
  signInServer = await startSignInServer();
} catch (error) {
  if (error.code !== 'EADDRINUSE') {
    throw error;
  }
}

const browser = await chromium.launch({ channel: 'msedge', headless: true });
const consoleErrors = [];

async function newPage(recordVideo = false, viewport = { width: 1280, height: 800 }) {
  const context = await browser.newContext({
    viewport,
    ...(recordVideo && EVIDENCE ? { recordVideo: { dir: EVIDENCE, size: { width: 1280, height: 800 } } } : {})
  });
  const page = await context.newPage();
  page.setDefaultTimeout(5000);
  page.on('console', message => message.type() === 'error' && consoleErrors.push(`${message.text()} ${message.location().url}`));
  page.on('pageerror', error => consoleErrors.push(error.message));
  return page;
}

async function expectPage(page, { route, title, layout, shows }) {
  await page.waitForURL(BASE + route);
  await page.locator('h1').filter({ hasText: new RegExp(`^\\s*${title}\\s*$`) }).waitFor();
  const layouts = (await page.locator('.app-name').allTextContents()).map(text => text.split('·')[1].trim());
  assertEqual(layouts, layout ? [`${layout} area`] : [], 'Layouts on screen');
  if (shows) {
    await page.getByText(shows).first().waitFor();
  }
}
const homeLink = (page, { link }) => page.locator('app-home').getByRole('link', { name: link, exact: true });
async function signIn(page, user) {
  await page.getByRole('button', { name: 'Sign in', exact: true }).click();
  await page.locator(`[data-user=${user}]`).click();
  await page.locator('app-home').getByText(`Signed in as ${USERS[user].name}.`).waitFor();
}
async function screenshot(page, name) {
  if (EVIDENCE) {
    await page.screenshot({ path: path.join(EVIDENCE, `${name}.png`) });
  }
}

// The parts below use separate browser contexts, so they run side by side.
await Promise.all([signedOut(), everyLink(), theme(), phone(), ...Object.keys(USERS).filter(id => id !== 'all').map(rolesOf)]);
await check('No console errors', async () => assertEqual(consoleErrors, [], 'errors'));

await browser.close();
signInServer?.closeAllConnections();
signInServer?.close();
const failed = results.filter(ok => !ok).length;
console.log(`\n${results.length - failed} passed, ${failed} failed`);
process.exitCode = failed ? 1 : 0;

// 1. Signed out
async function signedOut() {
  await check('Home links to exactly the Pages in this test', async () => {
    const page = await newPage();
    await page.goto(BASE);
    await expectPage(page, pageAt('/'));
    const hrefs = await page.locator('app-home a').evaluateAll(links => links.map(a => a.getAttribute('href')));
    assertEqual(hrefs.sort(), PAGES.map(p => p.route).sort(), 'links');
  });
  for (const target of PAGES) {
    const guarded = target.needs.length > 0;
    await check(`Signed out: ${target.link} ${guarded ? 'asks to sign in, then opens' : 'opens'}`, async () => {
      const page = await newPage();
      await page.goto(BASE);
      await homeLink(page, target).click();
      if (guarded) {
        await page.locator('[data-user=all]').click();
      }
      await expectPage(page, target);
      await page.context().close();
    });
  }
}

// 2. Every link, signed in with every role, without the app reloading
async function everyLink() {
  const main = await newPage(true);
  await main.goto(BASE);
  await check('Sign in from the header', () => signIn(main, 'all'));
  await main.evaluate(() => { window.notReloaded = true; });
  for (const target of PAGES) {
    await check(`Home > ${target.link}: "${target.title}" in ${target.layout ? `the ${target.layout} Layout` : 'no Layout'}, and back`, async () => {
      await homeLink(main, target).click();
      await expectPage(main, target);
      await screenshot(main, target.link.toLowerCase().replaceAll(' ', '-'));
      if (target.route !== '/') {
        await main.getByRole('link', { name: /^(All Pages|Go to the home page)$/ }).click();
        await expectPage(main, pageAt('/'));
      }
    });
  }
  for (const menu of MENUS) {
    const open = async () => {
      await main.getByRole('link', { name: /^(Home|All Pages)$/ }).first().click();
      await homeLink(main, pageAt(menu.from)).click();
      await expectPage(main, pageAt(menu.from));
    };
    await check(`${menu.layout} Layout's menu lists its Pages`, async () => {
      await open();
      const hrefs = await main.locator(MENU_LINKS).evaluateAll(links => links.map(a => a.getAttribute('href')));
      assertEqual(hrefs, menu.routes, 'menu');
    });
    for (const route of menu.routes) {
      await check(`${menu.layout} menu > ${pageAt(route).link}`, async () => {
        await open();
        await main.locator(MENU_LINKS).and(main.locator(`[href="${route}"]`)).click();
        await expectPage(main, pageAt(route));
      });
    }
  }
  await check('Back and Forward swap the Layout between areas', async () => {
    const visited = ['/admin/users', '/', '/partner/carriers'].map(pageAt);
    await main.getByRole('link', { name: /^(Home|All Pages)$/ }).first().click();
    await homeLink(main, visited[0]).click();
    await expectPage(main, visited[0]);
    await main.getByRole('link', { name: 'All Pages' }).click();
    await homeLink(main, visited[2]).click();
    await expectPage(main, visited[2]);
    for (const step of [visited[1], visited[0]]) {
      await main.goBack();
      await expectPage(main, step);
    }
    for (const step of [visited[1], visited[2]]) {
      await main.goForward();
      await expectPage(main, step);
    }
  });
  await check('No click reloaded the app', async () => {
    assertEqual(await main.evaluate(() => window.notReloaded), true, 'marker');
  });
  await check('A Page opened by its address keeps its Layout and the session', async () => {
    await main.goto(`${BASE}/admin/reports/usage`);
    await expectPage(main, pageAt('/admin/reports/usage'));
  });
  for (const route of ['/partner', '/admin/does-not-exist', '/partner/does-not-exist']) {
    await check(`${route} shows the Not found Page`, async () => {
      await main.goto(BASE + route);
      await expectPage(main, { ...pageAt('/does-not-exist'), route });
    });
  }
  await main.context().close();
}

// 3. The dark theme, on Pages with and without a Layout
async function theme() {
  const page = await newPage();
  await page.goto(BASE);
  await check('The theme button turns the app dark, and a reload keeps it', async () => {
    await page.getByRole('button', { name: 'Switch to dark theme' }).click();
    for (const target of [pageAt('/'), pageAt('/account/register')]) {
      await page.goto(BASE + target.route);
      await expectPage(page, target);
      await page.locator('html[data-theme=dark]').waitFor();
      await screenshot(page, `dark-${target.link.toLowerCase()}`);
    }
  });
  await page.context().close();
}

// 4. On a phone, the Admin menu opens over the Page and closes after a click
async function phone() {
  const page = await newPage(false, { width: 390, height: 800 });
  await page.goto(BASE);
  await signIn(page, 'all');
  await check('Phone: the Admin menu opens, goes to a Page and closes', async () => {
    await homeLink(page, pageAt('/admin')).click();
    await expectPage(page, pageAt('/admin'));
    const users = page.locator('.layout-sider').getByRole('link', { name: 'Users', exact: true });
    await users.waitFor({ state: 'hidden' });
    await page.getByRole('button', { name: 'Toggle menu' }).click();
    await users.click();
    await expectPage(page, pageAt('/admin/users'));
    await users.waitFor({ state: 'hidden' });
    await screenshot(page, 'phone-users');
  });
  await page.context().close();
}

// 5. Each user opens only the Pages their roles allow
async function rolesOf(user) {
  const page = await newPage();
  await page.goto(BASE);
  await check(`Sign in as ${USERS[user].name}`, () => signIn(page, user));
  for (const target of PAGES.filter(p => p.needs.length > 0)) {
    const allowed = target.needs.every(role => USERS[user].roles.includes(role));
    await check(`${USERS[user].name}: ${target.link} ${allowed ? 'opens' : 'is denied'}`, async () => {
      await homeLink(page, target).click();
      await expectPage(page, allowed ? target : DENIED);
      await page.getByRole('link', { name: /^(All Pages|Go to the home page)$/ }).click();
      await expectPage(page, pageAt('/'));
    });
  }
  await check(`${USERS[user].name}: Sign out`, async () => {
    await page.getByRole('button', { name: 'User menu' }).click();
    await page.getByRole('menuitem', { name: 'Sign out' }).click();
    await page.locator('app-home').getByText('Signed out.').waitFor();
  });
  await page.context().close();
}
