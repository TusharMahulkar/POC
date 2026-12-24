using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

namespace AzureKeyVaultDemo
{
    internal class Program
    {
        public async static Task Main(string[] args)
        {
            string keyVaultUrl = "<KeyValutURL>";
            string tenantId = "<Enter tenant ID>";
            string clientId = "<Enter Client ID>";
            string clientSecret = "<Enter Client Secret>";

            // Authenticate the application
            var credential = new ClientSecretCredential(tenantId, clientId,clientSecret);

            // Create Key Vault client
            var client = new SecretClient(new Uri(keyVaultUrl),credential);

            // Retrieve secret from Key Vault
            KeyVaultSecret secret = await client.GetSecretAsync("BlobStoreConnectionString");

            string secretValue = secret.Value;

            Console.WriteLine("Secret retrieved successfully.");

            // Only for testing with a dummy secret
            Console.WriteLine(secretValue);
        }
    }    
}
