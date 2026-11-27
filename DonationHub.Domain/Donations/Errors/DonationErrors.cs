using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Domain.Donations.Errors
{
    public static class DonationErrors
    {
        public static readonly Error CampaignIdRequired =
            new("Donation.CampaignIdRequired","Campaign ID cannot be empty.",ErrorType.Validation);

        public static readonly Error DonorUserIdRequired =
            new("Donation.DonorUserIdRequired","Donor user ID cannot be empty.",ErrorType.Validation);

        public static readonly Error AmountRequired =
            new("Donation.AmountRequired","Donation amount is required.",ErrorType.Validation);

        public static readonly Error AmountOutOfRange =
            new("Donation.AmountOutOfRange","Donation amount must be greater than zero.",ErrorType.UnprocessableEntity);

        public static readonly Error InvalidState =
            new("Donation.InvalidState","Donation cannot perform this operation in its current state.",ErrorType.Conflict);

        public static readonly Error FailureReasonRequired =
            new("Donation.FailureReasonRequired","Failure reason is required.",ErrorType.Validation);

        public static readonly Error ReceiptRequiresSucceededDonation =
            new("Donation.ReceiptRequiresSucceededDonation","A receipt can only be assigned to a succeeded donation.",ErrorType.Conflict);

        public static readonly Error ReceiptAlreadyAssigned =
            new("Donation.ReceiptAlreadyAssigned","A receipt has already been assigned to this donation.",ErrorType.Conflict);

        public static readonly Error ReceiptNumberRequired =
            new("Donation.ReceiptNumberRequired","Receipt number is required.",ErrorType.Validation);

        public static readonly Error ReceiptFileNameRequired =
            new("Donation.ReceiptFileNameRequired","Receipt file name is required.",ErrorType.Validation);
    }
}
