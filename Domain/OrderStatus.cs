namespace SystemLogin.Domain;

/// <summary>
/// Keeps track of what the robot should do with an order.
/// </summary>
public enum OrderStatus
{
    Pending = 0,
    Processing = 1,
    Completed = 2
}
