// End-to-end test of Intent.Angular.Authentication (JWT) against IdentityStore.Api.
// Usage: node identity-e2e.mjs <frontendUrl> <mailDir>
import { chromium } from 'playwright';
import fs from 'node:fs';
import path from 'node:path';

const BASE = process.argv[2] ?? 'http://localhost:4200';
const MAIL_DIR = process.argv[3];
const API = 'https://localhost:44314/';
const R = { login: '/account/login', register: '/account/register', confirm: '/account/confirm-email', resend: '/account/resend-email-confirmation', forgot: '/account/forgot-password', reset: '/account/reset-password', denied: '/account/access-denied', ...JSON.parse(process.env.E2E_ROUTES ?? '{}') };
const routeRe = route => new RegExp(route.split('/').join('\\/'));
const results = [];
const stamp = Date.now();
const newEmail = `e2e${stamp}@identitystore.test`;
const password = 'Passw0rd!';
const newPassword = 'N3wPassw0rd!';

function record(name, ok, detail = '') {
  results.push({ name, ok, detail });
  console.log(`${ok ? 'PASS' : 'FAIL'}  ${name}${detail ? '  — ' + detail : ''}`);
}
async function check(name, fn) {
  try {
    const detail = await fn();
    record(name, true, detail ?? '');
  } catch (e) {
    record(name, false, String(e?.message ?? e).split('\n')[0]);
  }
}
function assert(cond, msg) { if (!cond) throw new Error(msg); }
const sleep = ms => new Promise(r => setTimeout(r, ms));

function mails() {
  return fs.existsSync(MAIL_DIR) ? fs.readdirSync(MAIL_DIR).filter(f => f.endsWith('.eml')).sort() : [];
}
function decodeQp(text) {
  return text.replace(/=\r?\n/g, '').replace(/=([0-9A-F]{2})/g, (_, h) => String.fromCharCode(parseInt(h, 16)));
}
async function waitForMail(before, to, subject) {
  for (let i = 0; i < 40; i++) {
    for (const f of mails().filter(f => !before.includes(f))) {
      const raw = fs.readFileSync(path.join(MAIL_DIR, f), 'utf8');
      if (raw.includes(to) && raw.includes(subject)) {
        return decodeQp(raw.split(/\r?\n\r?\n/).slice(1).join('\n'));
      }
    }
    await sleep(250);
  }
  throw new Error(`no "${subject}" email to ${to}`);
}

const browser = await chromium.launch({ channel: 'msedge', headless: true });
const context = await browser.newContext({ ignoreHTTPSErrors: true });
const page = await context.newPage();
const menu = async () => (await page.locator('.layout-sider a').allTextContents()).map(t => t.trim()).join(' ');
const requests = [];
page.on('request', r => { if (r.url().startsWith(API)) requests.push({ url: r.url(), method: r.method(), auth: r.headers()['authorization'] ?? null }); });
page.on('pageerror', e => console.log('  [pageerror]', e.message));
const since = () => { const n = requests.length; return () => requests.slice(n); };
const text = async sel => (await page.locator(sel).first().textContent({ timeout: 10000 }))?.trim();
async function fill(control, value) { await page.locator(`[formcontrolname="${control}"]`).fill(value); }
async function submit() { await page.locator('button[type="submit"]').click(); }
async function goto(url) { await page.goto(BASE + url); await page.waitForLoadState('networkidle'); }

// 1. Public home page, signed out
await check('Home, signed out: greeting, unsecured call loads, Admin link hidden', async () => {
  const reqs = since();
  await goto('/');
  assert((await text('[data-testid=greeting]')).includes('signed out'), 'greeting');
  await page.locator('[data-testid=server-time]').waitFor({ timeout: 10000 });
  assert(await page.locator('[data-testid=link-admin]').count() === 0, 'admin link visible');
  { const m = await menu(); assert(m.startsWith('Home') && !m.includes('My notes') && !m.includes('All notes'), 'menu signed out: ' + m); }
  const time = reqs().find(r => r.url.includes('api/public/time'));
  assert(time && !time.auth, 'server time call missing or carried a token');
  return 'no token on the call';
});

