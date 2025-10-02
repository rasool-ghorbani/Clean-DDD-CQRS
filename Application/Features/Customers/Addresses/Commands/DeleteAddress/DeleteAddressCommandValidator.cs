using FluentValidation;

namespace Application.Features.Customers.Addresses.Commands.DeleteAddress
{
    public sealed class DeleteAddressCommandValidator : AbstractValidator<DeleteAddressCommand>
    {
        public DeleteAddressCommandValidator()
        {
            RuleFor(x => x.AddressId)
                .NotEmpty().WithMessage("AddressId is required.");
        }
    }
}
