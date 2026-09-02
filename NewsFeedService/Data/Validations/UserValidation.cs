using FluentValidation;
using FluentValidation.Results;
using NewsFeedApp.Data.Entities;

namespace NewsFeedApp.Data.Validations
{
  public sealed class UserCreateValidator : Validation<User>
  {
  	public UserCreateValidator()
  	{
  		RuleFor(r => r.Id).NotNull().NotEmpty();
  		RuleFor(p => p.Name).NotEmpty().NotNull();
  		RuleFor(p => p.LeadSource).NotEmpty().NotNull();
  		RuleFor(p => p.DateOfBirth).NotEmpty().NotNull();
  	}
  }

  public sealed class UserUpdateValidator : Validation<User>
  {
  	public UserUpdateValidator()
  	{
  		RuleFor(r => r.Id).NotNull().NotEmpty();

  		RuleFor(x => x)
  			.Must(x =>
  				!string.IsNullOrWhiteSpace(x.Name) || x.DateOfBirth != null || !string.IsNullOrWhiteSpace(x.LeadSource)
  			)
  			.WithMessage("É necessário informar pelo menos um dos campos: Nome, Data de Nascimento ou Origem do Lead.");
  	}
  }

  public sealed class UserPatchValidator : Validation<User>
  {
  	public UserPatchValidator()
  	{
  		RuleFor(r => r.Id).NotNull().NotEmpty();
  	}
  }

  public static class UserValidationExtension
  {
  	public static Task<ValidationResult> ValidateCreateAsync(this User u) => new UserCreateValidator().ValidateCustomAsync(u);
  	public static Task<ValidationResult> ValidateUpdateAsync(this User u) => new UserUpdateValidator().ValidateCustomAsync(u);
  	public static Task<ValidationResult> ValidatePatchAsync(this User u) => new UserPatchValidator().ValidateCustomAsync(u);
  }
}
