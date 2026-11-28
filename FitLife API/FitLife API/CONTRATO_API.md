# FitLife API: contrato para o front (web) e o mobile

**Base URL (PC):** `https://localhost:7289` ou `http://localhost:5220`
**Mobile:** emulador Android usa `http://10.0.2.2:5220`; celular físico usa o IP do PC na rede.
**Formato:** JSON, nomes em camelCase, datas `"2026-11-11"`, data/hora em UTC.
**Erros:** `{ "erro": "mensagem" }` com status **400** (dado inválido), **409** (regra de negócio), **404** (não encontrado), **401** (login inválido).

## Login
| Método | Rota | Corpo | Resposta |
|---|---|---|---|
| POST | `/api/auth/login` | `{ "email": "admin@fitlife.teste", "senha": "Fitlife@123" }` | `{ token, email, perfil, expiraEm }` |

Enviar o token nas próximas chamadas: `Authorization: Bearer {token}`.

## Alunos
| Método | Rota | Observação |
|---|---|---|
| GET | `/api/alunos?ativo=true` | `ativo` opcional |
| GET | `/api/alunos/{id}` | |
| POST | `/api/alunos` | `{ nome, cpf, email, telefone, dataNascimento }` |
| PUT | `/api/alunos/{id}` | mesmo corpo do POST |
| DELETE | `/api/alunos/{id}` | inativa (exclusão lógica) |

## Planos
| Método | Rota | Corpo |
|---|---|---|
| GET | `/api/planos` | |
| GET | `/api/planos/{id}` | |
| POST | `/api/planos` | `{ nome, valor, duracaoMeses }` |
| PUT | `/api/planos/{id}` | idem |
| DELETE | `/api/planos/{id}` | 409 se houver matrículas |

## Matrículas
| Método | Rota | Corpo / filtros |
|---|---|---|
| GET | `/api/matriculas?alunoId=&status=Ativa` | filtros opcionais |
| GET | `/api/matriculas/{id}` | |
| POST | `/api/matriculas` | `{ alunoId, planoId, dataInicio? }` (gera a 1ª cobrança pendente) |
| POST | `/api/matriculas/{id}/cancelar` | cancela também as cobranças pendentes |

## Pagamentos
| Método | Rota | Corpo / filtros |
|---|---|---|
| GET | `/api/pagamentos?status=Pendente&alunoId=&matriculaId=` | filtros opcionais |
| GET | `/api/pagamentos/{id}` | |
| POST | `/api/pagamentos` | `{ matriculaId, valor?, vencimento }` |
| POST | `/api/pagamentos/{id}/pagar` | `{ pagoEm? }` (Pendente → Pago) |
| POST | `/api/pagamentos/{id}/cancelar` | |

## Frequência (check-in)
| Método | Rota | Corpo |
|---|---|---|
| POST | `/api/frequencias/checkin` | `{ alunoId }` (409 se aluno inativo ou sem matrícula ativa, RN01) |
| GET | `/api/frequencias?alunoId=` | últimos 200 check-ins |

## Relatórios / Dashboard
| Método | Rota | Resposta |
|---|---|---|
| GET | `/api/relatorios/dashboard` | `{ totalAlunos, alunosAtivos, pagamentosPendentes, faturamentoMensal, planoMaisEscolhido }` |
| GET | `/api/relatorios/inadimplentes` | lista com `diasEmAtraso` |
| GET | `/api/relatorios/receita-mensal` | `{ ano, mes, qtdPagamentos, receitaRecebida }` |
| GET | `/api/relatorios/alunos-por-plano` | `{ plano, alunosAtivos }` |
| GET | `/api/relatorios/frequencia-dia-semana` | `{ diaSemana, nomeDia, totalCheckins }` |
