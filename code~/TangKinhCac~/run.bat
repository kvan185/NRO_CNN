@echo off
title Tang Kinh Cac Viewer
color 0B
echo ===================================================
echo        KHOI DONG TANG KINH CAC VIEWER
echo ===================================================
echo Dang bat server...

:: Mở sẵn trình duyệt
start http://localhost:3000

:: Chạy nodejs
node server.js

pause
