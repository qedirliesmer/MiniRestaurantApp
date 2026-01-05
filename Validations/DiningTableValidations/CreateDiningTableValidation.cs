using FluentValidation;
using MiniRestaurantApp.Context;
using MiniRestaurantApp.DTOs.DiningTableDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniRestaurantApp.Validations.DiningTableValidations;

public class CreateDiningTableValidation:AbstractValidator<CreateDiningTableRequest>
{

    public CreateDiningTableValidation()
    {
        RuleFor(dt => dt.Capacity)
            .GreaterThanOrEqualTo(1)
            .WithMessage("The table must have a minimum capacity of 1 person!");
    }
}
