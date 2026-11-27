namespace DonationHub.Domain.Common
{
    public interface ISoftDeletable
    {
        bool IsDeleted { get; }
        DateTime? DeletedAt { get; }

        void Delete(DateTime deletedAt);

        void UndoDelete();
    }
}
