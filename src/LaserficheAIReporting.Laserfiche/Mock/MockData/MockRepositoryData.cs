using LaserficheAIReporting.Domain.Models;

namespace LaserficheAIReporting.Laserfiche.Mock.MockData;

/// <summary>
/// Realistic mock Laserfiche repositories, templates, fields and documents
/// for Phase 1 development.  All data is synthetic — no real Laserfiche
/// environment is required to run the application.
/// </summary>
public static class MockRepositoryData
{
    // ── Repositories ──────────────────────────────────────────────────────────

    public static readonly IReadOnlyList<RepositoryInfo> Repositories = new[]
    {
        new RepositoryInfo { Id = "TestEmployee",     Name = "TestEmployee",     DisplayName = "Test Employee Repository",       Description = "Primary test repository for employee-related documents." },
        new RepositoryInfo { Id = "NewEmployeeTest",  Name = "NewEmployeeTest",  DisplayName = "New Employee Test Repository",   Description = "Secondary test repository for new-hire workflows." },
        new RepositoryInfo { Id = "NewLFWorkflow",    Name = "NewLFWorkflow",    DisplayName = "New LF Workflow Repository",     Description = "Repository used for Laserfiche workflow testing." },
        new RepositoryInfo { Id = "LFNewRepoWF",      Name = "LFNewRepoWF",      DisplayName = "LF New Repository Workflow",     Description = "Repository for new-repository workflow configurations." }
    };

    // ── Templates ─────────────────────────────────────────────────────────────

