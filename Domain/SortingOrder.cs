using System.Collections.Generic;

namespace SystemLogin.Domain;

/// <summary>
/// Represents an order that should be executed by the robot.
/// </summary>
/// <param name="OrderId">Primary key from database for logging/status updates.</param>
/// <param name="CustomerName">The customer receiving the shipment.</param>
/// <param name="Items">Products and required quantities.</param>
public sealed record SortingOrder(
    int OrderId,
    string CustomerName,
    IReadOnlyList<SortingOrderItem> Items
);

/// <summary>
/// Order line describing how many bricks of one product are required.
/// </summary>
/// <param name="ProductId">Product id referenced by the order.</param>
/// <param name="ProductName">Name shown to the user/log.</param>
/// <param name="Color">Color that the camera/vision system should detect.</param>
/// <param name="Quantity">Quantity that needs to be sorted to the order bin.</param>
public sealed record SortingOrderItem(
    int ProductId,
    string ProductName,
    BlockColor Color,
    int Quantity
);
