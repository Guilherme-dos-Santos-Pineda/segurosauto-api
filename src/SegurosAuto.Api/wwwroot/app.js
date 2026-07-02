const API = "/api/apolices";

const form = document.getElementById("formApolice");
const tituloForm = document.getElementById("tituloForm");
const btnSalvar = document.getElementById("btnSalvar");
const btnCancelarEdicao = document.getElementById("btnCancelarEdicao");
const btnTodas = document.getElementById("btnTodas");
const btnVencendo = document.getElementById("btnVencendo");
const corpoTabela = document.getElementById("corpoTabela");
const listaVazia = document.getElementById("listaVazia");
const mensagem = document.getElementById("mensagem");

let filtroVencendo = false;

const formatarMoeda = (valor) =>
  valor.toLocaleString("pt-BR", { style: "currency", currency: "BRL" });

const formatarData = (iso) => {
  const [ano, mes, dia] = iso.split("-");
  return `${dia}/${mes}/${ano}`;
};

const formatarDocumento = (doc) =>
  doc.length === 11
    ? doc.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, "$1.$2.$3-$4")
    : doc.replace(/(\d{2})(\d{3})(\d{3})(\d{4})(\d{2})/, "$1.$2.$3/$4-$5");

function exibirMensagem(texto, tipo) {
  mensagem.textContent = texto;
  mensagem.className = `mensagem ${tipo}`;
  mensagem.hidden = false;
  setTimeout(() => (mensagem.hidden = true), 5000);
}

async function chamarApi(url, opcoes) {
  const resposta = await fetch(url, opcoes);
  if (resposta.status === 204) return null;

  const corpo = await resposta.json().catch(() => null);
  if (!resposta.ok) {
    throw new Error(corpo?.detail ?? corpo?.title ?? "Erro ao comunicar com a API.");
  }
  return corpo;
}

async function carregarApolices() {
  try {
    const url = filtroVencendo ? `${API}/vencendo` : API;
    const apolices = await chamarApi(url);
    renderizarTabela(apolices);
  } catch (erro) {
    exibirMensagem(erro.message, "erro");
  }
}

function renderizarTabela(apolices) {
  corpoTabela.innerHTML = "";
  listaVazia.hidden = apolices.length > 0;

  for (const apolice of apolices) {
    const linha = document.createElement("tr");
    linha.innerHTML = `
      <td><strong>${apolice.numero}</strong></td>
      <td>${formatarDocumento(apolice.cpfCnpj)}</td>
      <td>${apolice.placaVeiculo}</td>
      <td>${formatarMoeda(apolice.valorPremio)}</td>
      <td>${formatarData(apolice.inicioVigencia)} — ${formatarData(apolice.fimVigencia)}</td>
      <td><span class="badge ${apolice.status.toLowerCase()}">${apolice.status}</span></td>
      <td>
        <div class="acoes">
          <button class="btn pequeno" data-acao="editar" data-id="${apolice.id}">Editar</button>
          <button class="btn pequeno" data-acao="cancelar" data-id="${apolice.id}"
            ${apolice.status !== "Ativa" ? "disabled" : ""}>Cancelar</button>
          <button class="btn pequeno perigo" data-acao="excluir" data-id="${apolice.id}">Excluir</button>
        </div>
      </td>`;
    corpoTabela.appendChild(linha);
  }
}

corpoTabela.addEventListener("click", async (evento) => {
  const botao = evento.target.closest("button[data-acao]");
  if (!botao) return;

  const id = botao.dataset.id;

  try {
    if (botao.dataset.acao === "editar") {
      const apolice = await chamarApi(`${API}/${id}`);
      iniciarEdicao(apolice);
    } else if (botao.dataset.acao === "cancelar") {
      if (!confirm("Cancelar esta apólice?")) return;
      await chamarApi(`${API}/${id}/cancelar`, { method: "PATCH" });
      exibirMensagem("Apólice cancelada.", "sucesso");
      await carregarApolices();
    } else if (botao.dataset.acao === "excluir") {
      if (!confirm("Excluir esta apólice definitivamente?")) return;
      await chamarApi(`${API}/${id}`, { method: "DELETE" });
      exibirMensagem("Apólice excluída.", "sucesso");
      await carregarApolices();
    }
  } catch (erro) {
    exibirMensagem(erro.message, "erro");
  }
});

function iniciarEdicao(apolice) {
  document.getElementById("apoliceId").value = apolice.id;
  document.getElementById("cpfCnpj").value = apolice.cpfCnpj;
  document.getElementById("placaVeiculo").value = apolice.placaVeiculo;
  document.getElementById("valorPremio").value = apolice.valorPremio;
  document.getElementById("inicioVigencia").value = apolice.inicioVigencia;
  document.getElementById("fimVigencia").value = apolice.fimVigencia;

  tituloForm.textContent = `Editar apólice ${apolice.numero}`;
  btnSalvar.textContent = "Salvar alterações";
  btnCancelarEdicao.hidden = false;
  window.scrollTo({ top: 0, behavior: "smooth" });
}

function encerrarEdicao() {
  form.reset();
  document.getElementById("apoliceId").value = "";
  tituloForm.textContent = "Nova apólice";
  btnSalvar.textContent = "Registrar apólice";
  btnCancelarEdicao.hidden = true;
}

btnCancelarEdicao.addEventListener("click", encerrarEdicao);

form.addEventListener("submit", async (evento) => {
  evento.preventDefault();

  const id = document.getElementById("apoliceId").value;
  const dados = {
    cpfCnpj: document.getElementById("cpfCnpj").value,
    placaVeiculo: document.getElementById("placaVeiculo").value,
    valorPremio: parseFloat(document.getElementById("valorPremio").value),
    inicioVigencia: document.getElementById("inicioVigencia").value,
    fimVigencia: document.getElementById("fimVigencia").value,
  };

  try {
    if (id) {
      await chamarApi(`${API}/${id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(dados),
      });
      exibirMensagem("Apólice atualizada com sucesso.", "sucesso");
    } else {
      const criada = await chamarApi(API, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(dados),
      });
      exibirMensagem(`Apólice ${criada.numero} registrada com sucesso.`, "sucesso");
    }
    encerrarEdicao();
    await carregarApolices();
  } catch (erro) {
    exibirMensagem(erro.message, "erro");
  }
});

btnTodas.addEventListener("click", () => {
  filtroVencendo = false;
  btnTodas.classList.add("ativo");
  btnVencendo.classList.remove("ativo");
  carregarApolices();
});

btnVencendo.addEventListener("click", () => {
  filtroVencendo = true;
  btnVencendo.classList.add("ativo");
  btnTodas.classList.remove("ativo");
  carregarApolices();
});

carregarApolices();