    public static readonly IReadOnlyList<TemplateDefinition> Templates = new[]
    {
        new TemplateDefinition
        {
            Id = "template-contract",
            Name = "Contract",
            Description = "Legal contracts and agreements",
            Fields = new[]
            {
                new FieldDefinition { Id = "f-contract-number",  Name = "Contract Number",  DataType = FieldDataType.Text,    IsRequired = true },
                new FieldDefinition { Id = "f-vendor",           Name = "Vendor",           DataType = FieldDataType.Text,    IsRequired = true },
                new FieldDefinition { Id = "f-contract-value",   Name = "Contract Value",   DataType = FieldDataType.Decimal, IsRequired = false },
                new FieldDefinition { Id = "f-department",       Name = "Department",       DataType = FieldDataType.List,    IsRequired = true,
                    AllowedValues = new[] { "Finance", "HR", "IT", "Legal", "Operations", "Sales", "Marketing" } },
                new FieldDefinition { Id = "f-expiration-date",  Name = "Expiration Date",  DataType = FieldDataType.Date,    IsRequired = false },
                new FieldDefinition { Id = "f-effective-date",   Name = "Effective Date",   DataType = FieldDataType.Date,    IsRequired = false },
                new FieldDefinition { Id = "f-status",           Name = "Status",           DataType = FieldDataType.List,    IsRequired = true,
                    AllowedValues = new[] { "Active", "Expired", "Pending", "Terminated", "Under Review" } },
                new FieldDefinition { Id = "f-contract-type",    Name = "Contract Type",    DataType = FieldDataType.List,    IsRequired = false,
                    AllowedValues = new[] { "Service Agreement", "NDA", "Lease", "Purchase Order", "License", "Employment" } },
                new FieldDefinition { Id = "f-contact-name",     Name = "Contact Name",     DataType = FieldDataType.Text,    IsRequired = false },
                new FieldDefinition { Id = "f-notes",            Name = "Notes",            DataType = FieldDataType.Text,    IsRequired = false }
            }
        },
        new TemplateDefinition
        {
            Id = "template-training",
            Name = "Training Request",
            Description = "Employee training and development requests",
            Fields = new[]
            {
                new FieldDefinition { Id = "f-tr-employee",      Name = "Employee",         DataType = FieldDataType.Text,    IsRequired = true },
                new FieldDefinition { Id = "f-tr-employee-id",   Name = "Employee ID",      DataType = FieldDataType.Text,    IsRequired = false },
                new FieldDefinition { Id = "f-tr-department",    Name = "Department",       DataType = FieldDataType.List,    IsRequired = true,
                    AllowedValues = new[] { "Finance", "HR", "IT", "Legal", "Operations", "Sales", "Marketing" } },
                new FieldDefinition { Id = "f-tr-course",        Name = "Course",           DataType = FieldDataType.Text,    IsRequired = true },
                new FieldDefinition { Id = "f-tr-provider",      Name = "Training Provider",DataType = FieldDataType.Text,    IsRequired = false },
                new FieldDefinition { Id = "f-tr-request-date",  Name = "Request Date",     DataType = FieldDataType.Date,    IsRequired = true },
                new FieldDefinition { Id = "f-tr-training-date", Name = "Training Date",    DataType = FieldDataType.Date,    IsRequired = false },
                new FieldDefinition { Id = "f-tr-cost",          Name = "Cost",             DataType = FieldDataType.Decimal, IsRequired = false },
                new FieldDefinition { Id = "f-tr-status",        Name = "Status",           DataType = FieldDataType.List,    IsRequired = true,
                    AllowedValues = new[] { "Pending", "Approved", "Completed", "Cancelled", "Denied" } },
                new FieldDefinition { Id = "f-tr-manager",       Name = "Manager",          DataType = FieldDataType.Text,    IsRequired = false }
            }
        },
        new TemplateDefinition
        {
            Id = "template-purchase",
            Name = "Purchase Request",
            Description = "Purchase orders and procurement requests",
            Fields = new[]
            {
                new FieldDefinition { Id = "f-pr-number",        Name = "PR Number",        DataType = FieldDataType.Text,    IsRequired = true },
                new FieldDefinition { Id = "f-pr-requestor",     Name = "Requestor",        DataType = FieldDataType.Text,    IsRequired = true },
                new FieldDefinition { Id = "f-pr-department",    Name = "Department",       DataType = FieldDataType.List,    IsRequired = true,
                    AllowedValues = new[] { "Finance", "HR", "IT", "Legal", "Operations", "Sales", "Marketing" } },
                new FieldDefinition { Id = "f-pr-vendor",        Name = "Vendor",           DataType = FieldDataType.Text,    IsRequired = false },
                new FieldDefinition { Id = "f-pr-amount",        Name = "Amount",           DataType = FieldDataType.Decimal, IsRequired = true },
                new FieldDefinition { Id = "f-pr-request-date",  Name = "Request Date",     DataType = FieldDataType.Date,    IsRequired = true },
                new FieldDefinition { Id = "f-pr-required-by",   Name = "Required By",      DataType = FieldDataType.Date,    IsRequired = false },
                new FieldDefinition { Id = "f-pr-description",   Name = "Description",      DataType = FieldDataType.Text,    IsRequired = false },
                new FieldDefinition { Id = "f-pr-status",        Name = "Status",           DataType = FieldDataType.List,    IsRequired = true,
                    AllowedValues = new[] { "Draft", "Submitted", "Approved", "Rejected", "Ordered", "Received" } },
                new FieldDefinition { Id = "f-pr-gl-code",       Name = "GL Code",          DataType = FieldDataType.Text,    IsRequired = false }
            }
        },
        new TemplateDefinition
        {
            Id = "template-correspondence",
            Name = "Correspondence",
            Description = "Business letters, emails and formal communications",
            Fields = new[]
            {
                new FieldDefinition { Id = "f-co-subject",       Name = "Subject",          DataType = FieldDataType.Text,    IsRequired = true },
                new FieldDefinition { Id = "f-co-from",          Name = "From",             DataType = FieldDataType.Text,    IsRequired = true },
                new FieldDefinition { Id = "f-co-to",            Name = "To",               DataType = FieldDataType.Text,    IsRequired = true },
                new FieldDefinition { Id = "f-co-date",          Name = "Date",             DataType = FieldDataType.Date,    IsRequired = true },
                new FieldDefinition { Id = "f-co-department",    Name = "Department",       DataType = FieldDataType.List,    IsRequired = false,
                    AllowedValues = new[] { "Finance", "HR", "IT", "Legal", "Operations", "Sales", "Marketing" } },
                new FieldDefinition { Id = "f-co-type",          Name = "Correspondence Type", DataType = FieldDataType.List, IsRequired = false,
                    AllowedValues = new[] { "Letter", "Email", "Memo", "Notice", "Report" } },
                new FieldDefinition { Id = "f-co-status",        Name = "Status",           DataType = FieldDataType.List,    IsRequired = false,
                    AllowedValues = new[] { "Draft", "Sent", "Received", "Archived" } },
                new FieldDefinition { Id = "f-co-reference",     Name = "Reference Number", DataType = FieldDataType.Text,    IsRequired = false }
            }
        }
    };

    // ── Documents ─────────────────────────────────────────────────────────────

    public static IReadOnlyList<DocumentEntry> GetDocuments(string repositoryId)
    {
        return repositoryId switch
        {
            "TestEmployee" or "NewEmployeeTest" => TestEmployeeDocuments,
            "NewLFWorkflow" or "LFNewRepoWF" => WorkflowDocuments,
            _ => TestEmployeeDocuments
        };
    }

    private static readonly IReadOnlyList<DocumentEntry> TestEmployeeDocuments = BuildTestEmployeeDocuments();
    private static readonly IReadOnlyList<DocumentEntry> WorkflowDocuments = BuildWorkflowDocuments();

