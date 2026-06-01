# Documentação Arquitetural: Sistema ITALM-Flow

## 1. O Problema: O Caos na Gestão de Ativos de TI
Em corporações de médio a grande porte, a área de TI enfrenta um desafio crítico na gestão de seu inventário. Historicamente, o ciclo de vida de equipamentos físicos (Hardware) e contratos de uso lógico (Software/Licenças) são tratados no mesmo escopo, gerando sistemas altamente acoplados, conhecidos como "Sistemas Anêmicos" ou "Objetos Deus". 

Esse acoplamento gera problemas operacionais graves:
* **Regras de Negócio Misturadas:** A tentativa de validar a "data de validade" de um contrato de software da mesma forma que se calcula o "desgaste físico" de um notebook resulta em lógicas condicionais complexas (`if/else` infinitos).
* **Quebra de Invariantes:** Dificuldade em garantir que licenças limitadas não sejam superalocadas, ou que equipamentos em manutenção não sejam atribuídos a novos colaboradores.
* **Fragilidade com Sistemas Externos:** A dependência direta de APIs legadas de Recursos Humanos (RH) faz com que qualquer mudança estrutural no sistema do RH quebre o sistema de gestão da TI.

## 2. A Solução: Abordagem Orientada a Domínio (DDD)
O **ITALM-Flow** (IT Asset Lifecycle Management) surge para resolver essa complexidade dividindo o problema central em fronteiras lógicas muito bem definidas (Bounded Contexts), garantindo o total desacoplamento estrutural. Utilizando C# e as melhores práticas do SOLID e GRASP, o sistema encapsula as regras de negócio ricas dentro das próprias entidades, impedindo transições de estado inválidas e orquestrando integrações externas de forma blindada.

## 3. Mapa de Contextos (Context Map)
A arquitetura do ITALM-Flow foi desenhada com total autonomia entre seus domínios, optando estrategicamente por **não utilizar um Shared Kernel** entre as equipes internas para garantir evolução independente (Zero Acoplamento).

