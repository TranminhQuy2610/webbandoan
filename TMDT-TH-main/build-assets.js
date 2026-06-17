const fs = require('fs');
const path = require('path');
const terser = require('terser');

const root = __dirname;
const cssIn = path.join(root, 'wwwroot', 'css', 'style.css');
const cssOutDir = path.join(root, 'wwwroot', 'dist');
const cssOut = path.join(cssOutDir, 'style.min.css');

const jsIn = path.join(root, 'wwwroot', 'js', 'common.js');
const jsOut = path.join(cssOutDir, 'common.min.js');

if (!fs.existsSync(cssOutDir)) fs.mkdirSync(cssOutDir, { recursive: true });

// Simple CSS minify (remove comments and whitespace)
try {
    const css = fs.readFileSync(cssIn, 'utf8');
    const minCss = css.replace(/\/\*[\s\S]*?\*\//g, '').replace(/\s+/g, ' ').replace(/\s*([{}:;,])\s*/g, '$1').trim();
    fs.writeFileSync(cssOut, minCss, 'utf8');
    console.log('Wrote', cssOut);
} catch (e) {
    console.error('CSS minify failed:', e.message);
}

// JS minify via terser
(async () => {
    try {
        const js = fs.readFileSync(jsIn, 'utf8');
        const res = await terser.minify(js, { compress: true, mangle: true });
        if (res.code) {
            fs.writeFileSync(jsOut, res.code, 'utf8');
            console.log('Wrote', jsOut);
        } else {
            console.error('Terser produced no code', res.error);
        }
    } catch (e) {
        console.error('JS minify failed:', e.message);
    }
})();