    private static IReadOnlyList<DocumentEntry> BuildTestEmployeeDocuments()
    {
        var now = DateTimeOffset.UtcNow;
        var docs = new List<DocumentEntry>();

        // --- Contracts ---
        var contractData = new[]
        {
            ("1001","CON-2024-001","Acme Corp",          2_400_000m,"Finance","Active",   now.AddDays(45),  "Service Agreement"),
            ("1002","CON-2024-002","Beta Software Ltd",  1_800_000m,"IT",     "Active",   now.AddDays(62),  "License"),
            ("1003","CON-2024-003","Gamma Consulting",     350_000m,"HR",     "Active",   now.AddDays(88),  "Service Agreement"),
            ("1004","CON-2024-004","Delta Logistics",    1_200_000m,"Operations","Active",now.AddDays(15),  "Purchase Order"),
            ("1005","CON-2024-005","Epsilon Legal",        980_000m,"Legal",  "Active",   now.AddDays(120), "NDA"),
            ("1006","CON-2024-006","Zeta Tech",           450_000m,"IT",     "Active",   now.AddDays(33),  "License"),
            ("1007","CON-2024-007","Eta Group",           780_000m,"Finance","Expired",  now.AddDays(-30), "Service Agreement"),
            ("1008","CON-2024-008","Theta Partners",    3_100_000m,"Finance","Active",   now.AddDays(77),  "Service Agreement"),
            ("1009","CON-2024-009","Iota Services",       220_000m,"Marketing","Active", now.AddDays(55),  "Service Agreement"),
            ("1010","CON-2024-010","Kappa Supplies",      610_000m,"Operations","Under Review",now.AddDays(200),"Purchase Order"),
            ("1011","CON-2024-011","Lambda Systems",    2_000_000m,"IT",     "Active",   now.AddDays(25),  "License"),
            ("1012","CON-2024-012","Mu Partners",         890_000m,"Sales",  "Active",   now.AddDays(41),  "Service Agreement"),
            ("1013","CON-2024-013","Nu Corporation",      175_000m,"HR",     "Expired",  now.AddDays(-60), "NDA"),
            ("1014","CON-2024-014","Xi Industries",     1_500_000m,"Finance","Active",   now.AddDays(70),  "Service Agreement"),
            ("1015","CON-2024-015","Omicron Ltd",         330_000m,"Legal",  "Pending",  now.AddDays(180), "NDA"),
        };

        foreach (var (id, num, vendor, value, dept, status, expiry, type) in contractData)
        {
            docs.Add(new DocumentEntry
            {
                EntryId = id,
                Name = $"Contract - {vendor}",
                RepositoryId = "TestEmployee",
                TemplateId = "template-contract",
                TemplateName = "Contract",
                FolderPath = $"/Finance/Contracts/{dept}",
                CreatedDate = now.AddMonths(-6),
                LastModifiedDate = now.AddDays(-7),
                FieldValues = new Dictionary<string, string?>
                {
                    ["Contract Number"]  = num,
                    ["Vendor"]           = vendor,
                    ["Contract Value"]   = value.ToString("F2"),
                    ["Department"]       = dept,
                    ["Expiration Date"]  = expiry.ToString("yyyy-MM-dd"),
                    ["Effective Date"]   = now.AddMonths(-6).ToString("yyyy-MM-dd"),
                    ["Status"]           = status,
                    ["Contract Type"]    = type,
                    ["Contact Name"]     = "Primary Contact"
                }
            });
        }

        // --- Training Requests ---
        var trainingData = new[]
        {
            ("2001","Alice Johnson",   "HR",         "Leadership Development","HR Academy",   now.AddDays(-45), now.AddDays(15),  1200m, "Approved"),
            ("2002","Bob Martinez",    "IT",         "AWS Certification",     "AWS",           now.AddDays(-30), now.AddDays(30),  2500m, "Approved"),
            ("2003","Carol Williams",  "Finance",    "IFRS Update",           "CPA Institute", now.AddDays(-60), now.AddDays(-10), 800m,  "Completed"),
            ("2004","David Chen",      "Operations", "Project Management",    "PMI",           now.AddDays(-20), now.AddDays(45),  1500m, "Approved"),
            ("2005","Eve Thompson",    "Marketing",  "Digital Marketing",     "Google",        now.AddDays(-10), now.AddDays(60),  600m,  "Pending"),
            ("2006","Frank Davis",     "Sales",      "Sales Methodology",     "Salesforce",    now.AddDays(-5),  now.AddDays(90),  900m,  "Approved"),
            ("2007","Grace Wilson",    "Legal",      "Contract Law Update",   "Bar Institute", now.AddDays(-90), now.AddDays(-20), 1800m, "Completed"),
            ("2008","Henry Park",      "IT",         "Azure DevOps",          "Microsoft",     now.AddDays(-15), now.AddDays(20),  1100m, "Pending"),
        };

        foreach (var (id, emp, dept, course, provider, reqDate, trainDate, cost, status) in trainingData)
        {
            docs.Add(new DocumentEntry
            {
                EntryId = id,
                Name = $"Training Request - {emp} - {course}",
                RepositoryId = "TestEmployee",
                TemplateId = "template-training",
                TemplateName = "Training Request",
                FolderPath = $"/HR/Training/{dept}",
                CreatedDate = reqDate,
                LastModifiedDate = reqDate.AddDays(2),
                FieldValues = new Dictionary<string, string?>
                {
                    ["Employee"]          = emp,
                    ["Department"]        = dept,
                    ["Course"]            = course,
                    ["Training Provider"] = provider,
                    ["Request Date"]      = reqDate.ToString("yyyy-MM-dd"),
                    ["Training Date"]     = trainDate.ToString("yyyy-MM-dd"),
                    ["Cost"]              = cost.ToString("F2"),
                    ["Status"]            = status,
                    ["Manager"]           = "Department Head"
                }
            });
        }

        // --- Purchase Requests ---
        var purchaseData = new[]
        {
            ("3001","PR-2024-001","John Smith",   "IT",         "Dell Corp",      4500m,  now.AddDays(-30), now.AddDays(15),  "Approved",   "IT-4500"),
            ("3002","PR-2024-002","Mary Jones",   "Operations", "Office Plus",    1200m,  now.AddDays(-20), now.AddDays(10),  "Ordered",    "OPS-1001"),
            ("3003","PR-2024-003","Tom Lee",      "Finance",    "Bloomberg",     15000m,  now.AddDays(-60), now.AddDays(5),   "Approved",   "FIN-2001"),
            ("3004","PR-2024-004","Sarah Brown",  "HR",         "Training Inc",   3200m,  now.AddDays(-10), now.AddDays(20),  "Submitted",  "HR-3001"),
            ("3005","PR-2024-005","James Wilson", "Marketing",  "Adobe Corp",     8000m,  now.AddDays(-45), now.AddDays(-5),  "Received",   "MKT-5001"),
            ("3006","PR-2024-006","Lisa Anderson","Legal",       "Westlaw",       9500m,  now.AddDays(-5),  now.AddDays(30),  "Draft",      "LEG-6001"),
        };

        foreach (var (id, num, req, dept, vendor, amt, reqDate, reqBy, status, gl) in purchaseData)
        {
            docs.Add(new DocumentEntry
            {
                EntryId = id,
                Name = $"PR - {num} - {vendor}",
                RepositoryId = "TestEmployee",
                TemplateId = "template-purchase",
                TemplateName = "Purchase Request",
                FolderPath = $"/Procurement/{dept}",
                CreatedDate = reqDate,
                LastModifiedDate = reqDate.AddDays(1),
                FieldValues = new Dictionary<string, string?>
                {
                    ["PR Number"]    = num,
                    ["Requestor"]    = req,
                    ["Department"]   = dept,
                    ["Vendor"]       = vendor,
                    ["Amount"]       = amt.ToString("F2"),
                    ["Request Date"] = reqDate.ToString("yyyy-MM-dd"),
                    ["Required By"]  = reqBy.ToString("yyyy-MM-dd"),
                    ["Status"]       = status,
                    ["GL Code"]      = gl
                }
            });
        }

        return docs;
    }

