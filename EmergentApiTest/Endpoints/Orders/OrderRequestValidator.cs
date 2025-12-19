using FastEndpoints;
using FluentValidation;

namespace EmergentApiTest.Endpoints.Orders;

public class OrderRequestValidator : Validator<OrderRequest>
{
    public OrderRequestValidator()
    {
        RuleFor(x => x.MessageBody)
            .NotNull()
            .WithMessage("MessageBody es requerido");

        RuleFor(x => x.MessageBody.CompanyCode)
            .NotEmpty()
            .WithMessage("CompanyCode es requerido")
            .MaximumLength(10)
            .WithMessage("CompanyCode no puede exceder 10 caracteres");

        RuleFor(x => x.MessageBody.CustomerCode)
            .NotEmpty()
            .WithMessage("CustomerCode es requerido")
            .MaximumLength(50)
            .WithMessage("CustomerCode no puede exceder 50 caracteres");

        RuleFor(x => x.MessageBody.CustomerReferenceNumber)
            .NotEmpty()
            .WithMessage("CustomerReferenceNumber es requerido")
            .MaximumLength(50)
            .WithMessage("CustomerReferenceNumber no puede exceder 50 caracteres");

        RuleFor(x => x.MessageBody.Shipper)
            .NotNull()
            .WithMessage("Shipper es requerido");

        RuleFor(x => x.MessageBody.Shipper.ShipperCode)
            .NotEmpty()
            .WithMessage("ShipperCode es requerido")
            .When(x => x.MessageBody.Shipper != null);

        RuleFor(x => x.MessageBody.LoadTypeCode)
            .NotEmpty()
            .WithMessage("LoadTypeCode es requerido")
            .MaximumLength(20)
            .WithMessage("LoadTypeCode no puede exceder 20 caracteres");

        RuleFor(x => x.MessageBody.Details)
            .NotNull()
            .WithMessage("Details es requerido");

        RuleFor(x => x.MessageBody.Details.DetailLine)
            .NotEmpty()
            .WithMessage("DetailLine debe contener al menos un elemento")
            .When(x => x.MessageBody.Details != null);

        RuleForEach(x => x.MessageBody.Details.DetailLine)
            .ChildRules(detail =>
            {
                detail.RuleFor(d => d.ItemCode)
                    .NotEmpty()
                    .WithMessage("ItemCode es requerido");

                detail.RuleFor(d => d.Quantity)
                    .NotEmpty()
                    .WithMessage("Quantity es requerido")
                    .Must(q => int.TryParse(q, out var qty) && qty > 0)
                    .WithMessage("Quantity debe ser un número entero mayor a 0");
            })
            .When(x => x.MessageBody.Details?.DetailLine != null);
    }
}