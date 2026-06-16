# Sistema de Agendamento Clínico API 

API desenvolvida em **ASP.NET Core Web API** com **Entity Framework Core** para a gestão centralizada de pacientes e consultas médicas.

## Sobre o Projeto
Este projeto consiste numa API backend estruturada segundo as boas práticas do padrão arquitetural **REST**, garantindo o isolamento de recursos, tratamento de erros HTTP e validações defensivas de dados.

## Tecnologias Utilizadas
* **Ambiente de Execução:** .NET Core / ASP.NET Core Web API
* **Linguagem:** C#
* **Mapeamento Objeto-Relacional (ORM):** Entity Framework Core
* **Base de Dados:** MySQL (com provedor Pomelo.EntityFrameworkCore.MySql)
* **Documentação e Testes de Endpoints:** Interface Scalar / OpenAPI

## Exemplos de Payload (JSON) para Testes no Scalar

###  Criar um Paciente (`POST /api/Paciente`)
```json
{
  "paciente_nome": "Juliana Oliveira",
  "cpf": "12345678901",
  "email": "juliana@email.com"
}
 Criar um Agendamento (POST /api/Agendamentos)
JSON
{
  "dataHora": "2026-06-20T14:00:00",
  "especialidade": "Pediatria",
  "pacienteId": 4
}
Atualização Parcial (PUT /api/Agendamentos/1)
Graças ao tratamento de ModelState e DTOs implementados, pode omitir os outros campos e enviar apenas o dado que deseja modificar:

JSON
{
  "especialidade": "Ortopedista"
}