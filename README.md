# Sample Multi-Language Application

This repository contains minimal sample applications in multiple languages used
for **code scanning testing** (CodeQL and related tools). The apps are
intentionally small and are not meant to be production-grade or fully buildable.

## Languages

| Language       | Path                  |
| -------------- | --------------------- |
| C# Console     | `src/csharp-console`  |
| C# Web         | `src/csharp-web`      |
| Python         | `src/python`          |
| Node.js        | `src/nodejs`          |
| Java           | `src/java`            |
| Go             | `src/go`              |
| TypeScript     | `src/typescript`      |
| Ruby           | `src/ruby`            |
| Rust           | `src/rust`            |
| C++            | `src/cpp`             |

## CI/CD

GitHub Actions workflows live in `.github/workflows`:

- `build.yml` - build workflow
- `codeql-analysis.yml` - CodeQL security scanning
- `lint.yml` - linting workflow