// 2. Guard
await check('Secured page while signed out redirects to Login with returnUrl', async () => {
  await goto('/notes');
  await page.waitForURL(routeRe(R.login), { timeout: 10000 });
  assert(page.url().includes('returnUrl=%2Fnotes'), page.url());
  return page.url().replace(BASE, '');
});

// 3. Register
let confirmBody = null;
await check('Register a new account (sends a confirmation email)', async () => {
  const before = mails();
  const reqs = since();
  await goto(`${R.register}`);
  await fill('email', newEmail);
  await fill('password', password);
  await submit();
  await page.getByText('Your account has been created').waitFor({ timeout: 10000 });
  const reg = reqs().find(r => r.url.toLowerCase().endsWith('/register'));
  assert(reg && !reg.auth, 'register call missing or carried a token');
  confirmBody = await waitForMail(before, newEmail, 'Confirm your email');
  return newEmail;
});

await check('Register with an email in use shows the error', async () => {
  await goto(`${R.register}`);
  await fill('email', newEmail);
  await fill('password', password);
  await submit();
  await page.getByText('Registration failed').waitFor({ timeout: 10000 });
});

await check('Register with a weak password shows the error', async () => {
  await goto(`${R.register}`);
  await fill('email', `weak${stamp}@identitystore.test`);
  await fill('password', 'abcdef');
  await submit();
  await page.getByText('Registration failed').waitFor({ timeout: 10000 });
});

// 4. Confirm email through the ConfirmEmail page
await check('Confirm Email page confirms with the link\'s userId and code', async () => {
  assert(confirmBody, 'no confirmation email');
  const link = confirmBody.match(/https?:\/\/\S+(confirmEmail|confirm-email)\?\S+/i)?.[0];
  assert(link, 'no link in email');
  assert(!link.includes('&amp;'), 'the emailed link is HTML-encoded in a plain-text body');
  const linkUrl = new URL(link);
  const opensThisApp = linkUrl.origin === new URL(BASE).origin;
  const reqs = since();
  if (opensThisApp) {
    await goto(`${linkUrl.pathname}${linkUrl.search}`);
  } else {
    const params = linkUrl.searchParams;
    await goto(`${R.confirm}?userId=${encodeURIComponent(params.get('userId'))}&code=${encodeURIComponent(params.get('code'))}`);
  }
  await page.getByText('Thank you for confirming your email.').waitFor({ timeout: 10000 });
  const call = reqs().find(r => r.url.toLowerCase().includes('/confirmemail?'));
  assert(call && call.method === 'GET' && !call.auth, 'confirmEmail call');
  return opensThisApp ? 'opened the emailed link (IdentityService:ConfirmEmailUrl)' : 'emailed link is the backend endpoint';
});

await check('Confirm Email page with an incomplete link shows the error', async () => {
  await goto(`${R.confirm}?userId=x`);
  await page.getByText('The confirmation link is incomplete.').waitFor({ timeout: 10000 });
});

await check('Confirm Email page with a bad code shows the error', async () => {
  await goto(`${R.confirm}?userId=nobody&code=bad`);
  await page.getByText('Your email could not be confirmed').waitFor({ timeout: 10000 });
});

// 5. Resend confirmation
await check('Resend Email Confirmation sends another email', async () => {
  const before = mails();
  await goto(`${R.resend}`);
  await fill('email', newEmail);
  await submit();
  await page.getByText('the confirmation link is on its way').waitFor({ timeout: 10000 });
  await waitForMail(before, newEmail, 'Confirm your email');
});

// 6. Login failures
await check('Login with a wrong password shows the error', async () => {
  await goto(`${R.login}`);
  await fill('email', newEmail);
  await fill('password', 'Wrong123!');
  await submit();
  await page.getByText('Invalid email or password.').waitFor({ timeout: 10000 });
});

