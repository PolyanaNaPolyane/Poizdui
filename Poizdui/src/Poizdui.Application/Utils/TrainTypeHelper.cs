using Poizdui.Domain.Enums;

namespace Poizdui.Application.Utils;

public static class TrainTypeHelper
{
    public static string GetTrainTypeName(TrainType type) => type switch
    {
        TrainType.Intercity => "Інтерсіті+",
        TrainType.NightExpress => "Нічний експрес",
        TrainType.Flagship => "Флагманський",
        _ => "Поїзд",
    };
}