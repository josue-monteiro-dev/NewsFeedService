using FluentValidation;
using FluentValidation.Results;
using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Data.Validations;

public sealed class NewsFeedItemCreateValidator : Validation<NewsFeedItem>
{
	public NewsFeedItemCreateValidator()
	{
		RuleFor(r => r.Title).NotEmpty().NotNull().MaximumLength(500);
		RuleFor(r => r.Body).NotEmpty().NotNull().MaximumLength(5000);
		RuleFor(r => r.AuthorName).NotEmpty().NotNull().MaximumLength(200);
	}
}

public sealed class NewsFeedItemUpdateValidator : Validation<NewsFeedItem>
{
	public NewsFeedItemUpdateValidator()
	{
		RuleFor(r => r.Id).NotNull().NotEmpty();

		RuleFor(x => x)
			.Must(x => !string.IsNullOrWhiteSpace(x.Title) || !string.IsNullOrWhiteSpace(x.Body) || !string.IsNullOrWhiteSpace(x.AuthorName))
			.WithMessage("É necessário informar pelo menos um dos campos: Title, Body ou AuthorName.");
	}
}

public sealed class NewsFeedItemPatchValidator : Validation<NewsFeedItem>
{
	public NewsFeedItemPatchValidator()
	{
		RuleFor(r => r.Id).NotNull().NotEmpty();
	}
}

public static class NewsFeedItemValidationExtension
{
	public static Task<ValidationResult> ValidateCreateAsync(this NewsFeedItem u) => new NewsFeedItemCreateValidator().ValidateCustomAsync(u);
	public static Task<ValidationResult> ValidateUpdateAsync(this NewsFeedItem u) => new NewsFeedItemUpdateValidator().ValidateCustomAsync(u);
	public static Task<ValidationResult> ValidatePatchAsync(this NewsFeedItem u) => new NewsFeedItemPatchValidator().ValidateCustomAsync(u);
}
