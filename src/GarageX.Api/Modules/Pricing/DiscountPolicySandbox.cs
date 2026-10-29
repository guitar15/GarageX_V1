// File role: Development-only approval and effective-date exercise for discount drafts.
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using GarageX.Api.Modules.Service;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.Pricing;

// These records are never read by a billing, POS, quotation or pricing consumer.
public sealed class DiscountSimulationRevision
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid BranchId { get; set; }
    public Guid DraftId { get; set; }
    public int DraftVersion { get; set; }
    public int Revision { get; set; }
    public string PolicyCode { get; set; } = "";
    public string PolicyName { get; set; } = "";
    public string DiscountType { get; set; } = "";
    [JsonNumberHandling(JsonNumberHandling.WriteAsString)] public decimal Value { get; set; }
    public string Currency { get; set; } = "";
    public DateTime EffectiveFromUtc { get; set; }
    public DateTime EffectiveToUtc { get; set; }
    public string Timezone { get; set; } = "Asia/Bangkok";
    public string ChangeReason { get; set; } = "";
    public Guid SelectedApproverId { get; set; }
    public Guid SubmittedBy { get; set; }
    public DateTime SubmittedUtc { get; set; }
    public Guid? ReviewedBy { get; set; }
    public Guid? ApprovedBy { get; set; }
    public Guid? PublishedBy { get; set; }
    public DateTime? PublishedUtc { get; set; }
    public string Status { get; set; } = "InReview";
    public int Version { get; set; } = 1;
}

public sealed class DiscountSimulationEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RevisionId { get; set; }
    public Guid RequestId { get; set; }
    public string RequestHash { get; set; } = "";
    public string Action { get; set; } = "";
    public Guid ActorId { get; set; }
    public DateTime OccurredUtc { get; set; }
}

public sealed class DiscountSimulationSnapshot
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    public Guid BranchId { get; set; }
    public Guid RequestId { get; set; }
    [JsonIgnore] public string RequestHash { get; set; } = "";
    public string TransactionReference { get; set; } = "";
    public Guid RevisionId { get; set; }
    public int Revision { get; set; }
    public string PolicyCode { get; set; } = "";
    public string DiscountType { get; set; } = "";
    [JsonNumberHandling(JsonNumberHandling.WriteAsString)] public decimal Value { get; set; }
    public string Currency { get; set; } = "";
    public DateTime ApplicableUtc { get; set; }
    public DateTime EvaluatedUtc { get; set; }
    public Guid EvaluatedBy { get; set; }
}

public sealed record DiscountSimulationSubmit(Guid RequestId, int DraftVersion, string EffectiveFrom, string EffectiveTo, string ChangeReason, Guid ApproverId);
public sealed record DiscountSimulationAction(Guid RequestId, int Version);
public sealed record DiscountSimulationEvaluate(Guid RequestId, string PolicyCode, string ApplicableAt, string TransactionReference);

public static class DiscountPolicySandbox
{
    public static void Configure(ModelBuilder model)
    {
        var r = model.Entity<DiscountSimulationRevision>(); r.ToTable("PricingDiscountSimulationRevisions"); r.HasKey(x => x.Id);
        r.HasIndex(x => new { x.CompanyId, x.BranchId, x.PolicyCode, x.Revision }).IsUnique();
        r.HasOne<DiscountPolicy>().WithMany().HasForeignKey(x => x.DraftId).OnDelete(DeleteBehavior.Restrict);
        r.Property(x => x.PolicyCode).HasMaxLength(32); r.Property(x => x.PolicyName).HasMaxLength(160);
        r.Property(x => x.DiscountType).HasMaxLength(16); r.Property(x => x.Value).HasPrecision(18, 4);
        r.Property(x => x.Currency).HasMaxLength(3); r.Property(x => x.Timezone).HasMaxLength(40);
        r.Property(x => x.ChangeReason).HasMaxLength(500); r.Property(x => x.Status).HasMaxLength(24);
        r.Property(x => x.Version).IsConcurrencyToken();
        var e = model.Entity<DiscountSimulationEvent>(); e.ToTable("PricingDiscountSimulationEvents"); e.HasKey(x => x.Id);
        e.HasIndex(x => new { x.RevisionId, x.RequestId }).IsUnique();
        e.HasOne<DiscountSimulationRevision>().WithMany().HasForeignKey(x => x.RevisionId).OnDelete(DeleteBehavior.Restrict);
        e.Property(x => x.Action).HasMaxLength(24); e.Property(x => x.RequestHash).HasMaxLength(64);
        var s = model.Entity<DiscountSimulationSnapshot>(); s.ToTable("PricingDiscountSimulationSnapshots"); s.HasKey(x => x.Id);
        s.HasIndex(x => new { x.CompanyId, x.BranchId, x.RequestId }).IsUnique();
        s.HasOne<DiscountSimulationRevision>().WithMany().HasForeignKey(x => x.RevisionId).OnDelete(DeleteBehavior.Restrict);
        s.Property(x => x.RequestHash).HasMaxLength(64); s.Property(x => x.TransactionReference).HasMaxLength(80);
        s.Property(x => x.PolicyCode).HasMaxLength(32); s.Property(x => x.DiscountType).HasMaxLength(16);
        s.Property(x => x.Value).HasPrecision(18, 4); s.Property(x => x.Currency).HasMaxLength(3);
    }

