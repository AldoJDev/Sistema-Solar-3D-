# Sistema Solar 3D Interativo

Um projeto de simulação de um sistema solar em 3D desenvolvido em Unity, focado na exploração interativa. Os usuários podem navegar pelos planetas, observar suas órbitas e desfrutar de uma trilha sonora única para cada corpo celeste.

## 🚀 Funcionalidades Principais

- **Visualização 3D Realista**: Modelos e texturas detalhadas dos planetas do nosso sistema solar.
- **Órbitas Planetárias**: Simulação precisa dos movimentos de translação dos planetas ao redor do Sol.
- **Câmera Interativa**: A câmera foca dinamicamente no planeta clicado, permitindo uma inspeção mais próxima.
- **Trilha Sonora Exclusiva**: Cada planeta possui sua própria música ambiente, que é reproduzida ao ser selecionado, criando uma experiência auditiva única.
- **Imersão**: Projetado para proporcionar uma experiência educativa e relaxante na exploração espacial.

## 🕹️ Como Usar

### Pré-requisitos
- Unity Hub (versão 2022.3.x LTS ou superior recomendada)
- Computador com capacidade para rodar aplicativos Unity 3D.

### Instalando e Rodando o Projeto

1. **Clone o Repositório:**
   ```bash
   git clone https://github.com/AldoJDev/Sistema-Solar-3D-.git
   ```

2. **Abra no Unity:**
   - Abra o Unity Hub.
   - Clique em Add e navegue até a pasta onde você clonou o projeto.
   - Selecione a pasta raiz do projeto (aquela que contém as pastas Assets, ProjectSettings, etc.).
   - O Unity Hub irá abrir o projeto na versão do Unity que ele foi criado (ou solicitará que você instale a versão correta).

3. **Explore o Sistema Solar:**
   - No Unity Editor, abra a cena principal (geralmente localizada em `Assets/Scenes/MainScene.unity`).
   - Pressione o botão Play no editor para iniciar a simulação.
   - Clique em qualquer planeta para que a câmera se aproxime e foque nele, e para que sua música ambiente comece a tocar.
   - Clique em outros planetas para mudar o foco e a música.

## 🛠️ Tecnologias Utilizadas

- **Unity 3D**: Motor de jogo principal.
- **C#**: Linguagem de programação para os scripts.

## 📜 Estrutura dos Scripts Principais

Os scripts C# são a base da interatividade do projeto:

- **LookAtTarget.cs**: Controla a rotação da câmera para sempre apontar para um target específico (o planeta selecionado).
- **ChangeLookAtTarget.cs**: Anexado a cada planeta, este script detecta cliques do mouse. Ao ser clicado, ele define o planeta atual como o novo target da câmera e gerencia a reprodução da música.
- **RotateAround.cs**: Gerencia o movimento de translação dos planetas ao redor de um ponto central (normalmente o Sol), com uma velocidade configurável.
- **PlanetAudioController.cs**: Componente adicionado a cada planeta. Gerencia o AudioSource individual de cada planeta, reproduzindo ou parando sua música específica sob demanda.


## 🤝 Contribuições

Contribuições são bem-vindas! Se você quiser melhorar este projeto:

1. Faça um fork do projeto.
2. Crie uma nova branch (`git checkout -b feature/IncrivelNovaFuncionalidade`).
3. Faça suas alterações e commit (`git commit -m 'Adiciona funcionalidade incrível'`).
4. Envie suas alterações para o fork (`git push origin feature/IncrivelNovaFuncionalidade`).
5. Abra um Pull Request.

## 📄 Licença

Este projeto está licenciado sob a Licença MIT - veja o arquivo LICENSE para detalhes.

---

