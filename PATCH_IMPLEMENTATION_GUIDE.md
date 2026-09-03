## Implementação Melhorada de PATCH com Entity Framework

### Resumo da Abordagem Atual

O projeto utiliza uma estratégia eficaz de PATCH baseada em:

1. **Comparação de Propriedades** - O método `EntityUpdated` compara o modelo recebido com a entidade existente
2. **Atualização Seletiva** - Apenas as propriedades diferentes são atualizadas
3. **Auditoria Automática** - `UpdatedAt` e `UpdatedBy` são preenchidos automaticamente
4. **Validação com NotificationService** - Erros de validação são coletados e retornados consistentemente

### Padrão Implementado

#### 1. Classe Utilitária (Data/Util/EntityUpdated.cs)
```csharp
public static bool EntityUpdated<T>(this T target, T source) where T : class
{
	var properties = typeof(T).GetProperties();
	bool hasChanges = false;

	foreach (var property in properties)
	{
		if (property.Name == "Id" || property.Name == "CreatedAt" || property.Name == "CreatedBy")
			continue;

		var sourceValue = property.GetValue(source);
		var targetValue = property.GetValue(target);

		if (!Equals(sourceValue, targetValue))
		{
			property.SetValue(target, sourceValue);
			hasChanges = true;
		}
	}

	return hasChanges;
}
```

#### 2. Implementação no Serviço
```csharp
public async Task<Category?> PatchAsync(Category model, long loggedUserId, string loggedUserName)
{
	var ent = await GetByIdAsync(model.Id);
	if (ent == null) return null;

	// Compara e atualiza apenas propriedades diferentes
	if (ent.EntityUpdated(model))
	{
		ent.UpdatedAt = DateTime.Now;
		ent.UpdatedBy = loggedUserName;
		db.Categories.Update(ent);
		await db.SaveChangesAsync();
		logger.LogInformation($"Category Id {model.Id} Patched");
	}

	return ent;
}
```

#### 3. Uso no Controlador
```csharp
[HttpPatch("{id:long}")]
public async Task<IActionResult> Patch(
	long id,
	[FromBody] Category model,
	[FromHeader(Name = "X-User-Id")] long loggedUserId = 1,
	[FromHeader(Name = "X-User-Name")] string loggedUserName = "UserTest")
{
	model.Id = id;
	var patched = await service.PatchAsync(model, loggedUserId, loggedUserName);

	if (patched is null && notification.HasNotifications)
		return BadRequest(notification.Notifications);

	if (patched is null) return NotFound();

	return Ok(patched);
}
```

### Vantagens desta Abordagem

✅ **Eficiente em Banda** - Suporta atualizações parciais do cliente
✅ **Seguro contra null** - Verifica existência antes de atualizar
✅ **Auditoria Automática** - Registra quem e quando alterou
✅ **Validação Integrada** - NotificationService coleta erros
✅ **Sem Tracking Manual** - EF Core gerencia o estado
✅ **Reutilizável** - Método de extensão funciona com qualquer entidade

### Alternativas Avançadas

#### A. JSON Patch (RFC 6902)
Para APIs que precisam de operações complexas como adicionar/remover arrays:
```csharp
[HttpPatch("{id}")]
public async Task<IActionResult> Patch(long id, [FromBody] JsonPatchDocument<CategoryDto> patchDoc)
{
	var entity = await service.GetByIdAsync(id);
	if (entity == null) return NotFound();

	var dto = entity.ToDto();
	patchDoc.ApplyTo(dto);

	var updated = await service.PatchAsync(dto.ToEntity(), userId, userName);
	return Ok(updated.ToDto());
}
```

#### B. Merge Inteligente com Reflexão
Para campos opcionais/null que devem ser ignorados:
```csharp
public static void MergeEntity<T>(this T target, T source) where T : class
{
	var properties = typeof(T).GetProperties();

	foreach (var prop in properties)
	{
		var sourceValue = prop.GetValue(source);

		// Ignora valores null no source (não sobrescreve com null)
		if (sourceValue != null && prop.CanWrite)
		{
			prop.SetValue(target, sourceValue);
		}
	}
}
```

### Boas Práticas Recomendadas

1. **Use DTOs para API** - Separe a representação da API do modelo persistido
2. **Validação Sempre** - FluentValidation antes de persistir
3. **Auditoria** - Sempre registre quem alterou e quando
4. **Idempotência** - PATCH múltiplas vezes deve ter o mesmo resultado
5. **Documentação** - Especifique quais campos podem ser patcheados
6. **Testes** - Teste atualizações parciais, não apenas a entidade inteira

### Referências Úteis

- Microsoft Docs: [Partial Updates](https://learn.microsoft.com/en-us/aspnet/core/web-api/jsonpatch)
- RFC 6902: [JSON Patch](https://tools.ietf.org/html/rfc6902)
- RFC 7386: [JSON Merge Patch](https://tools.ietf.org/html/rfc7386)
- Entity Framework: [Update Patterns](https://learn.microsoft.com/en-us/ef/core/saving/update-data)
