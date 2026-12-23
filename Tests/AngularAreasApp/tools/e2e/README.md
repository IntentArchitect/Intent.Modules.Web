# Trying and testing AngularAreasApp

Home lists every Page, grouped by area, with its route and the roles it requires. No identity server is needed:
`sign-in-server.mjs` is a local one whose sign-in page asks which roles to have.

1. In `Tests/AngularAreasApp`: `npm install`, then `npm start`.
2. In this folder: `npm install`, then `npm run sign-in`.
3. Open <http://localhost:4200>.

To click through every Page and menu in a browser (Microsoft Edge, headless), run `npm test` here while the app is
running. Pass another address with `npm test -- http://localhost:4319`, and a folder after it to save screenshots and a
video there.
