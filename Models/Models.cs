// ============================================================
//  MODELS.CS — Las tablas del Gran Libro de la Miel 📖
//  Aquí Owl dibuja el plano de cómo guardar todo
// ============================================================

namespace HundredAcreLogistics.Models;

// 🚦 Los estados posibles (reglas del bosque)
public enum ShipmentStatus
{
    CREADO = 0,
    EN_ALMACEN = 1,
    EN_RUTA = 2,
    ENTREGADO = 3,
    FALLIDO = 4
}

// 👤 Roles del sistema
public enum UserRole
{
    Admin,   // 🐰 Rabbit / 🦉 Owl
    Driver,  // 🐯 Tigger
}

// 📦 El paquete (tarro de miel de Pooh)
public class Shipment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TrackingNumber { get; set; } = GenerateTracking();
    public string Description { get; set; } = string.Empty;
    public double WeightKg { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public string ReceiverPhone { get; set; } = string.Empty;
    public double OriginLat { get; set; }
    public double OriginLng { get; set; }
    public double DestinationLat { get; set; }
    public double DestinationLng { get; set; }
    public string DestinationAddress { get; set; } = string.Empty;
    public ShipmentStatus Status { get; set; } = ShipmentStatus.CREADO;
    public Guid? AssignedDriverId { get; set; }
    public User? AssignedDriver { get; set; }
    public string? ProofPhotoUrl { get; set; }
    public List<ShipmentStatusHistory> StatusHistory { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    private static string GenerateTracking()
        => $"HAW-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";
}

// 📖 Historial de cambios de estado
public class ShipmentStatusHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ShipmentId { get; set; }
    public ShipmentStatus OldStatus { get; set; }
    public ShipmentStatus NewStatus { get; set; }
    public string? Note { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    public Guid ChangedByUserId { get; set; }
}

// 👤 Usuario (Rabbit o Tigger)
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsAvailable { get; set; } = true;
    public double? CurrentLat { get; set; }
    public double? CurrentLng { get; set; }
    public List<Shipment> AssignedShipments { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

// 📍 Ubicación GPS de Tigger
public class DriverLocation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DriverId { get; set; }
    public double Lat { get; set; }
    public double Lng { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
}