    private static IReadOnlyList<DocumentEntry> BuildWorkflowDocuments()
    {
        var now = DateTimeOffset.UtcNow;
        var docs = new List<DocumentEntry>();

        var data = new[]
        {
            ("5001","CON-WF-001","Tech Vendor A", 500_000m,"IT",      "Active", now.AddDays(60)),
            ("5002","CON-WF-002","Tech Vendor B", 200_000m,"Finance", "Active", now.AddDays(90)),
            ("5003","CON-WF-003","Vendor C",      750_000m,"Operations","Expired",now.AddDays(-10)),
        };

        foreach (var (id, num, vendor, value, dept, status, expiry) in data)
        {
            docs.Add(new DocumentEntry
            {
                EntryId = id,
                Name = $"Contract - {vendor}",
                RepositoryId = "NewLFWorkflow",
                TemplateId = "template-contract",
                TemplateName = "Contract",
                FolderPath = $"/Contracts/{dept}",
                CreatedDate = now.AddMonths(-3),
                LastModifiedDate = now.AddDays(-14),
                FieldValues = new Dictionary<string, string?>
                {
                    ["Contract Number"] = num,
                    ["Vendor"]          = vendor,
                    ["Contract Value"]  = value.ToString("F2"),
                    ["Department"]      = dept,
                    ["Expiration Date"] = expiry.ToString("yyyy-MM-dd"),
                    ["Status"]          = status
                }
            });
        }
        return docs;
    }
}
