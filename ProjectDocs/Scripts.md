# Каталог скриптов

Все 62 файла из `Folder/Assets/Data/Scripts`. Дополнительные типы указаны в строке файла, где они объявлены. SDK GamePush, код NaughtyAttributes и PathCreator поддерживаются в своих каталогах. В `Assets/Data/Cars/Prometheus/Editor` также есть `PrometeoEditor.cs` с Inspector контроллера Prometeo.

## Запуск, профиль и общие окна

| Скрипт | Назначение |
| --- | --- |
| [Game](../Folder/Assets/Data/Scripts/Game.cs) | Инициализация игры и доступ к общим настройкам и профилю. |
| [GameIniter](../Folder/Assets/Data/Scripts/GameIniter.cs) | Пустая заготовка Start с проверкой Game.Instance. |
| [LoadingScreenView](../Folder/Assets/Data/Scripts/LoadingScreenView.cs) | Прогресс стартового экрана, ожидание Game.Init и вход в гараж. |
| [ApplicationSettings](../Folder/Assets/Data/Scripts/ApplicationSettings.cs) | Конфиг интервала сохранения и имён сцен. Вызывающий код в игровых скриптах не найден. |
| [PlayerProfile](../Folder/Assets/Data/Scripts/PlayerProfile.cs) | Модель профиля, Wallet, уровни характеристик и вычисление стоимости улучшений. |
| [SaveAndLoad](../Folder/Assets/Data/Scripts/SaveAndLoad.cs) | JSON профиля на диске в Editor и синхронизация через GamePush в сборке. |
| [SettingsView](../Folder/Assets/Data/Scripts/SettingsView.cs) | Окно звука, графики и языка. В том же файле сериализуемая модель Settings. |
| [OpenSettings](../Folder/Assets/Data/Scripts/OpenSettings.cs) | Создаёт и инициализирует окно настроек. |
| [CheckHowToPlay](../Folder/Assets/Data/Scripts/CheckHowToPlay.cs) | Открывает обучение в гараже для инициализированного профиля без отметки о просмотре. |
| [HowToPlayView](../Folder/Assets/Data/Scripts/HowToPlayView.cs) | Закрывает окно обучения и помечает его просмотренным в профиле в памяти. |
| [OpenVK](../Folder/Assets/Data/Scripts/OpenVK.cs) | Открывает внешнюю ссылку VK. |
| [SoundPlayer](../Folder/Assets/Data/Scripts/SoundPlayer.cs) | Музыка, AudioMixer, реакция на рекламу и класс SceneNames. |

## Гараж, конфиги и локализация

