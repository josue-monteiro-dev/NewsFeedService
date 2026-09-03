# Exemplos de Uso dos Endpoints

## 1. Filtros - GET com QueryString

### Categories - Filtrar por Name e Slug
```bash
# Buscar categorias com "Tech" no nome
GET /api/categories?name=Tech

# Buscar categorias com slug específico
GET /api/categories?slug=technology

# Múltiplos filtros
GET /api/categories?name=Tech&slug=tech
```

### Tags - Filtrar por Name e Slug
```bash
GET /api/tags?name=JavaScript
GET /api/tags?slug=js
GET /api/tags?name=JavaScript&slug=js
```

### NewsFeed - Filtrar por Ids, Body, AuthorNames, Title
```bash
# Buscar notícia por ID
GET /api/newsfeed?ids=1&ids=2&ids=3

# Buscar por autor
GET /api/newsfeed?authorNames=John&authorNames=Jane

# Buscar por título (LIKE)
GET /api/newsfeed?title=Breaking

# Buscar por conteúdo (LIKE)
GET /api/newsfeed?body=COVID

# Múltiplos filtros
GET /api/newsfeed?ids=1&authorNames=John&title=Breaking
```

---

## 2. CREATE - POST com Headers de Usuário

### Categories
```bash
curl -X POST http://localhost:5000/api/categories \
  -H "Content-Type: application/json" \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin" \
  -d '{
	"name": "Technology",
	"slug": "technology"
  }'

# Com valores padrão (sem headers)
curl -X POST http://localhost:5000/api/categories \
  -H "Content-Type: application/json" \
  -d '{
	"name": "Technology",
	"slug": "technology"
  }'
```

### Tags
```bash
curl -X POST http://localhost:5000/api/tags \
  -H "Content-Type: application/json" \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin" \
  -d '{
	"name": "JavaScript",
	"slug": "js"
  }'
```

### NewsFeed Items
```bash
curl -X POST http://localhost:5000/api/newfeeditems \
  -H "Content-Type: application/json" \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin" \
  -d '{
	"title": "Breaking News",
	"body": "Important update...",
	"authorName": "John Doe",
	"allowComments": true
  }'
```

### NewsFeed (com DTO)
```bash
curl -X POST http://localhost:5000/api/newsfeed \
  -H "Content-Type: application/json" \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin" \
  -d '{
	"title": "Breaking News",
	"body": "Important update...",
	"authorName": "John Doe"
  }'
```

### Users
```bash
curl -X POST http://localhost:5000/user \
  -H "Content-Type: application/json" \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin" \
  -d '{
	"name": "Jane Doe",
	"leadSource": "website"
  }'
```

---

## 3. UPDATE - PUT (Atualização Completa)

### Categories
```bash
curl -X PUT http://localhost:5000/api/categories/1 \
  -H "Content-Type: application/json" \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin" \
  -d '{
	"id": 1,
	"name": "Technology Updated",
	"slug": "technology-updated"
  }'
```

### NewsFeed
```bash
curl -X PUT http://localhost:5000/api/newsfeed/1 \
  -H "Content-Type: application/json" \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin" \
  -d '{
	"id": 1,
	"title": "News Updated",
	"body": "Updated content..."
  }'
```

---

## 4. PATCH - Atualização Parcial

### Categories - Atualizar apenas Name
```bash
curl -X PATCH http://localhost:5000/api/categories/1 \
  -H "Content-Type: application/json" \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin" \
  -d '{
	"id": 1,
	"name": "New Name Only"
  }'

# Resposta: 200 OK com entidade completa atualizada
```

### NewsFeed - Atualizar apenas Title
```bash
curl -X PATCH http://localhost:5000/api/newsfeed/1 \
  -H "Content-Type: application/json" \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin" \
  -d '{
	"id": 1,
	"title": "Only title changed"
  }'
```

### NewsFeed - Atualizar apenas Body
```bash
curl -X PATCH http://localhost:5000/api/newsfeed/1 \
  -H "Content-Type: application/json" \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin" \
  -d '{
	"id": 1,
	"body": "Only body changed"
  }'
```

### Users - Desativar usuário
```bash
curl -X PATCH http://localhost:5000/user \
  -H "Content-Type: application/json" \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin" \
  -d '{
	"id": 5,
	"isActive": false
  }'
```

---

## 5. DELETE - Soft Delete

