#!/bin/bash

# STS2-RunShowcase Build Script
# 用于构建和安装Mod

set -e

# 颜色定义
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# 打印带颜色的消息
print_info() {
    echo -e "${BLUE}[INFO]${NC} $1"
}

print_success() {
    echo -e "${GREEN}[SUCCESS]${NC} $1"
}

print_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
}

print_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

# 检查依赖
check_dependencies() {
    print_info "Checking dependencies..."

    if ! command -v dotnet &> /dev/null; then
        print_error "dotnet SDK is not installed. Please install .NET SDK 6.0 or later."
        exit 1
    fi

    print_success "All dependencies are satisfied."
}

# 清理构建目录
clean() {
    print_info "Cleaning build directory..."
    dotnet clean src/STS2-RunShowcase/STS2-RunShowcase.csproj -c Release
    print_success "Clean completed."
}

# 构建项目
build() {
    print_info "Building STS2-RunShowcase..."
    dotnet build src/STS2-RunShowcase/STS2-RunShowcase.csproj -c Release
    print_success "Build completed successfully!"
}

# 运行测试
test() {
    print_info "Running tests..."
    # 如果有测试项目，可以在这里添加
    print_warning "No tests configured yet."
}

# 安装到游戏目录
install() {
    local game_path="${GamePath:-}"

    if [ -z "$game_path" ]; then
        print_error "GamePath environment variable is not set."
        print_info "Please set it to your Slay the Spire 2 installation directory."
        print_info "Example: export GamePath='/path/to/slay/the/spire2'"
        exit 1
    fi

    if [ ! -d "$game_path" ]; then
        print_error "Game directory not found: $game_path"
        exit 1
    fi

    local plugin_dir="$game_path/BepInEx/plugins/STS2-RunShowcase"

    print_info "Installing to $plugin_dir..."

    # 创建目录
    mkdir -p "$plugin_dir"

    # 复制DLL
    cp src/STS2-RunShowcase/bin/Release/net472/STS2-RunShowcase.dll "$plugin_dir/"

    print_success "Installation completed!"
    print_info "Please restart your game to load the mod."
}

# 打包发布
package() {
    print_info "Creating release package..."

    local version=$(grep -oP '<Version>\K[^<]+' src/STS2-RunShowcase/STS2-RunShowcase.csproj)
    local package_name="STS2-RunShowcase-v${version}"

    # 创建打包目录
    mkdir -p "dist/$package_name"

    # 复制文件
    cp src/STS2-RunShowcase/bin/Release/net472/STS2-RunShowcase.dll "dist/$package_name/"
    cp README.md "dist/$package_name/"
    cp LICENSE "dist/$package_name/"

    # 创建ZIP
    cd dist
    zip -r "${package_name}.zip" "$package_name"
    cd ..

    print_success "Package created: dist/${package_name}.zip"
}

# 显示帮助
show_help() {
    echo "STS2-RunShowcase Build Script"
    echo ""
    echo "Usage: $0 [command]"
    echo ""
    echo "Commands:"
    echo "  clean      Clean build directory"
    echo "  build      Build the project"
    echo "  test       Run tests"
    echo "  install    Install mod to game directory"
    echo "  package    Create release package"
    echo "  help       Show this help message"
    echo ""
    echo "Environment Variables:"
    echo "  GamePath   Path to Slay the Spire 2 installation"
    echo ""
    echo "Examples:"
    echo "  $0 build"
    echo "  $0 install"
    echo "  GamePath='/path/to/game' $0 install"
}

# 主函数
main() {
    check_dependencies

    case "${1:-build}" in
        clean)
            clean
            ;;
        build)
            build
            ;;
        test)
            test
            ;;
        install)
            build
            install
            ;;
        package)
            build
            package
            ;;
        help|--help|-h)
            show_help
            ;;
        *)
            print_error "Unknown command: $1"
            show_help
            exit 1
            ;;
    esac
}

main "$@"
