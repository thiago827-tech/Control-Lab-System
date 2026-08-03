# 📚 Control Lab System — CLS

![C#](https://img.shields.io/badge/C%23-.NET-purple)
![SQLite](https://img.shields.io/badge/Database-SQLite-blue)
![Status](https://img.shields.io/badge/status-em%20desenvolvimento-yellow)
![Platform](https://img.shields.io/badge/platform-Windows-lightgrey)
![Architecture](https://img.shields.io/badge/architecture-client--server-orange)
![Network](https://img.shields.io/badge/network-TCP%2FUDP-darkgreen)
![License](https://img.shields.io/badge/license-educacional-blue)
![Remote Monitoring](https://img.shields.io/badge/feature-remote_monitoring-success)
![WinForms](https://img.shields.io/badge/UI-WinForms-512BD4)

#⚠️ATENÇÃO: O conteúdo à seguir foi migrado para este repositório, por fins de perda de conteúdo no anterior⚠️.

O presente repositório contém o projeto **Control Lab System (CLS)**, um sistema criado com finalidade acadêmica para **gerenciamento, monitoramento e controle de laboratórios de informática em ambiente educacional**.

Este sistema foi idealizado como projeto de TCC, unindo conceitos de **redes de computadores, comunicação cliente-servidor, banco de dados, monitoramento remoto e administração de ambientes laboratoriais**, tendo como principal objetivo auxiliar docentes no gerenciamento de salas computacionais de maneira centralizada, organizada e funcional.

---

# 📌 Sobre o Projeto

O **CLS** é composto por dois módulos principais:

| Aplicação | Função |
|-----------|--------|
| **AppProfessor** | Servidor responsável pelo gerenciamento do laboratório |
| **AppAluno** | Cliente executado nas máquinas dos estudantes |

A comunicação entre os módulos ocorre por meio de protocolos de rede, permitindo que o professor exerça controle e supervisão sobre as máquinas conectadas ao laboratório selecionado.

---

# 🧠 Objetivos do Sistema

O projeto possui como propósitos fundamentais:

- Centralizar o gerenciamento de laboratórios escolares.
- Facilitar o controle de máquinas em ambiente educacional, melhorando o ensino.
- Aplicar conceitos de redes e comunicação distribuída.
- Consolidar conhecimentos em desenvolvimento desktop com C#.
- Integrar banco de dados em rede local para gerenciamento de máquinas e usuários.
- Simular um ambiente real de administração laboratorial.

---

# ⚙️ Funcionalidades do sistema

- 🔐 Sistema de autenticação para professores.
- 🖥️ Gerenciamento de laboratórios de informática.
- 📡 Comunicação em rede utilizando TCP e UDP. 
- 🚫 Bloqueio e desbloqueio das máquinas-cliente.
- 📂 Envio de arquivos para os computadores conectados.
- 📥 Recolhimento de atividades.
- 📷 Monitoramento das máquinas-cliente.
- 📷 Transmissão da tela do professor.
- 🧾 Sistema de identificação de máquinas por laboratório.
- 🧾 Sistema de registro de máquinas via rede ou MAC.
- 🗄️ Integração com banco de dados SQLite.
- 🧠 Projeto pronto para atualizações e implementação de funcionalidades futuras.

---

# 🛠️ Tecnologias Utilizadas

| Tecnologia | Finalidade |
|-----------|-------------|
| **C#** | Linguagem principal do sistema |
| **Windows Forms** | Interface gráfica desktop |
| **SQLite** | Banco de dados local |
| **TCP/UDP Sockets** | Comunicação entre aplicações |
| **.NET Framework** | Plataforma de desenvolvimento |
| **Visual Studio** | Ambiente de desenvolvimento |
| **NDI Tools** | Componente para transmissão de tela |

---

# 🗂️ Estrutura do Projeto

```txt
Control-Lab-System---CLS/
│
├── AppProfessor/   → Aplicação principal do professor (servidor)
├── AppAluno/       → Aplicação cliente executada nos computadores dos alunos
├── images/         → Imagens do projeto, como tela de bloqueio
└── database_cls.db → Banco de dados SQLite
```

---

# 🌐 Arquitetura do Sistema

O CLS é baseado em uma arquitetura **cliente-servidor**, na qual:

- O **AppProfessor** atua como servidor e centro de gerenciamento de todo o sistema.
- O **AppAluno** conecta-se ao servidor e aguarda comandos
- A comunicação ocorre por meio de conexões TCP e descoberta via UDP
- O banco SQLite armazena informações de usuários, laboratórios e máquinas autorizadas.

---

# 🚀 Como Executar o Projeto

## Pré-requisitos

- Visual Studio
- .NET Framework compatível (recomendável 4.8)
- SQLite instalado/configurado
- Ambiente Windows
- NDI Tools

---

## Execução

1. Clone o repositório:

```bash
git clone https://github.com/thiago827-tech/Control-Lab-System---CLS.git
```

2. Abra a solução no Visual Studio
3. Compile os projetos:
- `AppProfessor`
- `AppAluno`
4. Execute inicialmente o módulo do professor, para que atue como servidor
5. Em seguida, execute os clientes nas máquinas desejadas
6. Cadastre as máquinas através do MAC ou via busca automática na rede.

- ❗NOTA: As máquinas devem se enxergar na rede.
---

# 🧪 Finalidade Acadêmica

Este projeto foi desenvolvido para fins acadêmicos e educacionais, representando uma etapa significativa no aprofundamento de conhecimentos relacionados a:

- Desenvolvimento desktop
- Estruturas cliente-servidor
- Redes de computadores
- Banco de dados
- Organização de sistemas distribuídos
- Engenharia e arquitetura de software

O sistema foi concebido não apenas como exercício técnico, mas como uma proposta funcional voltada à administração de laboratórios computacionais em instituições de ensino.

---

# 🔮 Possíveis Melhorias Futuras

Possíveis expansões para o sistema:

- Controle remoto completo da área de trabalho
- Dashboard administrativo avançado
- Criptografia da comunicação em rede
- Registro de logs e auditoria
- Sistema multiusuário mais robusto
- Integração com autenticação institucional
- Melhorias visuais e modernização da interface

---

# 👥 Autoria

Projeto desenvolvido como Trabalho de Conclusão de Curso, voltado ao estudo, aplicação prática de conceitos de desenvolvimento, comunicação em rede e melhoria de ensino em laboratórios de informática.

---

# 📜 Licença

Projeto desenvolvido com finalidade educacional.
