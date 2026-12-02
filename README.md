# VR Game

Образовательная VR-игра для Meta Quest 3. Игрок выращивает растения, ведёт лабораторный стол, выполняет заказы и управляет запасами. Проект использует Unity 6.3 LTS.

## Быстрый старт

1. Установите Unity `6000.3.25f1` с Android Build Support, OpenJDK, SDK и NDK.
2. Откройте корень репозитория как Unity project.
3. Запустите стартовую сцену `Assets/_Project/Scenes/Startup.unity`.

Скрипты находят Editor требуемой версии через Unity Hub. Для нестандартной
установки передайте `-UnityEditor 'C:\path\to\Unity.exe'` или задайте переменную
окружения `UNITY_EDITOR`.

Проверки из корня репозитория:

```powershell
pwsh -NoProfile -File scripts/Test-RepositoryPolicy.ps1
pwsh -NoProfile -File scripts/Test-UnitySmoke.ps1
pwsh -NoProfile -File scripts/Test-UnityProject.ps1
pwsh -NoProfile -File scripts/Build-Android.ps1
```

Подробности структуры, зависимостей и проверок описаны в
[`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md).

Полный цикл выращивания: [VR Scenario A](docs/manual/vr32-cultivation-scenario-a.md).

Для игры в редакторе без шлема открой `Startup.unity` и включи
**VR Game → XR-симулятор в Play Mode**. При первом включении Unity импортирует
пример XR Interaction Simulator из установленного пакета XRI.
Запусти Play Mode и щёлкни по окну Game. Управление отображается в панели
симулятора: WASD перемещает выбранное устройство, а клавиши `[` и `]` выбирают контроллер,
правая кнопка мыши включает управление поворотом. Симулятор работает в редакторе Unity.
Чтобы посадить саженец, зажми левую кнопку мыши на выданном пакетике,
перетащи его на почву и отпусти.

## «Оранжерея» для школ и кружков

[Презентация](docs/education/project.pptx), [бизнес-план](docs/education/business-plan.md) и [финансовая модель](docs/education/model.xlsx) описывают учебные смены в теплице и лаборатории. Чтобы попробовать роль руководителя городской научной станции, скачайте комплект и откройте [браузерный MVP](docs/education/mvp/index.html). Для группового занятия есть [сценарий преподавателя](docs/education/lesson.md).
