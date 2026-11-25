# Security Policy

## Runtime Protection

Application-level request throttling is documented in
[RATE_LIMITING.md](RATE_LIMITING.md). It describes the active login and
endpoint limits, antiforgery behavior, deployment assumptions, and the
remaining need for external DDoS protection in production.

## Supported Versions

The following versions of this project are currently supported with security updates:

| Version | Supported |
|----------|------------|
| main (latest) | ✅ |
| older releases | ❌ |

---

## Reporting a Vulnerability

If you discover a security vulnerability, **please do not create a public issue**.  
Instead, report it privately through one of these channels:

- **GitHub private vulnerability reporting:** [Report a vulnerability](https://github.com/BIH-MI/pap/security/advisories/new) (Security tab → *Report a vulnerability*)
- **E-mail:** <projektanfrageportal@charite.de> (subject: "Security")

### Steps
1. Send a short description of the issue and reproduction steps (if possible).  
2. We will confirm receipt within **3–5 business days**.  
3. You will be informed of the fix status and release schedule once validated.  

---

## Guidelines

- Do **not** publicly disclose details of the vulnerability until an official fix is released.  
- If you are submitting a proof of concept, please avoid destructive payloads or data exposure.  
- We will credit reporters who responsibly disclose issues, if they wish to be acknowledged.  

---

Thank you for helping us keep this project secure and reliable.