// 7. Login and return
await check('Login returns to the returnUrl and shows the user in the Profile menu', async () => {
  const reqs = since();
  await goto(`${R.login}?returnUrl=%2Fnotes`);
  await fill('email', newEmail);
  await fill('password', password);
  await submit();
  await page.waitForURL(/\/notes$/, { timeout: 10000 });
  await page.locator('[data-testid=no-notes]').waitFor({ timeout: 10000 });
  const login = reqs().find(r => r.url.endsWith('/login'));
  assert(login && !login.auth, 'login call carried a token');
  const profile = await page.locator('.layout-profile').textContent();
  assert(profile.includes(newEmail), 'profile menu: ' + profile);
});

await check('Secured calls carry the bearer token (create, list, delete a note)', async () => {
  const reqs = since();
  await page.locator('[data-testid=note-title]').fill('First note');
  await page.locator('[data-testid=note-content]').fill('Hello');
  await page.locator('[data-testid=add-note]').click();
  await page.locator('[data-testid=notes] mat-list-item').first().waitFor({ timeout: 10000 });
  assert((await page.locator('[data-testid=notes]').textContent()).includes('First note'), 'note not listed');
  const create = reqs().find(r => r.url.endsWith('api/notes') && r.method === 'POST');
  assert(create?.auth?.startsWith('Bearer '), 'create without token');
  await page.locator('[data-testid=note-title]').fill('Second note');
  await page.locator('[data-testid=add-note]').click();
  await page.waitForFunction(() => document.querySelectorAll('[data-testid=notes] mat-list-item').length === 2, null, { timeout: 10000 });
  await page.locator('[data-testid=delete-note]').first().click();
  await page.waitForFunction(() => document.querySelectorAll('[data-testid=notes] mat-list-item').length === 1, null, { timeout: 10000 });
  const del = reqs().find(r => r.method === 'DELETE');
  assert(del?.auth?.startsWith('Bearer '), 'delete without token');
});

await check('Admin page as a non-admin goes to Access Denied; Admin link hidden', async () => {
  await goto('/admin/notes');
  await page.waitForURL(url => routeRe(R.denied).test(url.pathname) && !url.pathname.includes('/admin/notes'), { timeout: 10000 });
  await goto('/');
  assert((await text('[data-testid=greeting]')).includes(newEmail), 'greeting');
  assert(await page.locator('[data-testid=link-admin]').count() === 0, 'admin link visible to non-admin');
  { const m = await menu(); assert(m.includes('My notes') && !m.includes('All notes'), 'menu for a user: ' + m); }
});

await check('Reload restores the session with the refresh token', async () => {
  const reqs = since();
  await page.goto(BASE + '/notes');
  await page.locator('[data-testid=notes] mat-list-item').first().waitFor({ timeout: 10000 });
  assert(page.url().endsWith('/notes'), 'redirected: ' + page.url());
  const refresh = reqs().find(r => r.url.endsWith('/refresh'));
  assert(refresh && !refresh.auth, 'no refresh call, or it carried a token');
  const list = reqs().filter(r => r.url.endsWith('api/notes') && r.method === 'GET');
  assert(list.at(-1)?.auth, 'list after reload without token');
});

await check('An expired access token is renewed (401 → refresh → retry)', async () => {
  // The backend issues 60 s tokens in Development; the client treats one as expired 30 s early.
  await sleep(35000);
  const reqs = since();
  await page.goto(BASE + '/', { waitUntil: 'networkidle' });
  await page.goto(BASE + '/notes');
  await page.locator('[data-testid=notes] mat-list-item').first().waitFor({ timeout: 15000 });
  const seq = reqs().map(r => `${r.method} ${r.url.replace(API, '/')}${r.auth ? ' +token' : ''}`);
  assert(seq.some(s => s.includes('/refresh')), 'no refresh: ' + seq.join(', '));
  return seq.join(' | ');
});

