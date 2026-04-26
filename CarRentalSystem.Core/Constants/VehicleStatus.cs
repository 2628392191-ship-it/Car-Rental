namespace CarRentalSystem.Core.Constants;

public static class BusVehicleStatus
{
    public const int Available = 0;
    public const int Rented = 1;
    public const int Maintenance = 2;
    public const int Scrapped = 3;
}

public static class BusOrderStatus
{
    public const int PendingPickup = 0;
    public const int InProgress = 1;
    public const int Completed = 2;
    public const int Cancelled = 3;
}

public static class COrderStatus
{
    public const int PendingPayment = 0;
    public const int Paid = 1;
    public const int InProgress = 2;
    public const int PendingReview = 3;
    public const int Completed = 4;
    public const int Cancelled = 5;
    public const int Refunded = 6;
}

public static class CustomerStatus
{
    public const int Normal = 1;
    public const int Blacklist = 2;
}

public static class AdminRole
{
    public const string Admin = "ADMIN";
    public const string Manager = "MANAGER";
    public const string Staff = "STAFF";
}

public static class MaintenanceType
{
    public const int Routine = 1;
    public const int Repair = 2;
    public const int Accident = 3;
}

public static class VerificationStatus
{
    public const int Pending = 0;
    public const int Approved = 1;
    public const int Rejected = 2;
}

public static class CouponType
{
    public const int Cash = 1;
    public const int Discount = 2;
    public const int Newbie = 3;
}