### Categories
```bash
curl -X DELETE http://localhost:5000/api/categories/1 \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin"

# Resposta: 204 No Content
```

### Tags
```bash
curl -X DELETE http://localhost:5000/api/tags/2 \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin"
```

### NewsFeed Items
```bash
curl -X DELETE http://localhost:5000/api/newfeeditems/3 \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin"
```

### Users
```bash
curl -X DELETE http://localhost:5000/user/5 \
  -H "X-User-Id: 123" \
  -H "X-User-Name: admin"
```

---

## 6. GET - Recuperar Dados

### Get All com Filtros
```bash
# Categories
GET /api/categories?name=Tech

# Tags  
GET /api/tags?slug=js

# NewsFeed
GET /api/newsfeed?authorNames=John&title=Breaking

# Users
GET /user?isActive=true
```

### Get By ID
```bash
GET /api/categories/1
GET /api/tags/2
GET /api/newsfeed/3
GET /api/newfeeditems/4
GET /user/5
```

---

## 7. Responses

### Sucesso - 200 OK (GET single)
```json
{
  "id": 1,
  "name": "Technology",
  "slug": "technology",
  "isActive": true,
  "createdAt": "2024-01-15T10:30:00",
  "createdBy": "admin",
  "updatedAt": "2024-01-16T14:45:00",
  "updatedBy": "editor"
}
```

### Sucesso - 201 Created (POST)
```json
{
  "id": 5,
  "name": "New Category",
  "slug": "new-category",
  "isActive": true,
  "createdAt": "2024-01-16T15:00:00",
  "createdBy": "admin"
}
```

### Sucesso - 204 No Content (DELETE)
```
(vazio)
```

### Erro - 404 Not Found
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404
}
```

### Erro - 400 Bad Request (Validação)
```json
{
  "errors": [
	{
	  "field": "name",
	  "message": "Name é obrigatório"
	},
	{
	  "field": "slug",
	  "message": "Slug já existe"
	}
  ]
}
```

---

## 8. Comportamento do PATCH

### Comparação: PUT vs PATCH

**PUT** (Atualização Completa)
```json
REQUEST:
{
  "id": 1,
  "name": "Tech",
  "slug": "tech"
  // Se slug não for enviado, ele será NULL ou erro
}

RESULTADO: Todas as propriedades são atualizadas/sobrescritas
```

**PATCH** (Atualização Parcial)
```json
REQUEST:
{
  "id": 1,
  "name": "Tech"
  // slug não será alterado!
}

RESULTADO: Apenas 'name' é atualizado, 'slug' permanece inalterado
updatedAt e updatedBy são atualizados automaticamente
```

### Exemplo Prático

```bash
# 1. Criar categoria
POST /api/categories
{
  "name": "Technology",
  "slug": "technology"
}
# Resposta: id=1, name="Technology", slug="technology"

# 2. Atualizar apenas name com PATCH
PATCH /api/categories/1
{
  "name": "Tech Only"
}
# Resposta: id=1, name="Tech Only", slug="technology" (slug inalterado!)

# 3. Atualizar name e slug com PUT
PUT /api/categories/1
{
  "id": 1,
  "name": "Technology",
  "slug": "tech"
}
# Resposta: id=1, name="Technology", slug="tech"
```

---

## Headers Obrigatórios vs Opcionais

| Header | Obrigatório | Padrão | Endpoints |
|--------|-------------|--------|-----------|
| X-User-Id | Não* | 1 | Create, Update, Patch, Delete |
| X-User-Name | Não* | UserTest | Create, Update, Patch, Delete |

*Não obrigatório, mas recomendado em produção. Usa valores padrão se omitido.

---

## Testing com Postman/Insomnia

### Collection JSON
```json
{
  "info": { "name": "NewsFeedService" },
  "item": [
	{
	  "name": "Categories",
	  "item": [
		{ "name": "GetAll", "request": { "method": "GET", "url": "{{base_url}}/api/categories" } },
		{ "name": "Create", "request": { "method": "POST", "url": "{{base_url}}/api/categories", "header": [{"key": "X-User-Id", "value": "1"}] } },
		{ "name": "Patch", "request": { "method": "PATCH", "url": "{{base_url}}/api/categories/{{categoryId}}", "header": [{"key": "X-User-Id", "value": "1"}] } }
	  ]
	}
  ]
}
```

---

**Última Atualização**: 2024
