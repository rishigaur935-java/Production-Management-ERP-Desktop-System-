# LAN Login Page - GitHub Safe Setup

## What changed

Hardcoded SMTP/mail credentials were removed from the source code. Mail settings are now loaded from Windows environment variables using `SecureAppConfig.cs`.

Required variables:

```text
LAN_SMTP_EMAIL
LAN_SMTP_PASSWORD
```

Optional variables:

```text
LAN_SMTP_HOST=smtp.gmail.com
LAN_SMTP_PORT=587
LAN_SMTP_ENABLE_SSL=true
```

## Set environment variables on Windows

Open Command Prompt and run these commands with your real values:

```bat
setx LAN_SMTP_EMAIL "your-sender-email@example.com"
setx LAN_SMTP_PASSWORD "your-app-password-here"
setx LAN_SMTP_HOST "smtp.gmail.com"
setx LAN_SMTP_PORT "587"
setx LAN_SMTP_ENABLE_SSL "true"
```

Close Visual Studio and open it again after running `setx`, because new environment variables are loaded only in new app sessions.

## Restore packages in Visual Studio

1. Open `lanloginpage.slnx` in Visual Studio.
2. Right-click the solution.
3. Click **Restore NuGet Packages**.
4. Build the solution.

## Push to GitHub

Create an empty GitHub repository first, then run these commands inside the cleaned project folder:

```bash
git init
git add .
git commit -m "Initial safe project upload"
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPOSITORY_NAME.git
git push -u origin main
```

## Important

If the old email password was present in code, change/rotate that email app password before making the repository public.
