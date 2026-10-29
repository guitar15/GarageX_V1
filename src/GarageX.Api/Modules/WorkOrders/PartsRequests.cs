// File role: Append-only parts requests for received work orders; stock changes belong to Inventory.
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using GarageX.Api.Modules.Auth;
using GarageX.Api.Modules.Company;
using GarageX.Api.Modules.Inventory;
using Microsoft.EntityFrameworkCore;

namespace GarageX.Api.Modules.WorkOrders;

public sealed class WorkOrderPartsRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrderId { get; set; }
    public Guid ItemId { get; set; }
    public Guid RequestId { get; set; }
    [JsonIgnore] public string RequestHash { get; set; } = "";
    public string ItemCode { get; set; } = "";
    public string ItemName { get; set; } = "";
    public string UnitCode { get; set; } = "";
    [JsonNumberHandling(JsonNumberHandling.WriteAsString)] public decimal Quantity { get; set; }
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "Requested";
    public Guid RequestedBy { get; set; }
    public string RequesterName { get; set; } = "";
    public DateTime RequestedUtc { get; set; }
}

public sealed record PartsRequestInput(Guid RequestId, int Version, Guid ItemId,
    [property: JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal Quantity, string Reason);

public static class PartsRequests
{
    public static void Configure(ModelBuilder model)
    {
        var e = model.Entity<WorkOrderPartsRequest>();
        e.ToTable("WorkOrderPartsRequests"); e.HasKey(x => x.Id);
        e.HasIndex(x => new { x.OrderId, x.RequestId }).IsUnique();
        e.HasOne<RepairOrder>().WithMany().HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Restrict);
        e.HasOne<Item>().WithMany().HasForeignKey(x => x.ItemId).OnDelete(DeleteBehavior.Restrict);
        e.Property(x => x.RequestHash).HasMaxLength(64);
        e.Property(x => x.ItemCode).HasMaxLength(32); e.Property(x => x.ItemName).HasMaxLength(160);
        e.Property(x => x.UnitCode).HasMaxLength(32); e.Property(x => x.Quantity).HasPrecision(18, 4);
        e.Property(x => x.Reason).HasMaxLength(500); e.Property(x => x.Status).HasMaxLength(24);
        e.Property(x => x.RequesterName).HasMaxLength(160);
    }

    public static void Map(WebApplication app)
    {
        var routes = app.MapGroup("/api/workorders/{id:guid}/parts-requests").RequireAuthorization();
        routes.MapGet("", async (Guid id, HttpContext http, AppDbContext db, ScopeService scopes) =>
        {
            var scope = await scopes.Require(http, permission: "workorders.read");
            if (!await db.Set<RepairOrder>().AnyAsync(x => x.Id == id && x.CompanyId == scope.User.CompanyId && x.BranchId == scope.BranchId)) return Results.NotFound();
            var items = await db.Set<WorkOrderPartsRequest>().AsNoTracking().Where(x => x.OrderId == id)
                .OrderByDescending(x => x.RequestedUtc).ThenByDescending(x => x.Id).Take(50).ToArrayAsync();
            return Results.Ok(new { items });
        });
        routes.MapPost("", async (Guid id, PartsRequestInput input, HttpContext http, AppDbContext db, ScopeService scopes, SessionService sessions) =>
        {
            await using var tx = await db.Database.BeginTransactionAsync(); await scopes.LockCompany(http);
            var scope = await scopes.Require(http, permission: "workorders.write");
            var order = await db.Set<RepairOrder>().SingleOrDefaultAsync(x => x.Id == id && x.CompanyId == scope.User.CompanyId && x.BranchId == scope.BranchId);
            if (order is null) return Results.NotFound();
            if (input.RequestId == Guid.Empty || input.ItemId == Guid.Empty || input.Reason is null || string.IsNullOrWhiteSpace(input.Reason) || input.Reason.Length > 500 || input.Quantity <= 0 || input.Quantity > 99999999999999.9999m)
                return ApiError.Result(400, "VALIDATION_FAILED");
            var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(input))));
            var replay = await db.Set<WorkOrderPartsRequest>().SingleOrDefaultAsync(x => x.OrderId == id && x.RequestId == input.RequestId);
            if (replay is not null) return replay.RequestHash == hash ? Results.Ok(replay) : ApiError.Result(409, "REQUEST_CONFLICT");
            if (await db.Set<Execution.WorkExecution>().AnyAsync(x => x.OrderId == id && (x.State == "Delivered" || x.State == "Closed" || x.State == "Cancelled")) || order.Status != "Received" || order.Version != input.Version) return ApiError.Result(409, "WORKORDER_LOCKED");
            var item = await db.Set<Item>().SingleOrDefaultAsync(x => x.Id == input.ItemId && x.CompanyId == scope.User.CompanyId && !x.Archived);
            if (item is null || item.TrackingMode != "None" || decimal.Round(input.Quantity, item.QuantityScale) != input.Quantity)
                return ApiError.Result(400, "PARTS_REQUEST_ITEM_INVALID");
            var unit = await db.Set<UnitOfMeasure>().SingleAsync(x => x.Id == item.BaseUnitId && x.CompanyId == scope.User.CompanyId);
            var request = new WorkOrderPartsRequest { OrderId = id, ItemId = item.Id, RequestId = input.RequestId,
                RequestHash = hash, ItemCode = item.Code, ItemName = item.Name, UnitCode = unit.Code,
                Quantity = input.Quantity, Reason = input.Reason.Trim(), RequestedBy = scope.User.Id,
                RequesterName = scope.User.DisplayName, RequestedUtc = sessions.Now };
            db.Add(request); order.Version++;
            db.Add(new RepairEvent { OrderId = id, Version = order.Version, Action = "PartsRequested",
                ActorId = scope.User.Id, ActorName = scope.User.DisplayName, OccurredUtc = sessions.Now });
            sessions.Audit(scope.User, "WorkOrder.PartsRequested", request.Id.ToString(), scope.BranchId,
                JsonSerializer.Serialize(new { orderId = id, itemId = item.Id, request.Quantity }));
            await db.SaveChangesAsync(); await tx.CommitAsync(); return Results.Ok(request);
        });
    }
}

