// A minimal SMTP server for the end-to-end tests: accepts every message on localhost:2525 (no TLS, no auth)
// and writes each one to tools/mail/<timestamp>.eml, so a test can read the confirmation link or reset code.
// Run: node tools/smtp-sink.mjs
import net from 'node:net';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const port = Number(process.env.SMTP_PORT ?? 2525);
const mailDir = path.join(path.dirname(fileURLToPath(import.meta.url)), 'mail');
fs.mkdirSync(mailDir, { recursive: true });

net.createServer(socket => {
  let buffer = '';
  let inData = false;
  let message = '';
  const reply = line => socket.write(line + '\r\n');
  reply('220 localhost smtp-sink');
  socket.on('data', chunk => {
    buffer += chunk.toString('utf8');
    let index;
    while ((index = buffer.indexOf('\r\n')) >= 0) {
      const line = buffer.slice(0, index);
      buffer = buffer.slice(index + 2);
      if (inData) {
        if (line === '.') {
          inData = false;
          const file = path.join(mailDir, `${Date.now()}.eml`);
          fs.writeFileSync(file, message);
          console.log(`saved ${file}`);
          message = '';
          reply('250 OK');
        } else {
          message += (line.startsWith('..') ? line.slice(1) : line) + '\n';
        }
        continue;
      }
      const verb = line.slice(0, 4).toUpperCase();
      if (verb === 'EHLO' || verb === 'HELO') reply('250 localhost');
      else if (verb === 'DATA') { inData = true; reply('354 End data with <CR><LF>.<CR><LF>'); }
      else if (verb === 'QUIT') { reply('221 Bye'); socket.end(); }
      else reply('250 OK');
    }
  });
  socket.on('error', () => {});
}).listen(port, () => console.log(`smtp-sink listening on port ${port}, writing to ${mailDir}`));
