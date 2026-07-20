# Cafe Management Game Boilerplate - Phase 1

Base reutilizavel para jogos 2D de gerenciamento, criada para Unity 6 LTS e o novo Input System. Ao abrir o projeto pela primeira vez, aguarde a compilacao: o gerador cria os ScriptableObjects, os tres prefabs e a cena `Assets/Scenes/Cafe.unity`. Abra a cena e pressione Play.

## Estrutura

- `Assets/Scripts/Core`: contratos, configuracoes, `GameManager` e A* em grade.
- `Assets/Scripts/Input`: leitura desacoplada do Input System e eventos de input.
- `Assets/Scripts/Interaction`: selecao e base comum dos objetos interagiveis.
- `Assets/Scripts/Player`: controlador de intencao e locomocao por `Rigidbody2D`.
- `Assets/Scripts/Managers`: carregamento de cenas e camera.
- `Assets/Scripts/Utilities`: estruturas reutilizaveis sem dependencia da jogabilidade.
- `Assets/Editor`: gerador idempotente da cena, prefabs e configuracoes.
- `Assets/Input`: action map de mouse e teclado.

## Arquitetura

`InputManager` publica eventos e nao conhece o player. `SelectionManager` converte um clique em destino ou `Interactable` e conversa somente com `IDestinationReceiver`. `PlayerController` guarda a intencao, enquanto `ClickToMove` solicita um caminho a `IPathfinder` e movimenta o `Rigidbody2D`. Ao chegar ao ponto de interacao, o controller valida alcance e chama `Interact()`.

O `GridPathfinder` oferece A* compartilhavel e sem estado por agente. Isso permite dezenas de NPCs usando a mesma grade logica. Velocidade, alcance, dimensoes da grade, raio do agente, camadas e camera ficam em ScriptableObjects dentro de `Assets/Settings`.

## Novo objeto interagivel

1. Crie uma classe que herde de `Interactable` e implemente `Interact()`.
2. Adicione um `Collider2D` e coloque o objeto na layer `Interactable` (indice 8 nesta fase).
3. Opcionalmente associe um `SpriteRenderer` para highlight e um filho como ponto de interacao.
4. Transforme o objeto em prefab. Movimento, validacao, highlight e selecao ja sao reutilizados.

`DebugInteractable` serve como exemplo e recebe a mensagem pelo Inspector.

## Nova cena

Crie a cena com um collider de chao na layer `Walkable` (indice 6), obstaculos nas layers configuradas e uma instancia do prefab Player. Adicione camera e um objeto de sistemas com `InputManager`, `GridPathfinder`, `SelectionManager`, `SceneLoader` e `GameManager`, associando as referencias pelo Inspector. Inclua a cena em Build Settings.

Para reconstruir a entrega da Fase 1, use `Cafe Game > Regenerate Phase 1 Content`. O gerador e somente de autoria; o jogo em runtime nao depende dele.

## Controles

- Mouse esquerdo no chao: caminhar ate o ponto.
- Mouse esquerdo em CoffeeMachine ou Counter: caminhar e interagir.
- Escape: registra `Pause Requested` no Console.

Nenhum asset pago ou pacote externo e necessario.
