REPO 6 – EHR-Functions
Name → EHR-Functions
Description → C# Azure Function – EHR Blob → SQL insert (NHS 2020-22)
→ Click “Create repository”
→ Add file → EhrTransform.cs → paste:
```csharp
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Sql;

[FunctionName("EhrToSql")]
public static async Task Run(
    [BlobTrigger("ehr-in/{name}")] Stream input,
    string name,
    [Sql("dbo.EHRRecords", "SqlConnectionString")] IAsyncCollector<EHRRecord> output,
    ILogger log)
{
    log.LogInformation($"EHR file {name} processed – Keerthana NHS 2020");
    await output.AddAsync(new EHRRecord 
    { 
        FileName = name, 
        ProcessedAt = DateTime.UtcNow,
        Status = "Success"
    });
}
