// The API runs apart from the web server on a developer's machine. The browser sees one address, as on the real server.
export default {
  '/api': { target: process.env['ERP_API'] ?? 'http://localhost:5080', secure: false, ws: true },
};
