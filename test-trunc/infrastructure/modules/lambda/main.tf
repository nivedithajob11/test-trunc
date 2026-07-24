locals {
  function_name = "${var.application}-${var.environment}"
  tags = { Application = var.application, Environment = var.environment, ReleaseVersion = var.artifact_version, ManagedBy = "Terraform" }
}

resource "aws_iam_role" "lambda" {
  name = "${local.function_name}-execution"
  assume_role_policy = jsonencode({ Version = "2012-10-17", Statement = [{ Effect = "Allow", Principal = { Service = "lambda.amazonaws.com" }, Action = "sts:AssumeRole" }] })
  tags = local.tags
}

resource "aws_iam_role_policy_attachment" "logs" {
  role = aws_iam_role.lambda.name
  policy_arn = "arn:aws:iam::aws:policy/service-role/AWSLambdaBasicExecutionRole"
}

resource "aws_cloudwatch_log_group" "lambda" {
  name = "/aws/lambda/${local.function_name}"
  retention_in_days = 30
  tags = local.tags
}

resource "aws_lambda_function" "this" {
  function_name = local.function_name
  role = aws_iam_role.lambda.arn
  runtime = "dotnet8"
  handler = "TrunkLambda::TrunkLambda.Function::FunctionHandler"
  filename = var.artifact_path
  source_code_hash = filebase64sha256(var.artifact_path)
  publish = true
  timeout = 15
  memory_size = 256
  environment { variables = { FEATURE_GREETING_V2 = tostring(var.feature_greeting_v2), RELEASE_VERSION = var.artifact_version } }
  tags = local.tags
  depends_on = [aws_iam_role_policy_attachment.logs, aws_cloudwatch_log_group.lambda]
}

# Invoke this alias from API Gateway/EventBridge; never invoke $LATEST directly.
resource "aws_lambda_alias" "live" {
  name = "live"
  function_name = aws_lambda_function.this.function_name
  function_version = aws_lambda_function.this.version
  description = "Stable release alias; workflow can move it backward for rollback"
}
