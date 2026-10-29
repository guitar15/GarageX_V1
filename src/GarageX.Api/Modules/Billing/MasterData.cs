// File role: Billing reference drafts, not invoice or payment posting.
using System.Text.Json.Serialization;
using GarageX.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
namespace GarageX.Api.Modules.Billing;

public sealed class PaymentChannel : DraftRecord
{
    public string ChannelType { get; set; } = "";
    public string Verification { get; set; } = "";
    public string ProviderReference { get; set; } = "";
}
public sealed record PaymentChannelInput(string Code, string Name, int Version, string ChannelType, string Verification, string ProviderReference) : IDraftInput;

public static class BillingMasterData
{
    /// <summary>Configure this owner's EF Core table, relationships, constraints and indexes.</summary>
    public static void Configure(ModelBuilder model)
    {
        model.ConfigureDraft<PaymentChannel>("BillingPaymentChannelDrafts", true);
        model.Entity<PaymentChannel>().Property(x=>x.ChannelType).HasMaxLength(32);
        model.Entity<PaymentChannel>().Property(x=>x.Verification).HasMaxLength(32);
        model.Entity<PaymentChannel>().Property(x=>x.ProviderReference).HasMaxLength(160);
    }
    /// <summary>Register this module's scoped API routes and their validation/permission handlers.</summary>
    public static void Map(WebApplication app)
    {
        app.MapDraftEndpoints<PaymentChannel,PaymentChannelInput>("/api/billing/masters/paymentChannels",true,
            i=> (i.ChannelType is "Cash" or "Transfer" or "Card") && (i.Verification is "ManualReview" or "ProviderVerification") && (i.ProviderReference is not null && i.ProviderReference.Length <= 160),
            (e,i)=>{e.ChannelType=i.ChannelType.Trim();e.Verification=i.Verification.Trim();e.ProviderReference=i.ProviderReference.Trim();},
            validateReferences:null,
            validateChange:null,
            canArchive:null, immutableCode:true,redactAudit:false,permission:"paymentChannels");
    }
}
