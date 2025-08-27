# Sistema Solar 3D

Um projeto interativo de simulação do sistema solar desenvolvido em Unity, apresentando os planetas em suas órbitas com rotação e translação realistas.

## 🌟 Características

- **Visualização 3D completa** do sistema solar com todos os planetas
- **Órbitas realistas** baseadas nas proporções astronômicas
- **Rotação e translação** dos planetas com velocidades proporcionais
- **Texturas detalhadas** para cada planeta
- **Controles de câmera** para exploração livre do espaço
- **Interface interativa** com informações dos planetas
- **Iluminação dinâmica** simulando a luz solar

## 🎮 Controles

- **Mouse**: Rotacionar a câmera ao redor do sistema
- **Scroll do Mouse**: Zoom in/out
- **WASD**: Movimentar a câmera
- **Clique nos planetas**: Visualizar informações detalhadas
- **Espaço**: Pausar/retomar a simulação
- **R**: Resetar posição da câmera

## 🛠️ Tecnologias Utilizadas

- **Unity 2022.3 LTS** ou superior
- **C#** para scripts de controle
- **Universal Render Pipeline (URP)** para renderização otimizada
- **ProBuilder** para modelagem de objetos espaciais
- **Cinemachine** para controle de câmeras suaves

## 📋 Requisitos do Sistema

### Mínimos
- Unity 2021.3 ou superior
- 4GB RAM
- Placa de vídeo com suporte a DirectX 11
- 2GB de espaço em disco

### Recomendados
- Unity 2022.3 LTS
- 8GB RAM
- Placa de vídeo dedicada
- 4GB de espaço em disco

## 🚀 Como Executar

1. Clone este repositório:
```bash
git clone https://github.com/seu-usuario/sistema-solar-3d.git
```

2. Abra o projeto no Unity Hub

3. Certifique-se de ter a versão correta do Unity instalada

4. Abra a cena principal: `Assets/Scenes/SolarSystem.unity`

5. Clique em Play para iniciar a simulação

## 📁 Estrutura do Projeto

```
Assets/
├── Scripts/
│   ├── PlanetController.cs
│   ├── CameraController.cs
│   ├── OrbitController.cs
│   └── UIManager.cs
├── Materials/
│   ├── Planets/
│   └── Space/
├── Textures/
│   ├── Earth.jpg
│   ├── Mars.jpg
│   └── ...
├── Scenes/
│   └── SolarSystem.unity
├── Prefabs/
│   └── Planets/
└── Audio/
    └── SpaceAmbience.mp3
```

## 🎯 Funcionalidades Principais

### Sistema de Órbitas
- Cada planeta segue sua órbita elíptica específica
- Velocidades orbitais proporcionais à realidade
- Inclinações orbitais precisas

### Informações Educativas
- Dados científicos de cada planeta
- Comparação de tamanhos e distâncias
- Fatos interessantes sobre o sistema solar

### Controles de Simulação
- Aceleração/desaceleração do tempo
- Pausa da simulação
- Modo de câmera livre e focada

## 🔧 Personalização

Para modificar as características dos planetas, edite os ScriptableObjects em:
`Assets/Data/PlanetData/`

Para ajustar as órbitas, modifique os parâmetros em:
`Assets/Scripts/OrbitController.cs`

## 🐛 Problemas Conhecidos

- Performance pode ser afetada em dispositivos mais antigos
- Algumas texturas podem demorar para carregar na primeira execução

## 📈 Próximas Atualizações

- [ ] Adição de luas para os planetas
- [ ] Sistema de asteroides
- [ ] Modo VR
- [ ] Sons espaciais interativos
- [ ] Trails das órbitas planetárias

## 🤝 Contribuição

Contribuições são bem-vindas! Sinta-se à vontade para:

1. Fazer fork do projeto
2. Criar uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abrir um Pull Request

## 📝 Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.

## 👨‍💻 Autor

**Seu Nome**
- GitHub: [@seu-usuario](https://github.com/seu-usuario)
- LinkedIn: [Seu Perfil](https://linkedin.com/in/seu-perfil)

## 🙏 Agradecimentos

- Texturas planetárias: NASA/JPL
- Modelos 3D: Unity Asset Store
- Inspiração: Amor pela astronomia e educação

---

⭐ Se este projeto te ajudou, considere dar uma estrela no repositório!