| Скрипт | Назначение |
| --- | --- |
| [CarShower](../Folder/Assets/Data/Scripts/Visual/StartScene/CarShower.cs) | Создаёт модели для предпросмотра в гараже и переключает выбранный автомобиль. |
| [SelectCarView](../Folder/Assets/Data/Scripts/Visual/StartScene/SelectCarView.cs) | Состояние кнопок владения, покупка автомобиля, переход к улучшениям или трассам. |
| [CarUpgradeView](../Folder/Assets/Data/Scripts/Visual/StartScene/CarUpgradeView.cs) | Создаёт карточки характеристик выбранного автомобиля. |
| [UpgradeCardView](../Folder/Assets/Data/Scripts/Visual/StartScene/UpgradeCardView.cs) | Показывает иконку, уровни и цену, инициирует улучшение. |
| [ChooseMapSelectView](../Folder/Assets/Data/Scripts/Visual/StartScene/ChooseMapSelectView.cs) | Горизонтальный выбор карт, покупка и запуск заезда с настройками выбранной трассы. |
| [MapRaceView](../Folder/Assets/Data/Scripts/Visual/StartScene/MapRaceView.cs) | Устанавливает изображение карточки трассы. |
| [WalletView](../Folder/Assets/Data/Scripts/Visual/StartScene/WalletView.cs) | Баланс, доступность rewarded-рекламы и начисление её награды. |
| [Shop](../Folder/Assets/Data/Scripts/Shops/Shop.cs) | Базовый Shop и реализации CarShop и MapShop для покупок за игровую валюту. |
| [GameConfig](../Folder/Assets/Data/Scripts/ScriptableObjects/GameConfig.cs) | Каталоги машин, трасс, сегментов, UI, иконок и skybox. |
| [SoundsConfig](../Folder/Assets/Data/Scripts/ScriptableObjects/SoundsConfig.cs) | Трек меню и случайный выбор из списка музыки заезда. |
| [StatsConfig](../Folder/Assets/Data/Scripts/ScriptableObjects/StatsConfig.cs) | Импорт и поиск цен, бонусов, параметров машин, наград и порогов заезда. |
| [StatsSettings](../Folder/Assets/Data/Scripts/ScriptableObjects/StatsSettings.cs) | Пустой тип ScriptableObject. |
| [GoogleDocsDownloader](../Folder/Assets/Data/Scripts/DOWNLOADER/GoogleDocsDownloader.cs) | Скачивает CSV и преобразует его в массивы, словари или JSON для импорта. |
| [Localization](../Folder/Assets/Data/Scripts/Localization/Localization.cs) | Доступ к переводам, текущий язык и событие его смены. |
| [LocalizationConfig](../Folder/Assets/Data/Scripts/Localization/LocalizationConfig.cs) | Индекс ключей, сериализованные переводы, импорт и диагностика пропусков. |
| [LocalizationTMProTextUI](../Folder/Assets/Data/Scripts/Localization/LocalizationTMProTextUI.cs) | Привязка ключа к TextMeshPro и обёртка LocalizedString. |
| [LocalizationCollector](../Folder/Assets/Data/Scripts/Localization/LocalizationCollector.cs) | Альтернативный сборщик переводов и классы коллекций. Основной интерфейс использует Localization. |

## Машина, трасса и режимы

| Скрипт | Назначение |
| --- | --- |
| [PrometeoCarController](../Folder/Assets/Data/Scripts/CarController/PrometeoCarController.cs) | Адаптированный контроллер Prometeo. Физика колёс, ввод, дрифт, звук и визуальные эффекты. |
| [PrometeoTouchInput](../Folder/Assets/Data/Scripts/CarController/PrometeoTouchInput.cs) | Хранит состояние нажатия кнопки через ButtonDown и ButtonUp. |
| [TouchInputView](../Folder/Assets/Data/Scripts/CarController/TouchInputView.cs) | Объединяет ссылки на мобильные кнопки управления машиной. |
| [CameraFollow](../Folder/Assets/Data/Scripts/CarController/CameraFollow.cs) | Камера следует за автомобилем и плавно обновляет позицию. |
| [CarSettings](../Folder/Assets/Data/Scripts/Race/CarSettings.cs) | Пустой файл. Используемый тип CarSettings объявлен в StatsConfig.cs. |
| [Race](../Folder/Assets/Data/Scripts/Race/Race.cs) | Передача общего объекта настроек заезда между сценами. |
| [RaceController](../Folder/Assets/Data/Scripts/Race/RaceController.cs) | Правила прохождения, пауза, финиш, начисление награды и фабрика двух режимов. |
| [TrackSaveAndLoad](../Folder/Assets/Data/Scripts/TracksInfo/TrackSaveAndLoad.cs) | Выгрузка трассы в JSON, загрузка геометрии, чекпоинтов, машины и HUD. |
| [TrackPart](../Folder/Assets/Data/Scripts/TracksInfo/TrackPart.cs) | ID части трассы и перенос Transform в DTO. Включает TrackFullInfo, SavableTransform и CollidersCheckers. |
| [TrackWay](../Folder/Assets/Data/Scripts/TracksInfo/TrackWay.cs) | Пронумерованный trigger-чекпоинт и событие касания автомобилем. |
| [TreeRotator](../Folder/Assets/Data/Scripts/TracksInfo/TreeRotator.cs) | Вспомогательный инструмент поворота объектов окружения. |

## HUD и экран результата

