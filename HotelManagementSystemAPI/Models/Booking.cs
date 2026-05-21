using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystemAPI.Models;

public partial class Booking
{
    [Key]
    public int BookingId { get; set; }

    public int CustomerId { get; set; }

    public int RoomId { get; set; }

    [Column("IDProofType")]
    [StringLength(50)]
    [Unicode(false)]
    public string? IdproofType { get; set; }

    [Column("IDProofTypeNo")]
    [StringLength(50)]
    [Unicode(false)]
    public string? IdproofTypeNo { get; set; }

    [Column("IDProofURL")]
    [StringLength(200)]
    [Unicode(false)]
    public string? IdproofUrl { get; set; }

    public DateOnly? CheckInDate { get; set; }

    public DateOnly? CheckOutDate { get; set; }

    public int? NumberOfGuests { get; set; }

    public int? NumberOfChildrens { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? TotalAmount { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? DiscountAmount { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? BookingStatus { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("Bookings")]
    [JsonIgnore]
    public virtual Customer? Customer { get; set; } = null!;

    [InverseProperty("Booking")]
    [JsonIgnore]
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    [ForeignKey("RoomId")]
    [InverseProperty("Bookings")]
    [JsonIgnore]
    public virtual Room? Room { get; set; } = null!;
}
