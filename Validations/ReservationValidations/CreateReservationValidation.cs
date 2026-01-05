using FluentValidation;
using MiniRestaurantApp.Context;
using MiniRestaurantApp.DTOs.ReservationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniRestaurantApp.Validations.ReservationValidations;

public class CreateReservationValidation:AbstractValidator<CreateReservationRequest>
{
    public CreateReservationValidation()
    {
        RuleFor(rs => rs.CustomerName)
            .NotEmpty()
            .WithMessage("The name cannot be empty");

        RuleFor(rs => rs.GuestCount)
            .GreaterThanOrEqualTo(1)
            .WithMessage("The number of guests must be at least 1 person!");

        RuleFor(rs=>rs.ReservationDate)
            .GreaterThanOrEqualTo(DateTime.Now)
            .WithMessage("The reservation date cannot be before the present or a future date!");
    }
}
