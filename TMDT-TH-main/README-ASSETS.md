Asset build & optimisation

Quick commands (from project root):

1) Install dev tools (requires Node.js installed):

   npm install

2) Build minified assets into `wwwroot/dist`:

   npm run build

Outputs:
- `wwwroot/dist/style.min.css` - minified CSS
- `wwwroot/dist/common.min.js` - minified shared JS

After building, the pages already include `dist` files (minified files load after originals and override where needed).

Notes:
- This is a minimal workflow. For CI/production you can add caching, fingerprinting, and further asset resizing.
