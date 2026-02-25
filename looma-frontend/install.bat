@echo off
echo Installing Looma Frontend dependencies...
call npm install
call npm install -D @tailwindcss/forms
echo.
echo Installation complete!
echo.
echo To start the development server, run: npm start
pause
