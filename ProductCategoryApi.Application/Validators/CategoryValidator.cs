using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;
using ProductCategoryApi.Application.DTOs;

namespace ProductCategoryApi.Application.Validators
{
    public class CategoryValidator : AbstractValidator<CategoryDto>
    {
        public CategoryValidator()
        {
            RuleFor(item => item.Name)
                .NotEmpty().WithMessage("Category name is required!")
                .MaximumLength(50).WithMessage("Category name must not exceed 50 characters");
           
                


        }
    }
}
