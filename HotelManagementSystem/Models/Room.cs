using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementSystem.Models;

[Index("RoomNumber", Name = "UQ__Rooms__AE10E07A04B49F5E", IsUnique = true)]
public partial class Room
{
    [Key]
    public int RoomId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string RoomNumber { get; set; } = null!;

    [Column("RoomTypeID")]
    public int RoomTypeId { get; set; }

    public int? Capacity { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? PricePerNight { get; set; }

    public bool? IsAvaliable { get; set; }

    [InverseProperty("Room")]
    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    [ForeignKey("RoomTypeId")]
    [InverseProperty("Rooms")]
    public virtual RoomType RoomType { get; set; } = null!;
}