| Скрипт | Назначение |
| --- | --- |
| [RaceUIComponent](../Folder/Assets/Data/Scripts/Visual/RaceUIComponents/RaceUIComponent.cs) | Базовый контракт Init для компонентов HUD. |
| [StartRace](../Folder/Assets/Data/Scripts/Visual/RaceUIComponents/StartRace.cs) | Обратный отсчёт и запуск гонки. |
| [TimerRaceComponent](../Folder/Assets/Data/Scripts/Visual/RaceUIComponents/TimerRaceComponent.cs) | Показывает текущее время гонки. |
| [LapsUIComponent](../Folder/Assets/Data/Scripts/Visual/RaceUIComponents/LapsUIComponent.cs) | Показывает число кругов и реагирует на их прохождение в обоих режимах. |
| [DriftPointsShowComponent](../Folder/Assets/Data/Scripts/Visual/RaceUIComponents/DriftPointsShowComponent.cs) | Показывает очки по событию DriftRaceController. |
| [SpeedometrUIComponent](../Folder/Assets/Data/Scripts/Visual/RaceUIComponents/SpeedometrUIComponent.cs) | Обновляет показание скорости по событию машины. |
| [WrongWayUIComponent](../Folder/Assets/Data/Scripts/Visual/RaceUIComponents/WrongWayUIComponent.cs) | Переключает предупреждение о направлении. |
| [PauseButtonUIComponent](../Folder/Assets/Data/Scripts/Visual/RaceUIComponents/PauseButtonUIComponent.cs) | Кнопка паузы и обновление её состояния. |
| [PauseUIComponent](../Folder/Assets/Data/Scripts/Visual/RaceUIComponents/PauseUIComponent.cs) | Меню паузы с продолжением, рестартом и выходом. |
| [FinishCanvas](../Folder/Assets/Data/Scripts/Visual/RaceUIComponents/FinishCanvas.cs) | Показывает время или очки и заработанную валюту. |
| [RewardView](../Folder/Assets/Data/Scripts/Visual/RaceUIComponents/RewardView.cs) | Вид иконки и текста награды или цены. |
| [RewardAfterRace](../Folder/Assets/Data/Scripts/Rewards/RewardAfterRace.cs) | Выбирает множитель по шкале и начисляет дополнительную валюту. |
| [RewardAfterRaceView](../Folder/Assets/Data/Scripts/Rewards/RewardAfterRaceView.cs) | Анимирует шкалу множителя и обрабатывает callback rewarded-рекламы. |

## Реклама, отзывы и результаты

| Скрипт | Назначение |
| --- | --- |
| [AdBlockView](../Folder/Assets/Data/Scripts/AdBlockView.cs) | Вручную показывает и скрывает элементы окна. Ветка проверки блокировщика в Awake пуста. |
| [AdLoaderShower](../Folder/Assets/Data/Scripts/AdLoaderShower.cs) | Вращает индикатор загрузки рекламы. |
| [AdRewarder](../Folder/Assets/Data/Scripts/AdRewarder.cs) | Запускает rewarded-рекламу с единым индикатором и хранит время последнего полноэкранного показа. |
| [AdShowerGarage](../Folder/Assets/Data/Scripts/AdShowerGarage.cs) | Запрашивает полноэкранную рекламу при входе в гараж после интервала 180 секунд игрового времени. |
| [RateGame](../Folder/Assets/Data/Scripts/RateGame/RateGame.cs) | Хранит флаг отзыва и запрашивает окно платформы после выхода с трассы. |
| [RateWindow](../Folder/Assets/Data/Scripts/RateGame/RateWindow.cs) | Окно запроса отзыва с подтверждением и закрытием. |
| [LeaderboardController](../Folder/Assets/Data/Scripts/Leaderboard/LeaderboardController.cs) | Записывает результат и подключает загрузку рейтинга GamePush. |
| [LeaderboardView](../Folder/Assets/Data/Scripts/Leaderboard/View/LeaderboardView.cs) | Создаёт и обновляет карточки рейтинга, освобождает контроллер при уничтожении. |
| [LeaderboardPlayerView](../Folder/Assets/Data/Scripts/Leaderboard/View/LeaderboardPlayerView.cs) | Заполняет строку рейтинга данными игрока. |
