using DonationHub.Domain.Common.Results;
using DonationHub.Domain.ProcessedStripeEvents.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Domain.ProcessedStripeEvents
{
    public class ProcessedStripeEvent
    {
        public string EventId { get; private set; } = string.Empty;
        public string Type { get; private set; } = string.Empty;
        public DateTime ProcessedAt { get; private set; }
        private ProcessedStripeEvent() { }
        private ProcessedStripeEvent(string eventId, string type, DateTime processedAt)
        {
            EventId = eventId;
            Type = type;
            ProcessedAt = processedAt;
        }
        public static Result<ProcessedStripeEvent> Create(string eventId, string type, DateTime processedAt)
        {
            if (string.IsNullOrWhiteSpace(eventId))
                return Result<ProcessedStripeEvent>.Failure(ProcessedStripeEventErrors.EventIdRequired);
            if (string.IsNullOrWhiteSpace(type))
                return Result<ProcessedStripeEvent>.Failure(ProcessedStripeEventErrors.TypeRequired);
            var processedStripeEvent = new ProcessedStripeEvent(eventId.Trim(), type.Trim(), processedAt);
            return Result<ProcessedStripeEvent>.Success(processedStripeEvent);
        }
    }
}
