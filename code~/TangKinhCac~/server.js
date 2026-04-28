const http = require('http');
const fs = require('fs');
const path = require('path');
const url = require('url');

const PORT = 3000;
const ROOT_DIR = path.resolve(__dirname, '..', '..'); // NRO_CNN (Up 2 levels from code~/TangKinhCac~)

// Các thư mục không cần thiết phải quét (để tăng tốc độ và tránh lỗi Unity)
const IGNORE_FOLDERS = ['.git', '.vs', 'Library', 'Logs', 'Packages', 'obj', 'Temp', 'TangKinhCac~', 'node_modules'];

function scanDirectory(dir) {
    let results = [];
    const files = fs.readdirSync(dir);
    for (const file of files) {
        if (IGNORE_FOLDERS.includes(file)) continue;
        
        const fullPath = path.join(dir, file);
        const relativePath = path.relative(ROOT_DIR, fullPath).replace(/\\/g, '/');
        const stat = fs.statSync(fullPath);
        
        if (stat.isDirectory()) {
            const children = scanDirectory(fullPath);
            if (children.length > 0) {
                results.push({
                    name: file,
                    type: 'directory',
                    path: relativePath,
                    children: children
                });
            }
        } else {
            const ext = path.extname(file).toLowerCase();
            // Bỏ qua các file .meta của Unity
            if (ext === '.meta' || ext === '.png' || ext === '.jpg' || ext === '.prefab' || ext === '.asset' || ext === '.mat') {
                // Chỉ lấy file code và md cho gọn
                if(ext !== '.md' && ext !== '.cs' && ext !== '.txt') continue;
            }
            
            results.push({
                name: file,
                type: 'file',
                path: relativePath,
                isMd: ext === '.md'
            });
        }
    }
    
    // Sắp xếp: Thư mục lên trước, file ở sau
    results.sort((a, b) => {
        if (a.type === b.type) return a.name.localeCompare(b.name);
        return a.type === 'directory' ? -1 : 1;
    });
    
    return results;
}

const server = http.createServer((req, res) => {
    const parsedUrl = url.parse(req.url, true);
    const pathname = parsedUrl.pathname;
    
    res.setHeader('Access-Control-Allow-Origin', '*');
    
    if (pathname === '/api/tree') {
        try {
            const tree = scanDirectory(ROOT_DIR);
            res.writeHead(200, { 'Content-Type': 'application/json' });
            res.end(JSON.stringify(tree));
        } catch (e) {
            res.writeHead(500);
            res.end(JSON.stringify({ error: e.message }));
        }
    } 
    else if (pathname === '/api/file') {
        const filePathParam = parsedUrl.query.path;
        if (!filePathParam) {
            res.writeHead(400);
            return res.end('Missing path');
        }
        
        const targetPath = path.resolve(ROOT_DIR, filePathParam);
        
        // Bảo mật: Đảm bảo không đọc file ngoài thư mục dự án
        if (!targetPath.startsWith(ROOT_DIR)) {
            res.writeHead(403);
            return res.end('Forbidden');
        }
        
        if (fs.existsSync(targetPath) && fs.statSync(targetPath).isFile()) {
            const ext = path.extname(targetPath).toLowerCase();
            res.writeHead(200, { 'Content-Type': ext === '.md' ? 'text/markdown; charset=utf-8' : 'text/plain; charset=utf-8' });
            fs.createReadStream(targetPath).pipe(res);
        } else {
            res.writeHead(404);
            res.end('File not found');
        }
    }
    else if (pathname === '/') {
        const indexPath = path.join(__dirname, 'index.html');
        if (fs.existsSync(indexPath)) {
            res.writeHead(200, { 'Content-Type': 'text/html; charset=utf-8' });
            fs.createReadStream(indexPath).pipe(res);
        } else {
            res.writeHead(404);
            res.end('index.html not found');
        }
    }
    else {
        res.writeHead(404);
        res.end('Not found');
    }
});

server.listen(PORT, () => {
    console.log(`\n=================================================`);
    console.log(`[Tàng Kinh Các] Server dang chay tai: http://localhost:${PORT}`);
    console.log(`[Tàng Kinh Các] An Ctrl+C de tat server.`);
    console.log(`=================================================\n`);
});
