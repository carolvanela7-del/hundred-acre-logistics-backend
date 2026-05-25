// ShipmentsController.cs — Owl recibe todas las órdenes
using HundredAcreLogistics.Data;
using HundredAcreLogistics.Models;
using HundredAcreLogistics.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HundredAcreLogistics.Controllers;

[ApiController]
[Route("api/shipments")]
public class ShipmentsController : ControllerBase
{
    private readonly HundredAcreDbContext _db;
    public ShipmentsController(HundredAcreDbContext db) => _db = db;

    [HttpGet("track/{trackingNumber}")]
    [AllowAnonymous]
    public async Task<IActionResult> Track(string trackingNumber)
    {
        var s = await _db.Shipments
            .Include(x => x.StatusHistory)
            .Include(x => x.AssignedDriver)
            .FirstOrDefaultAsync(x => x.TrackingNumber == trackingNumber);

        if (s == null) return NotFound("Paquete no encontrado en el bosque");

        return Ok(new {
            s.TrackingNumber,
            s.Description,
            s.Status,
            s.DestinationAddress,
            s.DestinationLat,
            s.DestinationLng,
            s.OriginLat,
            s.OriginLng,
            Driver = s.AssignedDriver == null ? null : new { Initial = s.AssignedDriver.Name[0] + "***" },
            History = s.StatusHistory.OrderBy(h => h.ChangedAt)
        });
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Shipments.Include(x => x.AssignedDriver).ToListAsync());

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateShipmentDto dto)
    {
        var shipment = new Shipment {
            Description        = dto.Description,
            WeightKg           = dto.WeightKg,
            SenderName         = dto.SenderName,
            ReceiverName       = dto.ReceiverName,
            ReceiverPhone      = dto.ReceiverPhone,
            DestinationAddress = dto.DestinationAddress,
            OriginLat          = 13.6929,
            OriginLng          = -89.2182,
            DestinationLat     = dto.DestinationLat,
            DestinationLng     = dto.DestinationLng
        };
        _db.Shipments.Add(shipment);
        await _db.SaveChangesAsync();
        return Ok(shipment);
    }

    [HttpPatch("{id}/assign/{driverId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Assign(Guid id, Guid driverId)
    {
        var shipment = await _db.Shipments.FindAsync(id);
        if (shipment == null) return NotFound();
        shipment.AssignedDriverId = driverId;
        await _db.SaveChangesAsync();
        return Ok(shipment);
    }

    [HttpPatch("{id}/status")]
    [Authorize]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusDto dto)
    {
        var shipment = await _db.Shipments
            .Include(x => x.StatusHistory)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (shipment == null) return NotFound();

        var userId = Guid.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? Guid.Empty.ToString());

        // ← CAMBIO: ahora acepta texto "EN_ALMACEN" en vez de número
        if (!Enum.TryParse<ShipmentStatus>(dto.NewStatus, out var newStatus))
            return BadRequest("Estado no válido");

        try {
            ShipmentStateMachine.Transition(shipment, newStatus, userId, dto.Note);
            await _db.SaveChangesAsync();
            return Ok(shipment);
        }
        catch (InvalidOperationException ex) {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("my-deliveries")]
    [Authorize(Roles = "Driver")]
    public async Task<IActionResult> MyDeliveries()
    {
        var driverId = Guid.Parse(
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? Guid.Empty.ToString());

        return Ok(await _db.Shipments
            .Where(s => s.AssignedDriverId == driverId &&
                        s.Status != ShipmentStatus.ENTREGADO &&
                        s.Status != ShipmentStatus.FALLIDO)
            .ToListAsync());
    }

    [HttpGet("/api/drivers/available")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAvailableDrivers()
    {
        var drivers = await _db.Users
            .Where(u => u.Role == UserRole.Driver && u.IsAvailable)
            .Select(u => new { u.Id, u.Name, u.Email })
            .ToListAsync();

        return Ok(drivers);
    }
}

public record CreateShipmentDto(string Description, double WeightKg, string SenderName,
    string ReceiverName, string ReceiverPhone, string DestinationAddress,
    double DestinationLat, double DestinationLng);

// ← CAMBIO: NewStatus ahora es string en vez de ShipmentStatus
public record UpdateStatusDto(string NewStatus, string? Note);