using FluentValidation;
using MiniRestaurantApp.Context;
using MiniRestaurantApp.DTOs.RestaurantDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniRestaurantApp.Validations.RestaurantValidations;

public class CreateRestaurantValidation:AbstractValidator<CreateRestaurantRequest>
{
    public CreateRestaurantValidation()
    {
        RuleFor(r => r.Name)
            .NotEmpty()
            .WithMessage("Restaurant name cannot be empty")
            .MaximumLength(100)
            .WithMessage("Restaurant name cannot exceed 100 characters!");
    }
}
