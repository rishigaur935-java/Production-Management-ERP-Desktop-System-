# Security Notes

This repository has been cleaned for GitHub.

- Do not hardcode company email passwords, Gmail app passwords, API keys, or database passwords.
- SMTP credentials are read from environment variables through `SecureAppConfig.cs`.
- The following folders/files should stay out of GitHub: `.vs/`, `bin/`, `obj/`, `packages/`, `.env`, logs, and generated PDFs.
- If a real password was ever stored in this project before, rotate/change that password before pushing publicly.
