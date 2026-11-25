# Contributing Guide

Thank you for your interest in contributing to this project!  
Contributions — whether code, documentation, testing, or ideas — are always welcome.  
This document explains how to contribute and what standards we follow.

---

## 📋 Requirements

- .NET SDK 8.0 or later  
- Git and a GitHub account  
- Basic knowledge of Git, Pull Requests, and C#/.NET projects  

---

## 🧩 How to Contribute

### 1. Report Issues
- Use the [issue templates](https://github.com/BIH-MI/pap/issues/new/choose) on GitHub.  
- Describe the bug or feature request as clearly as possible.  
- Include logs, screenshots, or code samples if relevant.  

### 2. Suggest Improvements
- Open an [enhancement request](https://github.com/BIH-MI/pap/issues/new/choose) to propose new ideas.  
- We'll discuss feasibility and potential implementation together.

### 3. Submit Code (Pull Requests)
1. **Fork** the repository.  
2. **Create a feature branch:**
   ```bash
   git checkout -b feature/my-contribution
   ```
3. **Implement** your changes.  
4. **Test** locally:
   ```bash
   dotnet test
   ```
5. **Format & Analyze Code:**
   ```bash
   dotnet format
   dotnet build
   ```
6. **Commit & Push:**
   ```bash
   git add .
   git commit -m "Add: new feature XYZ"
   git push origin feature/my-contribution
   ```
7. Open a **Pull Request** on GitHub.

---

## 🔍 Code Guidelines

- **Code Style:** Follow standard .NET / C# coding conventions.  
- **Formatting:** Always run `dotnet format` before committing.  
- **Comments:** Use XML documentation and concise, meaningful comments.  
- **Architecture:** Keep Controllers, Services, and Models properly separated.  
- **Security:** Never commit secrets, API keys, or internal URLs.  

---

## 🧪 Testing

- Add **unit or integration tests** for every new feature or bugfix.  
- Recommended frameworks: **xUnit** or **NUnit**.  
- GitHub Actions automatically run tests on every Pull Request.

---

## 🧾 License & Copyright

By submitting a Pull Request, you agree that your contribution will be licensed  
under the same terms as this project (MIT License).

---

## 💬 Communication

- For general questions, open a [GitHub issue](https://github.com/BIH-MI/pap/issues) or write to <projektanfrageportal@charite.de>.  
- For large changes, open an issue before starting implementation.  
- Be respectful and constructive — we follow the [Code of Conduct](./CODE_OF_CONDUCT.md).

---

## ❤️ Thank You

Every contribution — big or small — helps make this project better.  
We appreciate your time and effort!
