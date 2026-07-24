include "root" { path = find_in_parent_folders("terragrunt.hcl") }
terraform { source = "../../modules/lambda" }
inputs = { feature_greeting_v2 = false }