![Modelagem Estratégica e Context Map do ITALM-Flow](![Modelagem Estratégica e Context Map do ITALM-Flow](https://raw.githubusercontent.com/GabrielThales/ITALM/main/docs/diagrama-contexto.jpg))
> **Figura 1: Modelagem Estratégica e Mapa de Contextos do ITALM-Flow**
> *O diagrama ilustra a arquitetura orientada a domínio adotada no sistema. À direita, o Context Map demonstra a separação do Core Domain em dois Bounded Contexts autônomos (Hardware e Software), ambos integrados a um subdomínio genérico externo (Sistema RH) por meio de camadas anticorrupção (ACL). À esquerda, o detalhamento tático evidencia o isolamento estrutural: a ausência de um "Shared Kernel" permite que cada contexto possua sua própria entidade local focada (`UsuarioParaHardware` e `UsuarioParaLicenca`). Destaca-se também o uso de herança e polimorfismo na abstração do Hardware, garantindo que especialistas possuam comportamentos próprios enquanto respeitam o limite transacional da raiz de agregação.*

* **Bounded Context de Gestão de Hardware (Core Domain):** Focado estritamente no ciclo de vida físico, especificações técnicas, alocação logística e políticas de obsolescência de equipamentos corporativos (Notebooks, Monitores, etc.).
* **Bounded Context de Gestão de Software (Core Domain):** Focado exclusivamente no mundo lógico. Gerencia contratos (perpétuos ou assinaturas), vencimentos e garante o limite rigoroso de assentos (seats) por licença.
* **Contexto Externo de RH (Generic Subdomain):** Sistema de terceiros (ex: TOTVS, SAP) que detém a verdade sobre os dados dos colaboradores.
* **Integração (Anti-Corruption Layer - ACL):** Padrão utilizado para traduzir e proteger os contextos de Hardware e Software das mudanças da API do RH. O domínio de Hardware exige dados logísticos (Departamento), enquanto o de Software exige dados lógicos (E-mail Corporativo). A ACL garante que cada contexto receba apenas o modelo limpo que lhe interessa.

## 4. Storytelling do Domínio (A Modelagem na Prática)

Imagine que a empresa acabou de comprar um lote de equipamentos e assinar um novo contrato da Microsoft. Como o ITALM-Flow reage?

**No Mundo do Hardware:**
Não criamos um "Ativo" genérico. Nós chamamos as nossas **Factories** (Fábricas de Domínio), como a `ComputadorFactory` e a `MonitorFactory`. Elas garantem que um Notebook não nasça sem um processador, encapsulando esses dados no **Value Object** `EspecificacoesComputador`. 
Uma vez que a entidade `Notebook` (que herda da nossa raiz de agregação abstrata `Hardware`) é instanciada, ela passa a gerenciar seu próprio estado. Se a TI tentar entregar esse notebook para um usuário, o método `Alocar()` fará as validações de transição de status (Disponível -> Em Uso). 
Com o passar dos anos, o equipamento envelhece. Para não engessar a entidade com regras temporais, injetamos uma **Policy** (Padrão Strategy), como a `PoliticaObsolescenciaNotebook`, que avalia as datas do Value Object `DetalhesAquisicao` e decreta se o hardware virou sucata, ativando o polimorfismo.

**No Mundo do Software:**
Em paralelo, a `LicencaFactory` é acionada para registrar o pacote Office 365. Ela encapsula a complexidade do `DetalhesContrato`. A raiz de agregação `Licenca` nasce protegendo rigorosamente a sua lista de usuários alocados.
Quando a TI precisa atribuir essa licença a um novo desenvolvedor, o **Domain Service** (`ServicoAlocacaoLicenca`) entra em cena. Ele não confia cegamente no ID do usuário. Primeiro, ele bate na porta da **Camada Anti-Corrupção (ACL)**, que vai até o confuso sistema do RH, traduz os dados e devolve um `UsuarioParaLicenca` limpo. Só com a existência confirmada é que a licença chama o método `AlocarAssento()`, que, por sua vez, bloqueará a ação imediatamente se a cota máxima já tiver sido atingida.

## 5. Premissas para o TDD (Test Driven Development)
O desenvolvimento foi guiado por testes unitários utilizando o framework **xUnit** com foco na verificação do comportamento das Raízes de Agregação, seguindo a estrutura Arrange, Act, Assert (AAA). 

As premissas para a cobertura de testes foram:
1.  **Testes de Transição de Estado e Invariantes:** Foco massivo em testes negativos (caminho triste) para provar que o domínio não permite alocar um hardware obsoleto ou ultrapassar o limite de assentos de uma licença (lançando `InvalidOperationException`).
2.  **Isolamento de Infraestrutura:** Testes de orquestração no Domain Service utilizando a biblioteca **Moq** para simular (mockar) o comportamento da interface `IIntegracaoRhParaSoftwareAcl`, provando que a lógica de negócio do ITALM-Flow funciona perfeitamente sem precisar subir o sistema de RH real.

---

## 6. Mapeamento das Rubricas Acadêmicas

Para facilitar a avaliação, abaixo está o mapeamento exato de onde os requisitos arquiteturais exigidos foram aplicados no código-fonte:

* **Integração de Bounded Contexts (ACL e Mapas):**
    * *Onde está:* Arquivos `IIntegracaoRhParaHardwareAcl.cs` e `IIntegracaoRhParaSoftwareAcl.cs`.
    * *Justificativa:* Implementação de ACLs separadas e modelagem de Entidades Locais (`UsuarioParaHardware` vs `UsuarioParaLicenca`) garantindo total independência estrutural e isolamento contra a infraestrutura legada do RH.
* **Modelagem de Domínio diferenciando Domain Services e Factories:**
    * *Onde está (Factories):* `ComputadorFactory.cs`, `MonitorFactory.cs`, `LicencaFactory.cs`. Ocupam-se apenas da criação válida (Padrão Creator / Alta Coesão).
    * *Onde está (Domain Services):* `ServicoAlocacaoLicenca.cs`. Orquestra múltiplos componentes (ACL e Entidade `Licenca`) para realizar uma operação de negócio ampla.
* **Aplicação de Herança e Polimorfismo:**
    * *Onde está:* Entidade base abstrata `Hardware.cs` e suas classes especialistas (`Notebook.cs`, `Desktop.cs`, `Monitor.cs`).
    * *Justificativa:* O método abstrato `EstaObsoleto()` obriga a implementação do polimorfismo, onde cada especialista injeta sua política correspondente (Strategy Pattern) no momento em que o método polimórfico `Devolver()` da classe base é invocado.
* **Testes Unitários e TDD com Mocks:**
    * *Onde está:* Projetos de teste utilizando `xUnit`. Métodos como `AlocarAssento_DeveLancarExcecao_QuandoExcederLimiteDeAssentos`.
    * *Justificativa:* Auto-verificação rigorosa do estado das entidades e utilização ostensiva do framework `Moq` no teste `ServicoAlocacao_DeveAlocarComSucesso_QuandoUsuarioExistirNoRH` para isolar a Camada Anti-Corrupção.

 ## 7. Glossário da Linguagem Ubíqua (Ubiquitous Language)

Para garantir que não haja ambiguidades de comunicação entre a equipe de desenvolvimento e os especialistas de negócios de TI, o ITALM-Flow adota os seguintes termos padronizados em todos os níveis (documentação, código-fonte e comunicação diária):

### Termos Globais (Core)
* **ITALM (IT Asset Lifecycle Management):** A prática de negócios que gerencia o ciclo de vida completo dos ativos de tecnologia da informação.
* **Usuário / Colaborador:** Indivíduo cadastrado no sistema de RH que é o beneficiário final de um ativo.
* **Alocar (Alocação):** Ação formal de vincular um Ativo (físico ou lógico) a um Usuário.
* **Devolver / Revogar:** Ação formal de desfazer a alocação de um Ativo, tornando-o disponível novamente.

### Bounded Context: Gestão de Hardware
* **Hardware:** Termo que define qualquer equipamento físico rastreável (Notebook, Desktop, Monitor, etc.).
* **Equipamento Próprio:** Hardware comprado e pertencente à empresa. O ciclo de vida é gerido até a obsolescência.
* **Equipamento Alugado (Leasing):** Hardware provido por terceiros. Possui obrigatoriamente uma Data de Devolução contratual.
* **Obsolescência (Obsoleto):** Estado de um hardware que ultrapassou seu tempo de vida útil definido por uma Política (Policy) da empresa, não devendo mais ser alocado a usuários.
* **Manutenção:** Estado temporário de um hardware que apresentou defeito e foi enviado para reparo.
* **Especificações:** Conjunto de características técnicas inseparáveis de um computador (Processador, Memória RAM e Armazenamento).

### Bounded Context: Gestão de Software
* **Licença:** O contrato ou direito de uso de um software adquirido pela empresa.
* **Licença Perpétua:** Software comprado em definitivo (ex: Windows 11). Não possui data de validade de uso.
* **Assinatura (SaaS):** Software contratado como serviço (ex: Office 365). Possui obrigatoriamente uma Data de Expiração.
* **Assento (Seat):** Cada "vaga" individual disponível dentro de uma Licença. A quantidade de assentos define o limite máximo de usuários simultâneos.
* **Expirada:** Status de uma licença do tipo assinatura cuja data atual ultrapassou a data de validade do contrato, bloqueando novas alocações.