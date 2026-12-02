
using Azure;
using Azure.Core;
using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.Resources;
using Azure.ResourceManager.Storage;
using Azure.ResourceManager.Storage.Models;
using Azure.Storage.Blobs;

using System;

public class Program
{
    public static async Task Main(string[] args)
    {
        // Configuration
        string subscriptionId =
            Environment.GetEnvironmentVariable("AZURE_SUBSCRIPTION_ID")
            ?? throw new InvalidOperationException(
                "AZURE_SUBSCRIPTION_ID is required.");

        string location = "westus2";

        string resourceGroupName = "rg-blob-storage-demo";
        string storageAccountName = "stblobdemo12345";
        string containerName = "documents";

        // Authenticate with Azure
        var credential = new DefaultAzureCredential();

        var armClient = new ArmClient(
            credential,
            subscriptionId);

        // Get subscription
        SubscriptionResource subscription =
            await armClient.GetDefaultSubscriptionAsync();

        // 1. Create Resource Group
        Console.WriteLine("Creating resource group...");

        var resourceGroupData =
            new ResourceGroupData(location);

        ArmOperation<ResourceGroupResource> rgOperation =
            await subscription.GetResourceGroups()
                .CreateOrUpdateAsync(
                    WaitUntil.Completed,
                    resourceGroupName,
                    resourceGroupData);

        ResourceGroupResource resourceGroup =
            rgOperation.Value;

        Console.WriteLine(
            $"Resource Group created: {resourceGroupName}");

        // 2. Create Storage Account
        Console.WriteLine("Creating storage account...");

        var storageParameters =
            new StorageAccountCreateOrUpdateContent(
                new StorageSku(StorageSkuName.StandardLrs),
                StorageKind.StorageV2,
                location)
            {
                AccessTier = StorageAccountAccessTier.Hot,
                EnableHttpsTrafficOnly = true,
                MinimumTlsVersion = StorageMinimumTlsVersion.Tls1_2,
                AllowBlobPublicAccess = false
            };

        ArmOperation<StorageAccountResource> storageOperation =
            await resourceGroup.GetStorageAccounts()
                .CreateOrUpdateAsync(
                    WaitUntil.Completed,
                    storageAccountName,
                    storageParameters);

        StorageAccountResource storageAccount =
            storageOperation.Value;

        Console.WriteLine(
            $"Storage Account created: {storageAccountName}");

        // 3. Create Blob Storage Container
        Console.WriteLine("Creating blob container...");

        string blobEndpoint =
            $"https://{storageAccountName}.blob.core.windows.net";

        var blobServiceClient =
            new BlobServiceClient(
                new Uri(blobEndpoint),
                credential);

        BlobContainerClient containerClient =
            await blobServiceClient.CreateBlobContainerAsync(
                containerName);

        Console.WriteLine(
            $"Blob container created: {containerClient.Name}");

        Console.WriteLine("Azure deployment completed!");
        Console.WriteLine(
            $"Resource Group: {resourceGroupName}");
        Console.WriteLine(
            $"Storage Account: {storageAccountName}");
        Console.WriteLine(
            $"Blob Endpoint: {blobEndpoint}");
        Console.WriteLine(
            $"Container: {containerName}");
    }
}
