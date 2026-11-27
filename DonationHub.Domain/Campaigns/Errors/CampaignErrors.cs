using DonationHub.Domain.Common.Errors;
using DonationHub.Domain.Common.Errors.Enums;

namespace DonationHub.Domain.Campaigns.Errors
{
    public static class CampaignErrors
    {
        public static readonly Error TitleArRequired =
            new("Campaign.TitleArRequired","Arabic campaign title is required.",ErrorType.Validation);

        public static readonly Error TitleEnRequired =
            new("Campaign.TitleEnRequired","English campaign title is required.",ErrorType.Validation);

        public static readonly Error DescriptionArRequired =
            new("Campaign.DescriptionArRequired","Arabic campaign description is required.",ErrorType.Validation);

        public static readonly Error DescriptionEnRequired =
            new("Campaign.DescriptionEnRequired","English campaign description is required.",ErrorType.Validation);

        public static readonly Error GoalAmountInvalid =
            new("Campaign.GoalAmountInvalid","Campaign goal amount must be greater than zero.",ErrorType.UnprocessableEntity);

        public static readonly Error EndDateInPast =
            new("Campaign.EndDateInPast","Campaign end date must be in the future.",ErrorType.UnprocessableEntity);

        public static readonly Error CategoryIdInvalid =
            new("Campaign.CategoryIdInvalid","Category ID cannot be empty.",ErrorType.Validation);

        public static readonly Error CreatedByUserIdInvalid =
            new("Campaign.CreatedByUserIdInvalid","Creator user ID cannot be empty.",ErrorType.Validation);

        public static readonly Error NotActive =
            new("Campaign.NotActive","Only active campaigns can perform this operation.",ErrorType.Conflict);

        public static readonly Error GoalBelowRaised =
            new("Campaign.GoalBelowRaised","Campaign goal cannot be less than the raised amount.",ErrorType.UnprocessableEntity);

        public static readonly Error CannotExpireCompletedCampaign =
            new("Campaign.CannotExpireCompletedCampaign","Completed campaign cannot be expired.",ErrorType.Conflict);

        public static readonly Error CannotExpireBeforeEndDate =
            new("Campaign.CannotExpireBeforeEndDate","Campaign cannot expire before its end date.",ErrorType.Conflict);

        public static readonly Error DonationNotSucceeded =
            new("Campaign.DonationNotSucceeded","Only succeeded donations can be added to the campaign.",ErrorType.Conflict);

        public static readonly Error DonationCampaignMismatch =
            new("Campaign.DonationCampaignMismatch","Donation does not belong to this campaign.",ErrorType.Conflict);

        public static readonly Error DonationCurrencyMismatch =
            new("Campaign.DonationCurrencyMismatch","Donation currency must match campaign currency.",ErrorType.Conflict);

        public static readonly Error AlreadyEnded =
            new("Campaign.AlreadyEnded","Campaign has already ended.",ErrorType.Conflict);

        public static readonly Error BannerFileNameRequired =
            new("Campaign.BannerFileNameRequired","Banner file name is required.",ErrorType.Validation);
      
        public static readonly Error GoalAmountRequired =
            new("Campaign.GoalAmountRequired","Campaign goal amount is required.",ErrorType.Validation);

        public static readonly Error GoalCurrencyMismatch =
            new("Campaign.GoalCurrencyMismatch", "Goal amount currency must match the current campaign currency.",ErrorType.UnprocessableEntity);

        public static readonly Error DonationRequired =
            new("Campaign.DonationRequired","Donation is required.",ErrorType.Validation);
    }
}
