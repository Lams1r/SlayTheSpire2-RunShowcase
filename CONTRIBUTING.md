# Contributing to STS2-RunShowcase

Thank you for your interest in contributing to STS2-RunShowcase! This document provides guidelines and information for contributors.

## Table of Contents

- [Code of Conduct](#code-of-conduct)
- [How to Contribute](#how-to-contribute)
- [Development Setup](#development-setup)
- [Coding Standards](#coding-standards)
- [Pull Request Process](#pull-request-process)
- [Reporting Bugs](#reporting-bugs)
- [Suggesting Features](#suggesting-features)
- [Community](#community)

## Code of Conduct

This project and everyone participating in it is governed by our [Code of Conduct](CODE_OF_CONDUCT.md). By participating, you are expected to uphold this code.

## How to Contribute

### Types of Contributions

1. **Bug Reports**: Help us identify and fix bugs
2. **Feature Requests**: Suggest new features or improvements
3. **Code Contributions**: Submit code changes via Pull Requests
4. **Documentation**: Improve or translate documentation
5. **Testing**: Help test the mod and report issues
6. **Design**: Create UI/UX improvements or assets

### Getting Started

1. **Fork the Repository**
   ```bash
   # Click the "Fork" button on GitHub
   ```

2. **Clone Your Fork**
   ```bash
   git clone https://github.com/YOUR_USERNAME/STS2-RunShowcase.git
   cd STS2-RunShowcase
   ```

3. **Add Upstream Remote**
   ```bash
   git remote add upstream https://github.com/ORIGINAL_USERNAME/STS2-RunShowcase.git
   ```

4. **Create a Branch**
   ```bash
   git checkout -b feature/your-feature-name
   ```

5. **Make Changes and Commit**
   ```bash
   git add .
   git commit -m "Description of your changes"
   ```

6. **Push to Your Fork**
   ```bash
   git push origin feature/your-feature-name
   ```

7. **Create a Pull Request**
   - Go to the original repository
   - Click "New Pull Request"
   - Select your branch
   - Fill in the PR template

## Development Setup

### Prerequisites

- .NET SDK 6.0 or later
- Visual Studio 2022 or JetBrains Rider
- Git
- Slay the Spire 2 (for testing)

### Setting Up the Development Environment

1. **Install Dependencies**
   ```bash
   # Install .NET SDK from https://dotnet.microsoft.com/download
   ```

2. **Set Game Path**
   ```bash
   # Windows
   set GamePath=C:\Program Files (x86)\Steam\steamapps\common\Slay the Spire 2

   # Linux/Mac
   export GamePath="/path/to/slay/the/spire2"
   ```

3. **Build the Project**
   ```bash
   dotnet build src/STS2-RunShowcase/STS2-RunShowcase.csproj
   ```

4. **Run Tests**
   ```bash
   dotnet test
   ```

### Using Visual Studio

1. Open `STS2-RunShowcase.sln`
2. Set `GamePath` environment variable in project properties
3. Build the solution (Ctrl+Shift+B)
4. Run tests (Ctrl+R, A)

### Using JetBrains Rider

1. Open the project folder
2. Configure environment variables in Run Configuration
3. Build the project (Ctrl+F9)
4. Run tests (Ctrl+R, R)

## Coding Standards

### C# Coding Conventions

- Follow [Microsoft C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/inside-a-program/coding-conventions)
- Use PascalCase for public members
- Use camelCase for private members and local variables
- Use _camelCase for private fields
- Use UPPER_CASE for constants

### Code Style

```csharp
// Good
public class MyClass
{
    private const int MAX_VALUE = 100;
    private readonly int _myField;

    public int MyProperty { get; set; }

    public void MyMethod()
    {
        int localVar = 10;
        // ...
    }
}

// Bad
public class my_class
{
    public const int max_value = 100;
    public int myField;

    public int myProperty { get; set; }

    public void myMethod()
    {
        int LocalVar = 10;
        // ...
    }
}
```

### Naming Conventions

- **Classes**: PascalCase (`RunDataCollector`)
- **Methods**: PascalCase (`CollectData`)
- **Properties**: PascalCase (`RunData`)
- **Fields**: _camelCase (`_runData`)
- **Parameters**: camelCase (`runData`)
- **Local Variables**: camelCase (`localVar`)
- **Constants**: UPPER_CASE (`MAX_VALUE`)
- **Namespaces**: PascalCase (`STS2_RunShowcase.Core`)

### Comments

```csharp
// Good - Explains why
// Use a hash set for O(1) lookup performance
var processedItems = new HashSet<int>();

// Good - Explains complex logic
if (condition1 && condition2 || condition3)
{
    // Complex business logic explanation
}

// Bad - Obvious comment
// Increment counter
counter++;

// Bad - TODO without context
// TODO: Fix this
```

### Code Organization

```csharp
// File: MyClass.cs

using System;                    // System namespaces
using UnityEngine;               // Unity namespaces
using STS2_RunShowcase.Data;    // Project namespaces

namespace STS2_RunShowcase.Core
{
    public class MyClass
    {
        #region Constants
        private const int MAX_VALUE = 100;
        #endregion

        #region Fields
        private readonly int _field;
        #endregion

        #region Properties
        public int Property { get; set; }
        #endregion

        #region Constructors
        public MyClass()
        {
            // Constructor logic
        }
        #endregion

        #region Public Methods
        public void PublicMethod()
        {
            // Method logic
        }
        #endregion

        #region Private Methods
        private void PrivateMethod()
        {
            // Method logic
        }
        #endregion
    }
}
```

## Pull Request Process

### Before Submitting

1. **Ensure Code Quality**
   - Code compiles without errors
   - No warnings (or justified warnings)
   - Follows coding standards
   - Includes appropriate comments

2. **Test Your Changes**
   - Run existing tests
   - Add new tests if needed
   - Test in-game functionality

3. **Update Documentation**
   - Update README if needed
   - Add/update code comments
   - Update CHANGELOG.md

### PR Template

```markdown
## Description
Brief description of the changes

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Breaking change
- [ ] Documentation update

## Testing
- [ ] Unit tests pass
- [ ] Integration tests pass
- [ ] Tested in-game

## Checklist
- [ ] My code follows the project's coding standards
- [ ] I have added tests that prove my fix/feature works
- [ ] I have updated the documentation accordingly
- [ ] My changes generate no new warnings
- [ ] I have added tests that prove my fix is effective
- [ ] New and existing unit tests pass locally with my changes

## Screenshots (if applicable)
Add screenshots to demonstrate visual changes

## Related Issues
Closes #123
Relates to #456
```

### Review Process

1. **Automated Checks**
   - Build passes
   - Tests pass
   - Code style checks

2. **Code Review**
   - At least one maintainer reviews
   - Address feedback promptly
   - Make requested changes

3. **Merge**
   - Maintainer merges the PR
   - Delete the feature branch

## Reporting Bugs

### Bug Report Template

```markdown
## Bug Description
Clear and concise description of the bug

## Steps to Reproduce
1. Go to '...'
2. Click on '...'
3. Scroll down to '...'
4. See error

## Expected Behavior
What you expected to happen

## Actual Behavior
What actually happened

## Screenshots
If applicable, add screenshots

## Environment
- OS: [e.g., Windows 10]
- Game Version: [e.g., 1.0.0]
- Mod Version: [e.g., 1.0.0]
- BepInEx Version: [e.g., 5.4.21]

## Additional Context
Any other information that might be helpful

## Log Files
Attach relevant log files from:
- BepInEx/Output.log
- BepInEx/LogOutput.log
```

## Suggesting Features

### Feature Request Template

```markdown
## Feature Description
Clear and concise description of the feature

## Problem Statement
What problem does this feature solve?

## Proposed Solution
How should this feature work?

## Alternatives Considered
What other approaches did you consider?

## Additional Context
Any other information or screenshots

## Implementation Ideas
If you have implementation ideas, share them here
```

## Community

### Communication Channels

- **GitHub Issues**: For bug reports and feature requests
- **GitHub Discussions**: For general questions and discussions
- **Discord**: For real-time chat and community support

### Getting Help

1. **Check Documentation**
   - README.md
   - docs/DEVELOPMENT.md
   - Existing issues and discussions

2. **Ask Questions**
   - Use GitHub Discussions for questions
   - Provide context and details
   - Be patient and respectful

3. **Help Others**
   - Answer questions in issues
   - Review pull requests
   - Share your knowledge

### Recognition

Contributors will be recognized in:
- README.md contributors section
- Release notes
- Project documentation

## License

By contributing to this project, you agree that your contributions will be licensed under the [MIT License](LICENSE).

---

Thank you for contributing to STS2-RunShowcase! Your help makes this project better for everyone.
