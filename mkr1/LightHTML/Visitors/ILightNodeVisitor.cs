using LightHTML.Core;

namespace LightHTML.Visitors;

/// <summary>
/// ВІДВІДУВАЧ: нові операції над деревом (статистика, експорт, форматування)
/// додаються новими класами-відвідувачами без зміни класів вузлів.
/// </summary>
public interface ILightNodeVisitor
{
    void VisitElement(LightElementNode element);
    void VisitText(LightTextNode text);
}
