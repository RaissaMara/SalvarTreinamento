# Salvar Treinamentos | Cuidado e Home Care

> Projeto web em desenvolvimento para apresentação de serviços de cuidado domiciliar, cadastro de profissionais e solicitação de atendimentos.

**Status:** em desenvolvimento | **Tecnologias:** HTML, CSS, JavaScript, C#, ASP.NET Core, Entity Framework Core e SQLite.

## Sobre o projeto

O **Salvar Treinamentos** é uma proposta de plataforma para conectar pessoas que precisam de apoio domiciliar ou hospitalar a uma equipe responsável por organizar solicitações e cadastros de profissionais. O projeto reúne um front-end responsivo em `wwwroot` e uma API em ASP.NET Core.

**Atenção:** o sistema é um projeto em desenvolvimento. Não há confirmação de operação comercial, disponibilidade real de profissionais ou atendimento médico por meio deste repositório.

## Objetivos

- Apresentar os serviços de cuidado e acompanhamento.
- Receber cadastros de cuidadores e profissionais de saúde.
- Receber solicitações de atendimento.
- Organizar os dados em uma API e um banco de dados.
- Evoluir para uma área autenticada de clientes, profissionais e administradores.

## Serviços apresentados

1. Cuidador domiciliar.
2. Equipe médica.
3. Técnico de enfermagem.
4. Home care.
5. Curativos em domicílio.
6. Medicação em domicílio, quando prescrita e indicada.
7. Acompanhamento hospitalar.

A execução de procedimentos de saúde depende de profissionais habilitados e das condições técnicas e regulatórias aplicáveis.

## Tecnologias

| Camada | Tecnologia |
| --- | --- |
| Interface | HTML5, CSS3, JavaScript |
| API | C# e ASP.NET Core |
| Persistência | Entity Framework Core |
| Banco de desenvolvimento | SQLite |
| Autenticação planejada/em integração | ASP.NET Core Identity |
| Versionamento | Git e GitHub |

## Estrutura sugerida

```text
SalvarTreinamentos/
├── Controllers/
│   ├── ProfissionaisController.cs
│   ├── ServicosController.cs
│   ├── SolicitacoesController.cs
│   └── UsuariosController.cs
├── Models/
│   ├── Profissional.cs
│   ├── Servico.cs
│   ├── Solicitacao.cs
│   └── Usuario.cs
├── DTOs/
├── Data/
│   └── AppDbContext.cs
├── Services/
├── Interfaces/
├── Migrations/
├── wwwroot/
│   ├── index.html
│   ├── style.css
│   └── script.js
├── Program.cs
├── appsettings.json
└── SalvarTreinamentos.csproj
```

A estrutura é baseada nos arquivos discutidos durante o desenvolvimento; confira os nomes reais antes de publicar.

## Executar localmente

**Pré-requisitos:** SDK .NET compatível com o `.csproj` (o exemplo do projeto utiliza .NET 10), Git opcional e editor como Visual Studio ou VS Code.

1. Clone o repositório e entre na pasta que contém o `.csproj`:

```bash
git clone https://github.com/RaissaMara/ProjetoAcompanhamento.git
cd ProjetoAcompanhamento/ProjetoAcompanhamento
```

2. Restaure os pacotes e compile:

```bash
dotnet restore
dotnet build
```

3. Configure a conexão SQLite no `appsettings.Development.json` (sem credenciais reais no repositório):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=salvar_treinamentos.db"
  }
}
```

4. Se as migrations já existirem, aplique-as:

```bash
dotnet ef database update
```

Se `dotnet ef` não estiver instalado, instale a ferramenta compatível com a versão do EF Core usada no projeto. Se ainda não houver migrations, crie a inicial com `dotnet ef migrations add InitialCreate`, revise os arquivos gerados e então execute o update. **Não recrie a migration inicial em um banco já versionado.**

5. Inicie a aplicação:

```bash
dotnet run
```

Abra a URL HTTPS indicada pelo terminal. Durante o desenvolvimento, a aplicação foi acessada localmente em `https://localhost:7111/`; a porta pode variar.

