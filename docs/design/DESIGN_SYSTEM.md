# Eclipse SC — дизайн-система

## Цель
Создать узнаваемый, спокойный и современный интерфейс системной утилиты: высокая читаемость, понятная иерархия, предсказуемые состояния и отсутствие визуального шума. Референсы — CCleaner, Advanced SystemCare и другие продукты категории; заимствуем общие UX-паттерны, но не копируем фирменный интерфейс, графику, тексты или композиции.

## Принципы
- Function first: данные о состоянии системы и доступные действия важнее декоративных элементов.
- Clear status: Healthy, Attention, Critical, Scanning, Completed и Failed различаются не только цветом, но и текстом/иконографикой.
- Safe actions: потенциально разрушительные действия визуально отделены от просмотра и анализа.
- Consistency: единые spacing, typography, radius, elevation, icon sizes и control states.
- Accessibility: контраст, масштабирование DPI, клавиатурная навигация, focus indicators, screen-reader labels и reduced motion.
- Responsive desktop: корректное поведение при изменении размера окна и масштаба Windows.

## Направление визуального языка
Предварительное направление — тёмная графитовая основа с нейтральными поверхностями и сдержанным акцентным цветом Eclipse. Цвета и логотип не закреплять до отдельного UI concept review. Обязательно предусмотреть светлую тему, если она не усложняет доступность и поддержку.

## Состав дизайн-системы
- Design tokens: color, typography, spacing, sizing, radius, elevation, motion.
- Shell: sidebar/navigation, title bar, page header, content region, status/footer.
- Components: buttons, cards, status indicators, progress, charts, tables, dialogs, tooltips, empty/loading/error states.
- 1.0.0 feature patterns: dashboard cards, system status, startup entry list, operation result, history and settings.
- Cleaner scan progress, cleanup review list and destructive confirmation patterns are future-only; they must not be presented as implemented or included in 1.0.0.
- Iconography: один согласованный набор; не смешивать случайные стили.
- Assets: только зарегистрированные файлы с подтверждёнными правами использования.

## Реализация
Дизайн-токены хранятся централизованно в WPF ResourceDictionaries. Не дублировать значения цветов и отступов в отдельных View. Компоненты оформляются как переиспользуемые Styles/Templates/Controls там, где это оправдано. Не создавать собственную библиотеку контролов до появления повторяемой потребности.

## Процесс
1. Составить moodboard и сравнить 2–3 визуальных направления.
2. Выбрать лицензированные шрифты, иконки и иллюстрации.
3. Подготовить ключевые экраны и состояния в дизайн-файле.
4. Провести UX/accessibility review.
5. Перенести утверждённые tokens/components в WPF.
6. Сверить реализацию со спецификацией и обновить документацию.

Дизайн-файл не является источником истины для поведения продукта: требования и acceptance criteria остаются в docs/product и feature specs.
