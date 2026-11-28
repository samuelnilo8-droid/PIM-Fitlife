# Contrato da área do aluno (para o app mobile)

Todas as rotas exigem o header `Authorization: Bearer {token}` de um usuário com perfil **Aluno**.
Login: `POST /api/auth/login` com `{ "email": "...", "senha": "..." }`.

## GET /api/me/resumo
Plano, pagamentos (últimos 12) e frequência (últimos 30) do aluno logado.

```json
{
  "alunoId": 1, "nome": "Ana Souza", "email": "ana.souza@exemplo.teste",
  "plano": { "plano": "Trimestral", "valor": 99.90, "inicio": "2026-07-14", "fim": "2026-10-14", "status": "Ativa" },
  "pagamentos": [ { "id": 3, "valor": 99.90, "vencimento": "2026-11-10", "pagoEm": null, "status": "Pendente", "emAtraso": true } ],
  "frequencias": [ { "id": 10, "dataHora": "2026-11-13T18:30:00" } ],
  "checkinsNoMes": 8,
  "pagamentosEmAtraso": 1
}
```
`plano` é `null` se o aluno não tiver matrícula ativa.

## POST /api/me/checkin
Registra o check-in do próprio aluno. Sem corpo. Retorna **201** com o registro.
Erros: **409** (aluno sem matrícula ativa ou inativo), **404** (usuário não vinculado a um aluno), **401/403** (sem token ou perfil errado).

## Criar o login de um aluno (feito pelo Admin)
`POST /api/alunos/{id}/acesso` com `{ "senha": "mínimo 8 caracteres" }` → **201**.
O login usa o e-mail do cadastro do aluno.
