# .NET Lambda + Terraform/Terragrunt: trunk-based delivery

This is a one-service reference implementation for a .NET 8 AWS Lambda. It has exactly one service workflow: `.github/workflows/trunk-lambda.yml`.

## What it demonstrates

- **Trunk-based branching:** short-lived `feat/*` branches create PRs; only protected `main` publishes and deploys.
- **One build, many environments:** `dev` → `test` → `prod`, using the exact same ZIP.
- **Versioning:** each main build gets `1.0.<GitHub run number>+<short SHA>` and Terraform publishes a Lambda version.
- **GitHub artifact storage:** the zipped build is uploaded with `actions/upload-artifact` and downloaded for each promotion job. (This sample interprets “GitHub Artifactory” as GitHub Actions Artifacts.)
- **Feature flag:** `FEATURE_GREETING_V2` is an environment variable configured independently in each Terragrunt environment.
- **Secrets:** AWS identity, region, Terraform backend, and any sensitive values remain GitHub Secrets.
- **Four-release rollback:** a manual workflow dispatch moves the `live` Lambda alias to 1–4 published versions before its current target.

## Repository layout

```text
.github/workflows/trunk-lambda.yml  # only workflow for this service
app/TrunkLambda/                    # .NET 8 Lambda source and test project
infrastructure/modules/lambda/      # reusable Terraform module
infrastructure/live/{dev,test,prod} # Terragrunt configurations
```

## GitHub setup

1. Create `dev`, `test`, and `prod` GitHub Environments. Require reviewers for `test` and `prod` if desired.
2. Add these GitHub Actions secrets (environment-scoped secrets are recommended for `test`/`prod`):

| Secret | Description |
|---|---|
| `AWS_ROLE_ARN` | OIDC role ARN that GitHub Actions assumes |
| `AWS_REGION` | Example: `ap-south-1` |
| `TF_STATE_BUCKET` | Existing S3 Terraform-state bucket |
| `TF_LOCK_TABLE` | Existing DynamoDB Terraform lock table |

The AWS role needs permission to manage the Lambda, its execution role, CloudWatch log group, and the configured Terraform backend. OIDC avoids storing long-lived AWS access keys in GitHub.

## Trunk-based flow

1. Create `feat/my-change` from `main`; keep it short-lived.
2. Open a pull request. The workflow runs `dotnet test`; it does not deploy.
3. Merge after review. The workflow builds `lambda.zip`, stores it as a GitHub Actions artifact, then deploys to `dev`.
4. GitHub Environment protection gates the promotion to `test` and then `prod`.
5. Call the Lambda via the `live` alias, not `$LATEST`.

## Rollback

From **Actions → .NET Lambda trunk delivery → Run workflow**, set `operation` to `rollback`, select the environment, and choose 1–4 iterations. The workflow finds the alias’s current published version and moves it backward by that many published versions. It does not rebuild or redeploy code.

Keep at least the current release plus four earlier published Lambda versions if you later introduce a version-cleanup policy.
