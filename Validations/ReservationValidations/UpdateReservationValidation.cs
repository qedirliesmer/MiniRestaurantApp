using FluentValidation;
using MiniRestaurantApp.Context;
using MiniRestaurantApp.DTOs.ReservationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniRestaurantApp.Validations.ReservationValidations;

public class UpdateReservationValidation:AbstractValidator<UpdateReservationRequest>
{

    public UpdateReservationValidation()
    {

        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("A valid Reservation ID is required for update.");

        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .WithMessage("Customer name cannot be empty.");

        RuleFor(x => x.GuestCount)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Guest count must be at least 1 person.");

        RuleFor(x => x.ReservationDate)
            .GreaterThanOrEqualTo(DateTime.Now)
            .WithMessage("Reservation date cannot be in the past.");

        RuleFor(x => x.DiningTableId)
            .GreaterThan(0)
            .WithMessage("A valid Dining Table must be selected.");
    }
}
