# Troubleshooting

## The app says "Service not available"

The API did not answer within 10 seconds. The API sleeps when nobody uses it, so first wait 30 seconds and try again.

Still not working? Check the API:

```
az containerapp logs show --name studentbudget-api --resource-group rg-studentbudget --tail 40
```

Look for `Unhandled exception` or `Error`.

You can also test if the API is online:

```
curl.exe -i https://studentbudget-api.ambitiouscliff-7ba7ab7e.spaincentral.azurecontainerapps.io/api/expenses
```

`401 Unauthorized` means the API works.

## Common errors

**`Login failed for user 'budgetadmin'`**
The SQL password and the password in Key Vault are not the same. Set the same password on both (see below) and restart the API.

**`Client with IP address ... is not allowed`**
The SQL firewall blocks Azure. In the portal go to the SQL server, Networking, and turn on "Allow Azure services".

**`Forbidden` when reading Key Vault**
The API has no access to Key Vault anymore. Give it access again (see below) and restart the API.

## Restart the API

The API only reads Key Vault when it starts. Use a different number every time:

```
az containerapp update --name studentbudget-api --resource-group rg-studentbudget --set-env-vars "RESTARTED=5"
```

## Change the SQL password

The password must be the same on the SQL server and in Key Vault. Use only letters and digits.

```
$rg = "rg-studentbudget"; $kv = "kv-studentbudget-vv1234"
$sql = az sql server list --resource-group $rg --query "[?location=='spaincentral'].name | [0]" --output tsv
$sqlPassword = Read-Host "New SQL password"
az sql server update --name $sql --resource-group $rg --admin-password $sqlPassword --output none
$connection = "Server=tcp:$sql.database.windows.net,1433;Database=StudentBudgetDb;User ID=budgetadmin;Password=$sqlPassword;Encrypt=True;Connection Timeout=60;"
az keyvault secret set --vault-name $kv --name "ConnectionStrings--DefaultConnection" --value $connection --output none
```

Then restart the API.

## Give the API access to Key Vault

```
$principalId = az containerapp show --name studentbudget-api --resource-group rg-studentbudget --query identity.principalId --output tsv
az keyvault set-policy --name kv-studentbudget-vv1234 --object-id $principalId --secret-permissions get list
```

Then restart the API.

## GitHub Actions is red

Open the Actions tab on GitHub and click the red step.

- **Test** - a test fails. Fix it in Visual Studio and push again. Nothing was deployed.
- **azure/login** - the secret `AZURE_CREDENTIALS` is wrong or expired.
- **Build and push** or **Deploy** - read the last lines of the step.

## A new version broke the app

Go back to the version before. First list the images (newest first):

```
az acr repository show-tags --name acrstudentbudgetvv1234 --repository studentbudget-api --orderby time_desc --output table
```

Then use the second one:

```
az containerapp update --name studentbudget-api --resource-group rg-studentbudget --image acrstudentbudgetvv1234.azurecr.io/studentbudget-api:<tag>
```

## Is it the code or Azure?

Run it locally with `docker compose up --build -d`.
- Also broken locally: the problem is in the code.
- Works locally: the problem is a setting in Azure.
