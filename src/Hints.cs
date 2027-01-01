using System;

namespace PierBuilder
{
    // The line over the panel says either what to do next or what is wrong. The second one is red.
    // Only the first kind is listed here, so a new message is a warning until it is added.
    internal static class Hints
    {
        internal const string Draw="Новый контур: ставьте точки, ЛКМ по первой точке замыкает. Esc — отмена",
            Float="Новый понтон: ставьте точки на воде, ЛКМ по первой точке замыкает. «Дорожка» рисует понтон полосой. Esc — отмена",
            Edit="Клик по грани добавляет точку. Точку двигайте ЛКМ, ПКМ убирает её. Новый контур — кнопка «+».",
            Bend="Точка дорожки двигает весь поворот. С Alt — только себя, и дорожка станет обычным контуром. Клик по грани добавляет поворот, ПКМ убирает.",
            Fixed="Контур закреплён. Можно менять параметры пирса",
            Place="ЛКМ по краю — новый вход, по входу — его настройки, с зажатой кнопкой он едет по краю. ПКМ по входу — убрать.",
            Rest="Рисование выключено. Включите «Точки» или «Дорожка»",
            Again="Нарисуйте новый контур или нажмите Отмена",Start="Выбери начальную точку",Shore="Выбери первую точку на берегу",
            Built="Пирс построен",Walk="Пешеходная зона добавлена",
            Resumed="Начатый пирс на месте: продолжайте. Начать заново — корзина",
            ResumedEdit="Правки пирса на месте: продолжайте. «Отмена» вернёт пирс как был",
            Shut="Клик закроет это место: вода достанется судам соседнего контура",Open="Клик вернёт это место судам",
            NoWay="Перехода не будет: ",Ladder="Здесь вертикальная лестница, ",Steep="Пандус круче выбранного: ";
        static readonly string[] Calm={Draw,Float,Edit,Bend,Fixed,Place,Rest,Again,Start,Shore,Built,Walk,Resumed,ResumedEdit,Shut,Open};
        internal static bool Alarm(string text)=>!string.IsNullOrEmpty(text)&&Array.IndexOf(Calm,text)<0&&
            // Something else than asked for is built at this exit, but there is a way.
            !text.StartsWith(Ladder,StringComparison.Ordinal)&&!text.EndsWith(", будет пандус",StringComparison.Ordinal)&&!text.EndsWith(", будут ступени",StringComparison.Ordinal)&&
            !text.StartsWith(Steep,StringComparison.Ordinal);
    }
}