await check('An expired access token mid-session is renewed by the interceptor', async () => {
  // Stay on the page: no reload, so the in-memory token simply ages past its margin.
  await sleep(35000);
  const reqs = since();
  await page.locator('[data-testid=note-title]').fill('After expiry');
  await page.locator('[data-testid=add-note]').click();
  await page.waitForFunction(() => [...document.querySelectorAll('[data-testid=notes] mat-list-item')].some(li => li.textContent.includes('After expiry')), null, { timeout: 15000 });
  const seq = reqs().map(r => `${r.method} ${r.url.replace(API, '/')}${r.auth ? ' +token' : ''}`);
  return seq.join(' | ');
});

await check('Sign out clears the session', async () => {
  await page.locator('.layout-profile button').first().click();
  await page.getByRole('menuitem', { name: /Sign out/ }).click();
  await page.waitForURL(BASE + '/', { timeout: 10000 });
  assert((await text('[data-testid=greeting]')).includes('signed out'), 'still signed in');
  const stored = await page.evaluate(() => Object.keys(sessionStorage));
  assert(!stored.some(k => k.startsWith('auth.')), 'sessionStorage: ' + stored);
  await goto('/notes');
  await page.waitForURL(routeRe(R.login), { timeout: 10000 });
});

await check('A rejected refresh token signs the user out on reload', async () => {
  await goto(`${R.login}`);
  await fill('email', newEmail);
  await fill('password', password);
  await submit();
  await page.waitForURL(BASE + '/', { timeout: 10000 });
  await page.evaluate(() => sessionStorage.setItem('auth.refreshToken', 'tampered'));
  await page.goto(BASE + '/notes');
  await page.waitForURL(routeRe(R.login), { timeout: 10000 });
  const stored = await page.evaluate(() => Object.keys(sessionStorage));
  assert(!stored.some(k => k.startsWith('auth.')), 'sessionStorage: ' + stored);
});

// 12. Forgot / reset password
let resetCode = null;
await check('Forgot Password sends a reset code', async () => {
  const before = mails();
  await goto(`${R.forgot}`);
  await fill('email', newEmail);
  await submit();
  await page.getByText('a reset code is on its way').waitFor({ timeout: 10000 });
  const body = await waitForMail(before, newEmail, 'Reset your password');
  resetCode = body.match(/code[^:\n]*:\s*\n?\s*(\S+)/i)?.[1] ?? body.trim().split(/\s+/).at(-1);
  assert(resetCode, 'no code in: ' + body);
  return body.replace(/\s+/g, ' ').slice(0, 120);
});

await check('Reset Password with a bad code shows the error', async () => {
  await goto(`${R.reset}?email=${encodeURIComponent(newEmail)}&code=bad`);
  await fill('password', newPassword);
  await submit();
  await page.getByText('The password could not be reset').waitFor({ timeout: 10000 });
});

await check('Reset Password with the emailed code, then sign in with the new password', async () => {
  const code = resetCode.replace(/&amp;/g, '&');
  await goto(`${R.reset}?email=${encodeURIComponent(newEmail)}&code=${encodeURIComponent(code)}`);
  await fill('password', newPassword);
  await submit();
  await page.getByText('Your password has been reset').waitFor({ timeout: 10000 });
  await goto(`${R.login}`);
  await fill('email', newEmail);
  await fill('password', newPassword);
  await submit();
  await page.waitForURL(BASE + '/', { timeout: 10000 });
  assert((await text('[data-testid=greeting]')).includes(newEmail), 'not signed in');
  await page.locator('.layout-profile button').first().click();
  await page.getByRole('menuitem', { name: /Sign out/ }).click();
});

