// A local OpenID Connect provider for trying AngularAreasApp: its sign-in page asks which roles to have, not for a
// password. For local use only. It listens on localhost, at the authority in src/environments/environment*.ts.
// Usage: node sign-in-server.mjs
import { createHash, createSign, generateKeyPairSync, randomUUID } from 'node:crypto';
import http from 'node:http';
import { pathToFileURL } from 'node:url';

const PORT = 5001;
const ISSUER = `http://localhost:${PORT}`;
const TOKEN_LIFETIME = 3600;

export const USERS = {
  all: { name: 'All roles', roles: ['Admin', 'SuperAdmin', 'CarrierUser', 'QuarryUser'] },
  admin: { name: 'Admin only', roles: ['Admin'] },
  carrier: { name: 'Carrier only', roles: ['CarrierUser'] },
  quarry: { name: 'Quarry only', roles: ['QuarryUser'] },
  none: { name: 'No roles', roles: [] }
};

const { publicKey, privateKey } = generateKeyPairSync('rsa', { modulusLength: 2048 });
const KEY_ID = randomUUID();
const codes = new Map();
const refreshTokens = new Map();

const base64Url = value => Buffer.from(value).toString('base64url');

function jwt(claims) {
  const now = Math.floor(Date.now() / 1000);
  const header = base64Url(JSON.stringify({ alg: 'RS256', typ: 'JWT', kid: KEY_ID }));
  const payload = base64Url(JSON.stringify({ iss: ISSUER, iat: now, exp: now + TOKEN_LIFETIME, ...claims }));
  const signature = createSign('RSA-SHA256').update(`${header}.${payload}`).sign(privateKey, 'base64url');
  return `${header}.${payload}.${signature}`;
}

const userClaims = id => ({ sub: id, name: USERS[id].name, email: `${id}@example.test`, role: USERS[id].roles });

function tokens({ user, clientId, nonce }) {
  const refreshToken = randomUUID();
  refreshTokens.set(refreshToken, { user, clientId });
  return {
    access_token: jwt({ aud: clientId, ...userClaims(user) }),
    id_token: jwt({ aud: clientId, ...userClaims(user), ...(nonce ? { nonce } : {}) }),
    refresh_token: refreshToken,
    token_type: 'Bearer',
    expires_in: TOKEN_LIFETIME
  };
}

/** Redeems a single-use authorization code (with its PKCE verifier) or a refresh token; null when it isn't valid. */
function redeem(form) {
  if (form.get('grant_type') === 'refresh_token') {
    const grant = refreshTokens.get(form.get('refresh_token'));
    refreshTokens.delete(form.get('refresh_token'));
    return grant ?? null;
  }
  const grant = codes.get(form.get('code'));
  codes.delete(form.get('code'));
  const challenge = createHash('sha256').update(form.get('code_verifier') ?? '').digest('base64url');
  return grant && grant.challenge === challenge && grant.redirectUri === form.get('redirect_uri') ? grant : null;
}

function isLocal(url) {
  try {
    return new URL(url).hostname === 'localhost';
  } catch {
    return false;
  }
}