## API: rotas planejadas e discutidas

| Método | Rota | Finalidade |
| --- | --- | --- |
| GET | `/api/servicos` | Listar serviços |
| POST | `/api/profissionais` | Enviar cadastro profissional |
| POST | `/api/solicitacoes` | Enviar solicitação de atendimento |
| POST | `/api/usuarios/register` | Registrar usuário via Identity, se configurado |
| POST | `/api/usuarios/login` | Autenticar usuário via Identity, se configurado |
| GET | `/api/usuarios/perfil` | Consultar perfil autenticado, se implementado |
| PUT | `/api/usuarios/perfil` | Atualizar perfil autenticado, se implementado |

**Importante:** esta tabela documenta o desenho da API, não comprova que todos os endpoints estejam operacionais no código publicado. O `UsuariosController` originalmente estava vazio; endpoints de identidade dependem da configuração de `MapIdentityApi<Usuario>()`, e rotas de perfil dependem de implementação própria.

### Exemplo de cadastro profissional

```http
POST /api/profissionais
Content-Type: application/json
```

Os campos aceitos devem ser conferidos em `DTOs/CadastroProfissionalDto.cs` antes de enviar dados. Não envie dados pessoais reais para ambientes de teste públicos.

## Modelagem de dados

- **Profissional:** informações de contato, profissão, cidade e registro profissional, quando aplicável.
- **Servico:** catálogo dos sete serviços apresentados.
- **Solicitacao:** dados de contato, serviço solicitado, mensagem e status.
- **Usuario:** conta de acesso, a ser integrada com ASP.NET Core Identity.

O `AppDbContext` contém validações de tamanho de campos, relacionamento entre solicitação e serviço e dados iniciais do catálogo. A inclusão de Identity exige migração específica e revisão do esquema.

## Situação do desenvolvimento

- [x] Estrutura de front-end em HTML, CSS e JavaScript proposta.
- [x] Modelos e organização de API definidos.
- [x] Catálogo de sete serviços definido no `AppDbContext` compartilhado.
- [ ] Confirmar build e testes no repositório publicado.
- [ ] Confirmar migrations aplicadas no banco local.
- [ ] Finalizar cadastro e autenticação com Identity.
- [ ] Implementar autorização por perfis.
- [ ] Criar painel administrativo.
- [ ] Implementar testes automatizados e políticas de privacidade.

Os itens marcados como concluídos indicam artefatos descritos ou apresentados durante o desenvolvimento, não validação de implantação em produção.

## Segurança e privacidade

O sistema pode tratar dados pessoais e informações relacionadas a serviços de saúde. Antes de disponibilizá-lo ao público:

- Restrinja acesso a cadastros e solicitações por autenticação e autorização.
- Utilize HTTPS e proteja credenciais e segredos fora do repositório.
- Não publique bancos `.db`, arquivos de ambiente com segredos ou dados reais de pacientes.
- Defina base legal, aviso de privacidade, retenção e procedimentos de atendimento a titulares de dados.
- Valide habilitação e registro dos profissionais e os requisitos para cada serviço.
- Revise controles de segurança, logs, backup e recuperação.

## Próximas etapas

1. Concluir Identity e testes de registro/login.
2. Aplicar e validar migrations.
3. Integrar os formulários do `script.js` à API.
4. Implementar autorização por perfil.
5. Criar testes e preparar implantação segura.

## Autoria e repositório

Desenvolvimento do projeto: **Raissa Mara** (identificação baseada no endereço do repositório informado).

Repositório de referência: https://github.com/RaissaMara/ProjetoAcompanhamento

## Documentação complementar

- [Guia em PDF](docs/Salvar_Treinamentos_Documentacao.pdf)
- [Documentação do ASP.NET Core](https://learn.microsoft.com/aspnet/core/)
- [Migrations do Entity Framework Core](https://learn.microsoft.com/ef/core/managing-schemas/migrations/)

> **Licença:** ainda não informada. Não presuma uma licença de código aberto sem adicionar um arquivo `LICENSE` adequado.
