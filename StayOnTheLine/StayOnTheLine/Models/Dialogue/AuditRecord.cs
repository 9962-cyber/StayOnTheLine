namespace StayOnTheLine.Models.Dialogue
{
    public sealed record AuditRecord(string When, string RecordId, string Location, string Change, string Operator, bool MatchesPlayer);
}
