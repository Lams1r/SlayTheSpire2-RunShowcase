@echo off
setlocal enabledelayedexpansion

:: STS2-RunShowcase Build Script for Windows
:: 用于构建和打包杀戮尖塔2 Mod

set "RED=[91m"
set "GREEN=[92m"
set "YELLOW=[93m"
set "BLUE=[94m"
set "NC=[0m"

:: 打印带颜色的消息
:print_info
echo %BLUE%[INFO]%NC% %~1
goto :eof

:print_success
echo %GREEN%[SUCCESS]%NC% %~1
goto :eof

:print_warning
echo %YELLOW%[WARNING]%NC% %~1
goto :eof

:print_error
echo %RED%[ERROR]%NC% %~1
goto :eof

:: 检查依赖
:check_dependencies
call :print_info "Checking dependencies..."

where dotnet >nul 2>nul
if %errorlevel% neq 0 (
    call :print_error "dotnet SDK is not installed. Please install .NET SDK 6.0 or later."
    exit /b 1
)

call :print_success "All dependencies are satisfied."
goto :eof

:: 清理构建目录
:clean
call :print_info "Cleaning build directory..."
if exist "mod\STS2-RunShowcase.dll" del "mod\STS2-RunShowcase.dll"
if exist "mod\STS2-RunShowcase.pdb" del "mod\STS2-RunShowcase.pdb"
dotnet clean src/STS2-RunShowcase/STS2-RunShowcase.csproj -c Release
call :print_success "Clean completed."
goto :eof

:: 构建项目
:build
call :print_info "Building STS2-RunShowcase..."
dotnet build src/STS2-RunShowcase/STS2-RunShowcase.csproj -c Release
if %errorlevel% neq 0 (
    call :print_error "Build failed!"
    exit /b 1
)
call :print_success "Build completed successfully!"
goto :eof

:: 打包Mod
:package
call :print_info "Packaging mod..."

:: 确保mod目录存在
if not exist "mod" mkdir "mod"

:: 检查必要文件
if not exist "mod\STS2-RunShowcase.dll" (
    call :print_error "DLL not found! Please build first."
    exit /b 1
)

if not exist "mod\STS2-RunShowcase.json" (
    call :print_error "JSON config not found!"
    exit /b 1
)

:: 创建发布包
set "version=1.0.0"
for /f "tokens=2 delims=<>" %%a in ('findstr /C:"<Version>" src\STS2-RunShowcase\STS2-RunShowcase.csproj') do (
    set "version=%%a"
)

set "package_name=STS2-RunShowcase-v!version!"
set "dist_dir=dist\!package_name!"

:: 创建发布目录
if not exist "!dist_dir!" mkdir "!dist_dir!"

:: 复制文件
copy "mod\STS2-RunShowcase.dll" "!dist_dir!\" >nul
copy "mod\STS2-RunShowcase.json" "!dist_dir!\" >nul
copy "mod\config.ini" "!dist_dir!\" >nul
copy "README.md" "!dist_dir!\" >nul
copy "LICENSE" "!dist_dir!\" >nul

:: 创建ZIP包
if exist "dist\!package_name!.zip" del "dist\!package_name!.zip"
powershell -Command "Compress-Archive -Path '!dist_dir!\*' -DestinationPath 'dist\!package_name!.zip'"

call :print_success "Package created: dist\!package_name!.zip"
goto :eof

:: 安装到游戏目录
:install
set "game_path="

:: 尝试从注册表获取Steam路径
for /f "tokens=2*" %%a in ('reg query "HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam" /v InstallPath 2^>nul') do (
    set "steam_path=%%b"
)

if defined steam_path (
    set "game_path=!steam_path!\steamapps\common\Slay the Spire 2"
)

:: 检查命令行参数
if not "%~1"=="" set "game_path=%~1"

:: 检查环境变量
if defined GamePath set "game_path=%GamePath%"

if not defined game_path (
    call :print_error "Game path not found!"
    call :print_info "Please set GamePath environment variable or pass as argument."
    call :print_info "Example: install.bat \"C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2\""
    exit /b 1
)

if not exist "!game_path!" (
    call :print_error "Game directory not found: !game_path!"
    exit /b 1
)

set "mod_dir=!game_path!\mods\STS2-RunShowcase"

call :print_info "Installing to !mod_dir!..."

:: 创建mods目录
if not exist "!game_path!\mods" mkdir "!game_path!\mods"

:: 创建mod目录
if not exist "!mod_dir!" mkdir "!mod_dir!"

:: 复制文件
copy "mod\STS2-RunShowcase.dll" "!mod_dir!\" >nul
copy "mod\STS2-RunShowcase.json" "!mod_dir!\" >nul
copy "mod\config.ini" "!mod_dir!\" >nul

call :print_success "Installation completed!"
call :print_info "Please restart your game to load the mod."
goto :eof

:: 显示帮助
:show_help
echo STS2-RunShowcase Build Script
echo.
echo Usage: %~nx0 [command] [game_path]
echo.
echo Commands:
echo   clean      Clean build directory
echo   build      Build the project
echo   package    Create release package
echo   install    Install mod to game directory
echo   help       Show this help message
echo.
echo Examples:
echo   %~nx0 build
echo   %~nx0 package
echo   %~nx0 install
echo   %~nx0 install "D:\Steam\steamapps\common\Slay the Spire 2"
echo.
echo Environment Variables:
echo   GamePath   Path to Slay the Spire 2 installation
goto :eof

:: 主函数
:main
call :check_dependencies

if "%1"=="" (
    call :build
    goto :eof
)

if "%1"=="clean" (
    call :clean
) else if "%1"=="build" (
    call :build
) else if "%1"=="package" (
    call :build
    call :package
) else if "%1"=="install" (
    call :build
    call :install "%~2"
) else if "%1"=="help" (
    call :show_help
) else if "%1"=="--help" (
    call :show_help
) else if "%1"=="-h" (
    call :show_help
) else (
    call :print_error "Unknown command: %1"
    call :show_help
    exit /b 1
)

goto :eof

call :main %*
