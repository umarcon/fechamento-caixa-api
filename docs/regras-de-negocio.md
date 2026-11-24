# Regras de Negócio — Fechamento de Caixa

Documento das regras que a API vai implementar. Versão genérica de um módulo de fechamento de caixa no estilo ERP/PDV, escrita do zero para fins de portfólio.

## Conceitos

- **Caixa:** um ponto de venda (PDV), identificado por um número.
- **Sessão de caixa:** o período entre a abertura e o fechamento de um caixa por um operador.
- **Movimento:** qualquer lançamento feito dentro de uma sessão (venda, suprimento, sangria, estorno).
- **Formas de pagamento:** Dinheiro, Cartão de Débito, Cartão de Crédito e PIX.

## 1. Abertura

- **RN01:** Cada caixa pode ter no máximo uma sessão aberta por vez.
- **RN02:** A abertura exige um operador e o valor do fundo de troco, que deve ser maior ou igual a zero.
- **RN03:** O sistema registra a data e a hora da abertura.
- **RN04:** Nenhum movimento pode ser lançado num caixa sem sessão aberta.

## 2. Suprimento

- **RN05:** Suprimento é a entrada de dinheiro em espécie que não vem de venda, como um reforço de troco.
- **RN06:** O valor deve ser maior que zero e o motivo é obrigatório.
- **RN07:** O suprimento afeta apenas o saldo em dinheiro.

## 3. Sangria

- **RN08:** Sangria é a retirada de dinheiro em espécie do caixa, por exemplo para levar ao cofre.
- **RN09:** O valor deve ser maior que zero e não pode ultrapassar o saldo em dinheiro disponível no momento.
- **RN10:** O motivo é obrigatório.

## 4. Vendas

- **RN11:** Cada venda registra o valor, a data e hora e a forma de pagamento.
- **RN12:** O valor da venda deve ser maior que zero.
- **RN13:** Uma venda não é apagada quando é cancelada. O cancelamento gera um movimento de estorno, para manter a rastreabilidade.

## 5. Fechamento

- **RN14:** O operador informa o valor contado em cada forma de pagamento. O fechamento é "às cegas": o sistema não mostra o valor esperado antes da contagem.
- **RN15:** O sistema calcula o saldo esperado de cada forma de pagamento:
  - **Dinheiro esperado** = fundo de troco + suprimentos + vendas em dinheiro − sangrias − estornos em dinheiro
  - **Demais formas** = vendas daquela forma − estornos daquela forma
- **RN16:** Depois de fechada, a sessão não aceita mais nenhum lançamento.

## 6. Diferença de caixa

- **RN17:** A diferença de cada forma de pagamento é o valor contado menos o valor esperado.
- **RN18:** Diferença positiva é **sobra**; diferença negativa é **falta**.
- **RN19:** Se houver diferença em qualquer forma de pagamento, o fechamento exige uma justificativa e só pode ser concluído por um usuário com perfil **Gerente**.
- **RN20:** O fechamento gera um resumo com os totais por forma de pagamento, os suprimentos, as sangrias, os estornos e as diferenças.

## Fora do escopo da versão 1

- Pagamento dividido (mais de uma forma de pagamento na mesma venda)
- Emissão de documento fiscal
- Integração com TEF ou maquininha
- Tolerância configurável para a diferença de caixa
