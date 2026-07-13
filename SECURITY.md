# Security Policy

## Supported Versions

As a template repository, only the latest `main` branch is supported. Repositories created
from this template are responsible for their own security posture once generated.

| Version | Supported          |
| ------- | ------------------- |
| latest (`main`) | :white_check_mark: |
| older tagged releases | :x: |

## Reporting a Vulnerability

Please **do not** open a public GitHub issue for security vulnerabilities.

Instead, use GitHub's private vulnerability reporting:

1. Go to the repository's **Security** tab.
2. Click **Report a vulnerability**.
3. Describe the issue, including reproduction steps and potential impact.

If private reporting is not available, email the maintainers listed in the repository's
`CODEOWNERS`/`README.md` contact section instead of filing a public issue.

You should expect an initial response within 5 business days. We'll work with you to
understand and validate the issue, and to agree on a disclosure timeline before any public
announcement.

## Scope

This template ships with several security-relevant defaults that are worth knowing about
when reporting or triaging:

- JWT signing secret is never committed - see `docs/Authentication.md`.
- Refresh tokens use rotation + reuse detection (see `docs/Authentication.md`).
- CORS is restricted by default to `Origin.UI`'s configured origin.
- Password policy requires 8+ characters with upper/lower/digit/non-alphanumeric.

If you find a way to bypass any of the above, that's exactly the kind of report this policy
is for.
