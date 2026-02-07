using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;
using ProductCategoryApi.Application.DTOs;

namespace ProductCategoryApi.Application.Validators
{
    public class ProductValidator : AbstractValidator<ProductDto>
    {
        public ProductValidator()
        {
            RuleFor(item => item.Name)
                .NotEmpty().WithMessage("Product name is repuired")
                .MaximumLength(100).WithMessage("Product name must not exced 100");

            RuleFor(item => item.Price)
                .GreaterThan(0).WithMessage("Price must be greater than zero");

            RuleFor(item => item.CategoriIds)
                .NotNull().WithMessage("Categories are required")
                .Must(c => c.Count >= 2 && c.Count <=3)
                .WithMessage("At last one category must be specified");
            
        }
    }
}