function signInPage(url) {
  const choices = Object.entries(USERS).map(([id, user]) => {
    const query = new URLSearchParams(url.searchParams);
    query.set('user', id);
    const href = `/connect/authorize?${query}`.replace(/&/g, '&amp;').replace(/"/g, '&quot;');
    const roles = user.roles.length ? user.roles.map(role => `<span>${role}</span>`).join('') : '<span>No roles</span>';
    return `<a data-user="${id}" href="${href}"><strong>${user.name}</strong><div>${roles}</div></a>`;
  });
  return `<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>Choose a test user</title><style>
:root { color-scheme: light dark; --bg: #f4f6fa; --surface: #fff; --border: #e0e5ee; --text: #172033; --muted: #556077; --accent: #1d4ed8; }
@media (prefers-color-scheme: dark) { :root { --bg: #0f1420; --surface: #182030; --border: #2d384e; --text: #e8ecf5; --muted: #a5b0c5; --accent: #93b4ff; } }
body { margin: 0; min-height: 100vh; display: grid; place-items: center; background: var(--bg); color: var(--text); font-family: Roboto, 'Segoe UI', sans-serif; }
main { box-sizing: border-box; width: min(480px, 100vw); padding: 24px; }
h1 { margin: 0 0 6px; font-size: 1.625rem; } p { margin: 0 0 20px; color: var(--muted); line-height: 1.6; }
a { display: block; margin-bottom: 10px; padding: 14px 18px; border: 1px solid var(--border); border-radius: 12px; background: var(--surface); color: inherit; text-decoration: none; }
a:hover, a:focus-visible { border-color: var(--accent); outline: 1px solid var(--accent); }
a div { display: flex; flex-wrap: wrap; gap: 6px; margin-top: 8px; }
span { padding: 2px 10px; border: 1px solid var(--border); border-radius: 999px; color: var(--muted); font-size: 0.75rem; line-height: 20px; }
</style><main><h1>Choose a test user</h1><p>Sign in to AngularAreasApp as one of these. Their roles decide which Pages open.</p>${choices.join('')}</main></html>`;
}

async function readForm(request) {
  let body = '';
  for await (const chunk of request) {
    body += chunk;
  }
  return new URLSearchParams(body);
}

async function handle(request, response) {
  const url = new URL(request.url, ISSUER);
  const query = url.searchParams;
  const json = (value, status = 200) => {
    response.writeHead(status, { 'Content-Type': 'application/json' });
    response.end(JSON.stringify(value));
  };
  const redirect = location => response.writeHead(302, { Location: location }).end();

  response.setHeader('Access-Control-Allow-Origin', '*');
  response.setHeader('Access-Control-Allow-Headers', 'authorization, content-type');
  if (request.method === 'OPTIONS') {
    response.writeHead(204).end();
    return;
  }

  switch (url.pathname) {
    case '/.well-known/openid-configuration':
      return json({
        issuer: ISSUER,
        authorization_endpoint: `${ISSUER}/connect/authorize`,
        token_endpoint: `${ISSUER}/connect/token`,
        userinfo_endpoint: `${ISSUER}/connect/userinfo`,
        end_session_endpoint: `${ISSUER}/connect/endsession`,
        jwks_uri: `${ISSUER}/jwks`,
        response_types_supported: ['code'],
        subject_types_supported: ['public'],
        id_token_signing_alg_values_supported: ['RS256'],
        code_challenge_methods_supported: ['S256']
      });
    case '/jwks':
      return json({ keys: [{ ...publicKey.export({ format: 'jwk' }), use: 'sig', alg: 'RS256', kid: KEY_ID }] });
    case '/connect/authorize': {
      if (!isLocal(query.get('redirect_uri'))) {
        return json({ error: 'invalid_request' }, 400);
      }
      const user = query.get('user');
      if (!Object.hasOwn(USERS, user ?? '')) {
        response.writeHead(200, { 'Content-Type': 'text/html' });
        return response.end(signInPage(url));
      }
      const code = randomUUID();
      codes.set(code, {
        user,
        clientId: query.get('client_id'),
        nonce: query.get('nonce'),
        challenge: query.get('code_challenge'),
        redirectUri: query.get('redirect_uri')
      });
      const target = new URL(query.get('redirect_uri'));
      target.searchParams.set('code', code);
      target.searchParams.set('state', query.get('state') ?? '');
      return redirect(target.href);
    }
    case '/connect/token': {
      const grant = redeem(await readForm(request));
      return grant ? json(tokens(grant)) : json({ error: 'invalid_grant' }, 400);
    }
    case '/connect/userinfo': {
      const payload = request.headers.authorization?.split('.')[1];
      const user = payload && JSON.parse(Buffer.from(payload, 'base64url').toString()).sub;
      return Object.hasOwn(USERS, user ?? '') ? json(userClaims(user)) : json({ error: 'invalid_token' }, 401);
    }
    case '/connect/endsession': {
      const target = query.get('post_logout_redirect_uri');
      return isLocal(target) ? redirect(target) : json({ error: 'invalid_request' }, 400);
    }
    case '/favicon.ico':
      return response.writeHead(204).end();
    default:
      return json({ error: 'not_found' }, 404);
  }
}

export function startSignInServer() {
  return new Promise((resolve, reject) => {
    const server = http.createServer((request, response) => {
      handle(request, response).catch(error => {
        console.error(error);
        response.writeHead(500).end();
      });
    });
    server.once('error', reject);
    server.listen(PORT, 'localhost', () => resolve(server));
  });
}

if (import.meta.url === pathToFileURL(process.argv[1]).href) {
  await startSignInServer();
  console.log(`Local sign-in is running at ${ISSUER}. Press Ctrl+C to stop it.`);
}
