namespace NewsFeedApp.Services;

/// <summary>
/// Padrão de Resultado/Notificação para retornar dados ou mensagens de erro
/// </summary>
public class Result<T>
{
	public T? Data { get; set; }
	public bool IsSuccess { get; set; }
	public List<string> Messages { get; set; } = new();

	public static Result<T> Success(T data)
	{
		return new Result<T>
		{
			Data = data,
			IsSuccess = true,
			Messages = new()
		};
	}

	public static Result<T> Failure(params string[] messages)
	{
		return new Result<T>
		{
			Data = default,
			IsSuccess = false,
			Messages = messages.ToList()
		};
	}

	public static Result<T> Failure(List<string> messages)
	{
		return new Result<T>
		{
			Data = default,
			IsSuccess = false,
			Messages = messages
		};
	}
}

/// <summary>
/// Resultado sem tipo de dado (para operações void)
/// </summary>
public class Result
{
	public bool IsSuccess { get; set; }
	public List<string> Messages { get; set; } = new();

	public static Result Success()
	{
		return new Result
		{
			IsSuccess = true,
			Messages = new()
		};
	}

	public static Result Failure(params string[] messages)
	{
		return new Result
		{
			IsSuccess = false,
			Messages = messages.ToList()
		};
	}

	public static Result Failure(List<string> messages)
	{
		return new Result
		{
			IsSuccess = false,
			Messages = messages
		};
	}
}
