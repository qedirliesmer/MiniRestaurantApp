using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniRestaurantApp.DTOs.ReservationDTOs;

public class CreateReservationRequest
{
    public string CustomerName { get; set; } = null!;
    public int GuestCount { get; set; }
    public DateTime ReservationDate { get; set; }
    public int RestaurantId { get; set; }   
    public int DiningTableId { get; set; }  
}
