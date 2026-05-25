// ShipmentStateMachine.cs — Las reglas del bosque
// Owl decide qué puede pasar y qué no
namespace HundredAcreLogistics.Services;
using HundredAcreLogistics.Models;

public static class ShipmentStateMachine
{
    private static readonly Dictionary<ShipmentStatus, List<ShipmentStatus>> _allowed = new()
    {
        [ShipmentStatus.CREADO]     = new() { ShipmentStatus.EN_ALMACEN },
        [ShipmentStatus.EN_ALMACEN] = new() { ShipmentStatus.EN_RUTA },
        [ShipmentStatus.EN_RUTA]    = new() { ShipmentStatus.ENTREGADO, ShipmentStatus.FALLIDO },
        [ShipmentStatus.ENTREGADO]  = new(),
        [ShipmentStatus.FALLIDO]    = new()
    };

    public static void Transition(Shipment shipment, ShipmentStatus newStatus, Guid userId, string? note = null)
    {
        if (!_allowed[shipment.Status].Contains(newStatus))
            throw new InvalidOperationException(
                $"Owl dice NO: no se puede pasar de {shipment.Status} a {newStatus}");

        shipment.StatusHistory.Add(new ShipmentStatusHistory
        {
            ShipmentId      = shipment.Id,
            OldStatus       = shipment.Status,
            NewStatus       = newStatus,
            Note            = note,
            ChangedByUserId = userId
        });

        shipment.Status    = newStatus;
        shipment.UpdatedAt = DateTime.UtcNow;
    }
}