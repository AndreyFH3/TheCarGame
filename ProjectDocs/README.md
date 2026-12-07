# TheCarGame

TheCarGame — одиночная аркадная гонка для браузера. Игрок выбирает и улучшает машину в гараже, открывает трассы за игровую валюту и зарабатывает её в заездах на время и на очки дрифта.

- [Игровые системы и потоки данных](Systems.md)
- [Каталог скриптов](Scripts.md)
- [Заметки для сопровождения](Maintenance.md)

## Как открыть проект

1. Клонируйте репозиторий с Git LFS и выполните `git lfs pull` в корне клона. В Unity Hub добавьте папку `Folder/`, в которой лежат `Assets`, `Packages` и `ProjectSettings`.
2. Используйте Unity **6000.5.1f1** из [ProjectVersion.txt](../Folder/ProjectSettings/ProjectVersion.txt). Для браузерной сборки установите модуль WebGL Build Support. При первом открытии дождитесь импорта ресурсов и разрешения пакетов. NuGetForUnity подключён из Git в [manifest.json](../Folder/Packages/manifest.json), а список NuGet-пакетов хранится в [packages.config](../Folder/Assets/packages.config).
3. В Editor откройте [StartScene.unity](../Folder/Assets/Data/Scenes/StartScene.unity) и нажмите Play. Ожидаемый маршрут для ручной проверки — стартовый экран, гараж, выбор трассы, заезд и экран результата. Управление на клавиатуре — **W/S** для газа и заднего хода, **A/D** для поворота, **Space** для ручника. Мобильное управление использует кнопки Canvas.
4. Для WebGL проверьте шаблон **GamePush** в Player Settings. Платформенные настройки лежат в `Assets/GP_PlatformSettings.asset` и SDK под `Assets/Plugins/GamePush`. Для публикации форка используйте собственный проект GamePush и настройте в нём поле игрока `Account`. Рекламу, отзывы и сохранение проверяйте в целевом браузерном окружении.

## Где искать данные

| Путь относительно `Folder/` | Содержимое |
| --- | --- |
| `Assets/Data/Scripts` | Игровой C# и инструменты импорта |
| `Assets/Data/Scenes` | Три сцены сборки |
| `Assets/Data/Prefabs`, `Assets/Data/Cars` | Префабы UI, трасс и автомобилей, модели и материалы |
| `Assets/Resources` | `GameConfig`, `StatsConfig`, `SoundsConfig`, `LocalizationConfig` |
| `Assets/Data/Mapsinfos` | JSON трасс, на которые ссылается `GameConfig` |
| `Assets/PlayerProfile.json` | Локальный файл профиля Editor |
| `Assets/Plugins/GamePush`, `Assets/WebGLTemplates/GamePush` | Платформенный SDK и шаблон HTML/JS |
| `Assets/NaughtyAttributes`, `Assets/PathCreator`, `Assets/TextMesh Pro` | Импортированные инструменты и ресурсы |

Описание сверено по C#, настройкам и сериализованным сценам. Запуск Editor и WebGL в рамках подготовки документации не проверялся.