// 13. Admin
await check('Admin: role from the JWT shows the Admin link and opens All notes', async () => {
  await goto(`${R.login}?returnUrl=%2Fadmin%2Fnotes`);
  await fill('email', 'admin@identitystore.test');
  await fill('password', 'Admin123!');
  await submit();
  await page.waitForURL(/\/admin\/notes$/, { timeout: 10000 });
  await page.locator('[data-testid=all-notes] tbody tr').first().waitFor({ timeout: 10000 });
  const table = await page.locator('[data-testid=all-notes]').textContent();
  assert(table.includes(newEmail), 'other user\'s notes not listed');
  await goto('/');
  await page.locator('[data-testid=link-admin]').waitFor({ timeout: 5000 });
  { const m = await menu(); assert(m.includes('My notes') && m.includes('All notes'), 'menu for an admin: ' + m); }
  const roles = await page.evaluate(() => JSON.parse(sessionStorage.getItem('auth.user')).roles);
  return 'roles ' + JSON.stringify(roles);
});

if (process.env.E2E_MIX) {
  await check('Mix: Profile page (backend IdentityService.GetInfo) while signed out redirects to Login', async () => {
    await page.locator('.layout-profile button').first().click();
    await page.getByRole('menuitem', { name: /Sign out/ }).click();
    await goto('/profile');
    await page.waitForURL(routeRe(R.login), { timeout: 10000 });
  });

  await check('Mix: Quick sign-in through backend IdentityService.Login starts the session', async () => {
    const reqs = since();
    await goto('/tools/quick-sign-in');
    await page.locator('[data-testid=quick-email]').fill('user@identitystore.test');
    await page.locator('[data-testid=quick-password]').fill('User123!');
    await page.locator('[data-testid=quick-submit]').click();
    await page.waitForURL(BASE + '/', { timeout: 10000 });
    assert((await text('[data-testid=greeting]')).includes('user@identitystore.test'), 'not signed in');
    const login = reqs().find(r => r.url.toLowerCase().endsWith('/login'));
    assert(login && !login.auth, 'direct login call missing or carried a token');
  });

  await check('Mix: Quick sign-in with a wrong password shows the error', async () => {
    await page.locator('.layout-profile button').first().click();
    await page.getByRole('menuitem', { name: /Sign out/ }).click();
    await goto('/tools/quick-sign-in');
    await page.locator('[data-testid=quick-email]').fill('user@identitystore.test');
    await page.locator('[data-testid=quick-password]').fill('Wrong123!');
    await page.locator('[data-testid=quick-submit]').click();
    await page.locator('[data-testid=quick-error]').waitFor({ timeout: 10000 });
  });

  await check('Mix: Profile page calls the secured backend endpoint with the token', async () => {
    await goto('/tools/quick-sign-in');
    await page.locator('[data-testid=quick-email]').fill('user@identitystore.test');
    await page.locator('[data-testid=quick-password]').fill('User123!');
    await page.locator('[data-testid=quick-submit]').click();
    await page.waitForURL(BASE + '/', { timeout: 10000 });
    const reqs = since();
    await goto('/profile');
    assert((await text('[data-testid=profile-email]')) === 'user@identitystore.test', 'profile email');
    const info = reqs().find(r => r.url.toLowerCase().includes('manage/info'));
    assert(info?.auth?.startsWith('Bearer '), 'manage/info without token');
    return await text('[data-testid=profile-confirmed]');
  });

  await check('Mix: Account tools page sends a confirmation email and a reset code through the Proxy', async () => {
    let before = mails();
    await goto('/tools/account');
    await page.locator('[data-testid=tools-email]').fill(newEmail);
    await page.locator('[data-testid=tools-resend]').click();
    await page.getByText('Confirmation email sent.').waitFor({ timeout: 10000 });
    await waitForMail(before, newEmail, 'Confirm your email');
    before = mails();
    await page.locator('[data-testid=tools-reset]').click();
    await page.getByText('Reset code sent.').waitFor({ timeout: 10000 });
    await waitForMail(before, newEmail, 'Reset your password');
  });
}

await browser.close();
const failed = results.filter(r => !r.ok);
console.log(`\n${results.length - failed.length}/${results.length} passed`);
fs.writeFileSync(path.join(path.dirname(new URL(import.meta.url).pathname.slice(1)), `results-${new URL(BASE).port}.json`), JSON.stringify(results, null, 2));
process.exit(failed.length ? 1 : 0);
