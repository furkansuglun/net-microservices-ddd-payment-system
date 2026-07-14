using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationService.Domain.Enums;

public enum NotificationStatus
{
    Pending,
    Sent,
    Failed
}

public enum NotificationType
{
    PaymentCompleted,
    PaymentFailed,
    PaymentInitiated
}
