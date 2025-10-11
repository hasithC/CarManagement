@echo off
echo ========================================
echo Car Service Management System - Git Setup
echo ========================================
echo.

REM Check if Git is installed
git --version >nul 2>&1
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: Git is not installed or not in PATH
    echo Please install Git from: https://git-scm.com/download/win
    echo Then restart this script.
    pause
    exit /b 1
)

echo Git is installed. Proceeding with repository setup...
echo.

REM Navigate to project directory
cd /d "C:\Users\HA20587389\.dotnet\.Net_project2"

REM Initialize Git repository
echo Initializing Git repository...
git init

REM Set Git configuration (you'll need to modify these)
echo Please enter your Git configuration:
set /p USERNAME="Enter your name: "
set /p EMAIL="Enter your email: "

git config user.name "%USERNAME%"
git config user.email "%EMAIL%"

REM Add all files
echo Adding files to Git...
git add .

REM Create initial commit
echo Creating initial commit...
git commit -m "Initial commit: Car Service Management System - Full-stack application with .NET API and React frontend"

echo.
echo ========================================
echo NEXT STEPS:
echo ========================================
echo 1. Go to github.com and create a new repository
echo 2. Name it: car-service-management-system
echo 3. Don't initialize with README
echo 4. Copy the repository URL
echo 5. Run: git remote add origin [YOUR_REPO_URL]
echo 6. Run: git branch -M main
echo 7. Run: git push -u origin main
echo ========================================

pause