    private static string Hash(object value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value))));
    private static Task<DiscountSimulationRevision?> Find(AppDbContext db, AccessScope scope, Guid id) =>
        db.Set<DiscountSimulationRevision>().SingleOrDefaultAsync(x => x.Id == id && x.CompanyId == scope.User.CompanyId && x.BranchId == scope.BranchId);

    public static void Map(WebApplication app)
    {
        // shortcut: this exercises governance with synthetic values; production needs confirmed owner rules and actual authority evidence.
        if (!app.Environment.IsDevelopment()) return;
        var routes = app.MapGroup("/api/pricing/discount-sandbox").RequireAuthorization();
        routes.MapGet("", async (HttpContext http, AppDbContext db, ScopeService scopes) =>
        {
            var scope = await scopes.Require(http, permission: "discounts.read");
            var revisions = await db.Set<DiscountSimulationRevision>().AsNoTracking().Where(x => x.CompanyId == scope.User.CompanyId && x.BranchId == scope.BranchId)
                .OrderByDescending(x => x.SubmittedUtc).ThenByDescending(x => x.Id).Take(50).ToArrayAsync();
            var snapshots = await db.Set<DiscountSimulationSnapshot>().AsNoTracking().Where(x => x.CompanyId == scope.User.CompanyId && x.BranchId == scope.BranchId)
                .OrderByDescending(x => x.EvaluatedUtc).ThenByDescending(x => x.Id).Take(20).ToArrayAsync();
            return Results.Ok(new { revisions, snapshots, simulationOnly = true });
        });
        routes.MapPost("/{draftId:guid}/submit", async (Guid draftId, DiscountSimulationSubmit input, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions) =>
        {
            await using var tx = await db.Database.BeginTransactionAsync(); await scopes.LockCompany(http);
            var scope = await scopes.Require(http, write: true, permission: "discounts.write");
            var draft = await db.Set<DiscountPolicy>().SingleOrDefaultAsync(x => x.Id == draftId && x.CompanyId == scope.User.CompanyId && x.BranchId == scope.BranchId && !x.Archived);
            if (draft is null) return Results.NotFound();
            if (input.RequestId == Guid.Empty || input.ApproverId == Guid.Empty || input.ApproverId == scope.User.Id || input.ChangeReason is null || string.IsNullOrWhiteSpace(input.ChangeReason) || input.ChangeReason.Length > 500 ||
                !ServiceCatalog.TryTime(input.EffectiveFrom, out var from) || !ServiceCatalog.TryTime(input.EffectiveTo, out var to) || from >= to ||
                from.Offset != TimeSpan.FromHours(7) || to.Offset != TimeSpan.FromHours(7)) return ApiError.Result(400, "VALIDATION_FAILED");
            var hash = Hash(input);
            var prior = await db.Set<DiscountSimulationEvent>().SingleOrDefaultAsync(x => x.RequestId == input.RequestId && x.Action == "Submitted" && db.Set<DiscountSimulationRevision>().Any(r => r.Id == x.RevisionId && r.DraftId == draftId));
            if (prior is not null) return prior.RequestHash == hash ? Results.Ok(await db.Set<DiscountSimulationRevision>().SingleAsync(x => x.Id == prior.RevisionId)) : ApiError.Result(409, "REQUEST_CONFLICT");
            if (draft.Version != input.DraftVersion) return ApiError.Result(409, "VERSION_CONFLICT");
            var approver = await db.Set<AppUser>().SingleOrDefaultAsync(x => x.Id == input.ApproverId && x.CompanyId == scope.User.CompanyId && !x.Disabled && !x.MustChangePassword);
            if (approver is null || !(approver.IsCompanyAdmin || await db.Set<BranchMembership>().AnyAsync(x => x.CompanyId == scope.User.CompanyId && x.BranchId == scope.BranchId && x.UserId == approver.Id))) return ApiError.Result(400, "APPROVER_UNAVAILABLE");
            var number = (await db.Set<DiscountSimulationRevision>().Where(x => x.CompanyId == scope.User.CompanyId && x.BranchId == scope.BranchId && x.PolicyCode == draft.Code).MaxAsync(x => (int?)x.Revision) ?? 0) + 1;
            var revision = new DiscountSimulationRevision { CompanyId = scope.User.CompanyId, BranchId = scope.BranchId, DraftId = draft.Id, DraftVersion = draft.Version,
                Revision = number, PolicyCode = draft.Code, PolicyName = draft.Name, DiscountType = draft.DiscountType, Value = draft.Value, Currency = draft.Currency,
                EffectiveFromUtc = from.UtcDateTime, EffectiveToUtc = to.UtcDateTime, ChangeReason = input.ChangeReason.Trim(), SelectedApproverId = input.ApproverId,
                SubmittedBy = scope.User.Id, SubmittedUtc = sessions.Now };
            db.Add(revision); db.Add(new DiscountSimulationEvent { RevisionId = revision.Id, RequestId = input.RequestId, RequestHash = hash, Action = "Submitted", ActorId = scope.User.Id, OccurredUtc = sessions.Now });
            sessions.Audit(scope.User, "DiscountSandbox.Submitted", revision.Id.ToString(), scope.BranchId, JsonSerializer.Serialize(new { revision.PolicyCode, revision.Revision, revision.DraftVersion }));
            await db.SaveChangesAsync(); await tx.CommitAsync(); return Results.Ok(revision);
        });
        routes.MapPost("/{id:guid}/{action:regex(^(review|approve|publish)$)}", async (Guid id, string action, DiscountSimulationAction input, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions) =>
        {
            await using var tx = await db.Database.BeginTransactionAsync(); await scopes.LockCompany(http);
            var scope = await scopes.Require(http, write: true, permission: "approvals.write");
            var revision = await Find(db, scope, id); if (revision is null) return Results.NotFound();
            if (input.RequestId == Guid.Empty) return ApiError.Result(400, "VALIDATION_FAILED");
            var previous = await db.Set<DiscountSimulationEvent>().SingleOrDefaultAsync(x => x.RevisionId == id && x.RequestId == input.RequestId);
            if (previous is not null) return previous.Action == action && previous.RequestHash == Hash(input) ? Results.Ok(revision) : ApiError.Result(409, "REQUEST_CONFLICT");
            if (revision.Version != input.Version) return ApiError.Result(409, "VERSION_CONFLICT");
            if (revision.SubmittedBy == scope.User.Id && (action is "review" or "approve")) return ApiError.Result(403, "SELF_APPROVAL_DENIED");
            if (action == "review" && revision.Status == "InReview") { revision.Status = "PendingApproval"; revision.ReviewedBy = scope.User.Id; }
            else if (action == "approve" && revision.Status == "PendingApproval" && revision.SelectedApproverId == scope.User.Id) { revision.Status = "Approved"; revision.ApprovedBy = scope.User.Id; }
            else if (action == "publish" && revision.Status == "Approved" && revision.ApprovedBy != scope.User.Id)
            {
                if (!scope.User.IsCompanyAdmin) return ApiError.Result(403, "PUBLISHER_REQUIRED");
                if (revision.EffectiveFromUtc < sessions.Now) return ApiError.Result(409, "BACKDATED_PUBLICATION_BLOCKED");
                var overlap = await db.Set<DiscountSimulationRevision>().AnyAsync(x => x.CompanyId == revision.CompanyId && x.BranchId == revision.BranchId && x.PolicyCode == revision.PolicyCode && x.Status == "Published" && x.EffectiveFromUtc < revision.EffectiveToUtc && revision.EffectiveFromUtc < x.EffectiveToUtc);
                if (overlap) return ApiError.Result(409, "POLICY_PERIOD_OVERLAP");
                revision.Status = "Published"; revision.PublishedBy = scope.User.Id; revision.PublishedUtc = sessions.Now;
            }
            else return ApiError.Result(409, "POLICY_ACTION_BLOCKED");
            revision.Version++;
            db.Add(new DiscountSimulationEvent { RevisionId = id, RequestId = input.RequestId, RequestHash = Hash(input), Action = action, ActorId = scope.User.Id, OccurredUtc = sessions.Now });
            sessions.Audit(scope.User, "DiscountSandbox." + action, id.ToString(), scope.BranchId, JsonSerializer.Serialize(new { revision.Status, revision.Version }));
            await db.SaveChangesAsync(); await tx.CommitAsync(); return Results.Ok(revision);
        });
        routes.MapPost("/evaluate", async (DiscountSimulationEvaluate input, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions) =>
        {
            await using var tx = await db.Database.BeginTransactionAsync(); await scopes.LockCompany(http);
            var scope = await scopes.Require(http, write: true, permission: "discounts.write");
            if (input.RequestId == Guid.Empty || input.PolicyCode is null || input.PolicyCode.Length is < 1 or > 32 || input.TransactionReference is null || input.TransactionReference.Length is < 1 or > 80 ||
                !ServiceCatalog.TryTime(input.ApplicableAt, out var at)) return ApiError.Result(400, "VALIDATION_FAILED");
            if (at.UtcDateTime > sessions.Now) return ApiError.Result(409, "POLICY_NOT_EFFECTIVE");
            var hash = Hash(input);
            var existing = await db.Set<DiscountSimulationSnapshot>().SingleOrDefaultAsync(x => x.CompanyId == scope.User.CompanyId && x.BranchId == scope.BranchId && x.RequestId == input.RequestId);
            if (existing is not null) return existing.RequestHash == hash ? Results.Ok(existing) : ApiError.Result(409, "REQUEST_CONFLICT");
            var matches = await db.Set<DiscountSimulationRevision>().Where(x => x.CompanyId == scope.User.CompanyId && x.BranchId == scope.BranchId && x.PolicyCode == input.PolicyCode && x.Status == "Published" && x.PublishedUtc <= sessions.Now && x.EffectiveFromUtc <= at.UtcDateTime && at.UtcDateTime < x.EffectiveToUtc).Take(2).ToArrayAsync();
            if (matches.Length != 1) return ApiError.Result(409, matches.Length == 0 ? "POLICY_NOT_EFFECTIVE" : "POLICY_AMBIGUOUS");
            var revision = matches[0];
            var snapshot = new DiscountSimulationSnapshot { CompanyId = scope.User.CompanyId, BranchId = scope.BranchId, RequestId = input.RequestId,
                RequestHash = hash, TransactionReference = input.TransactionReference.Trim(), RevisionId = revision.Id, Revision = revision.Revision,
                PolicyCode = revision.PolicyCode, DiscountType = revision.DiscountType, Value = revision.Value, Currency = revision.Currency,
                ApplicableUtc = at.UtcDateTime, EvaluatedUtc = sessions.Now, EvaluatedBy = scope.User.Id };
            db.Add(snapshot); sessions.Audit(scope.User, "DiscountSandbox.Snapshot", snapshot.Id.ToString(), scope.BranchId,
                JsonSerializer.Serialize(new { snapshot.RevisionId, snapshot.TransactionReference }));
            await db.SaveChangesAsync(); await tx.CommitAsync(); return Results.Ok(snapshot);
        });
    }
}
