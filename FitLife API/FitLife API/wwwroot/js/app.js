// FitLife - front ligado à API (rotas conforme CONTRATO_API.md)
// O site roda dentro da própria API, então a base é vazia (mesma origem).
const API = "";

const $ = (id) => document.getElementById(id);
const pick = (o, ...chaves) => {
  for (const k of chaves) if (o && o[k] !== undefined && o[k] !== null) return o[k];
  return "";
};
// Escapa texto vindo da API antes de colocar no HTML (evita XSS)
const esc = (v) => String(v ?? "").replace(/[&<>"']/g, (c) =>
  ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
const brl = (v) => Number(v || 0).toLocaleString("pt-BR", { style: "currency", currency: "BRL" });
const dataBr = (d) => (d ? String(d).substring(0, 10).split("-").reverse().join("/") : "");

function aviso(texto, tipo) {
  const m = $("msg");
  m.textContent = texto;
  m.className = tipo; // "ok" ou "erro"
  m.style.display = "block";
  setTimeout(() => (m.style.display = "none"), 4000);
}

// Chamada genérica à API (envia o token JWT quando existe)
async function api(metodo, url, corpo) {
  const token = localStorage.getItem("token");
  const headers = { "Content-Type": "application/json" };
  if (token) headers["Authorization"] = "Bearer " + token;

  const res = await fetch(API + url, {
    method: metodo,
    headers,
    body: corpo !== undefined ? JSON.stringify(corpo) : undefined,
  });

  const texto = await res.text();
  let dados = null;
  try { dados = texto ? JSON.parse(texto) : null; } catch { /* resposta sem JSON */ }

  if (!res.ok) {
    if (res.status === 401 && token) sair();
    if (res.status === 403) throw new Error("Seu perfil não tem permissão para esta ação.");
    throw new Error((dados && (dados.erro || dados.title)) || "Erro " + res.status);
  }
  return dados;
}

// Executa uma ação e mostra o erro da API na tela, se houver
async function tentar(fn) {
  try { await fn(); } catch (e) { aviso(e.message, "erro"); }
}

/* ---------- LOGIN ---------- */

async function entrarSistema() {
  $("loginErro").textContent = "";
  try {
    const r = await api("POST", "/api/auth/login", {
      email: $("loginEmail").value.trim(),
      senha: $("loginSenha").value,
    });
    localStorage.setItem("token", r.token);
    mostrarSistema();
  } catch (e) {
    $("loginErro").textContent = e.message;
  }
}

function mostrarSistema() {
  $("loginPage").style.display = "none";
  $("system").style.display = "block";
  carregarTudo();
}

function sair() {
  localStorage.removeItem("token");
  $("system").style.display = "none";
  $("loginPage").style.display = "flex";
}

/* ---------- CARREGAR DADOS ---------- */

function carregarTudo() {
  tentar(carregarDashboard);
  tentar(carregarPlanos);
  tentar(carregarAlunos);
  tentar(carregarPagamentos);
}

async function carregarDashboard() {
  const d = await api("GET", "/api/relatorios/dashboard");
  $("cTotal").textContent = d.totalAlunos;
  $("cAtivos").textContent = d.alunosAtivos;
  $("cPend").textContent = d.pagamentosPendentes;
  $("cFat").textContent = brl(d.faturamentoMensal);
  $("rAtivos").textContent = d.alunosAtivos;
  $("rPlano").textContent = d.planoMaisEscolhido || "---";
  $("rPend").textContent = d.pagamentosPendentes;
  $("rFat").textContent = brl(d.faturamentoMensal);
}

async function carregarPlanos() {
  const planos = await api("GET", "/api/planos");
  $("tbPlanos").innerHTML = planos.map((p) =>
    `<tr><td>${esc(p.nome)}</td><td>${brl(p.valor)}</td><td>${Number(p.duracaoMeses)} ${p.duracaoMeses === 1 ? "mês" : "meses"}</td></tr>`
  ).join("");
  $("alPlano").innerHTML = '<option value="">Sem plano agora</option>' +
    planos.map((p) => `<option value="${Number(p.id)}">${esc(p.nome)} - ${brl(p.valor)}</option>`).join("");
}

async function carregarAlunos() {
  const alunos = await api("GET", "/api/alunos");
  $("tbAlunos").innerHTML = alunos.map((a) => {
    const ativo = pick(a, "ativo", "status");
    const txt = typeof ativo === "boolean" ? (ativo ? "Sim" : "Não") : ativo;
    return `<tr><td>${Number(a.id)}</td><td>${esc(a.nome)}</td><td>${esc(pick(a, "cpf"))}</td><td>${esc(pick(a, "email"))}</td>` +
      `<td>${esc(txt)}</td><td><button class="btn btn-mini" onclick="inativarAluno(${Number(a.id)})">Inativar</button></td></tr>`;
  }).join("");
}

async function carregarPagamentos() {
  const pags = await api("GET", "/api/pagamentos");
  $("tbPagamentos").innerHTML = pags.map((p) => {
    const pendente = String(p.status).toLowerCase() === "pendente";
    const acoes = pendente
      ? `<button class="btn btn-mini" onclick="pagar(${Number(p.id)})">Pagar</button>` +
        `<button class="btn btn-mini btn-sair" onclick="cancelarPagamento(${Number(p.id)})">Cancelar</button>`
      : "";
    return `<tr><td>${Number(p.id)}</td><td>${esc(pick(p, "alunoNome", "nomeAluno", "aluno", "matriculaId"))}</td>` +
      `<td>${brl(p.valor)}</td><td>${esc(dataBr(p.vencimento))}</td><td>${esc(p.status)}</td><td>${acoes}</td></tr>`;
  }).join("");
}

/* ---------- AÇÕES ---------- */

function salvarAluno() {
  tentar(async () => {
    const aluno = await api("POST", "/api/alunos", {
      nome: $("alNome").value.trim(),
      cpf: $("alCpf").value.trim(),
      email: $("alEmail").value.trim(),
      telefone: $("alTel").value.trim(),
      dataNascimento: $("alNasc").value,
    });
    const planoId = $("alPlano").value;
    if (planoId) {
      await api("POST", "/api/matriculas", { alunoId: aluno.id, planoId: Number(planoId) });
    }
    aviso("Aluno cadastrado!", "ok");
    ["alNome", "alCpf", "alEmail", "alTel", "alNasc"].forEach((id) => ($(id).value = ""));
    carregarTudo();
  });
}

function inativarAluno(id) {
  if (!confirm("Inativar o aluno " + id + "?")) return;
  tentar(async () => {
    await api("DELETE", "/api/alunos/" + id);
    aviso("Aluno inativado.", "ok");
    carregarTudo();
  });
}

function fazerCheckin() {
  tentar(async () => {
    const alunoId = Number($("ckAluno").value);
    await api("POST", "/api/frequencias/checkin", { alunoId });
    aviso("Check-in registrado!", "ok");
  });
}

function novoPlano() {
  const nome = prompt("Nome do plano:");
  if (!nome) return;
  const valor = Number((prompt("Valor (ex.: 99.90):") || "").replace(",", "."));
  const duracaoMeses = Number(prompt("Duração em meses:"));
  tentar(async () => {
    await api("POST", "/api/planos", { nome, valor, duracaoMeses });
    aviso("Plano criado!", "ok");
    carregarPlanos();
  });
}

function pagar(id) {
  tentar(async () => {
    await api("POST", `/api/pagamentos/${id}/pagar`, {});
    aviso("Pagamento registrado!", "ok");
    carregarTudo();
  });
}

function cancelarPagamento(id) {
  if (!confirm("Cancelar o pagamento " + id + "?")) return;
  tentar(async () => {
    await api("POST", `/api/pagamentos/${id}/cancelar`, {});
    aviso("Pagamento cancelado.", "ok");
    carregarTudo();
  });
}

// Se já existe token salvo, entra direto
if (localStorage.getItem("token")) mostrarSistema();
