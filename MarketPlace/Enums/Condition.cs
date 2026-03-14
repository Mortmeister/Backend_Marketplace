using System.ComponentModel;

namespace MarketPlace.Enums;

public enum Condition
{
    [Description("Unused, still in original packaging")]
    New,
    [Description("Used briefly, no visible wear")]
    LikeNew,
    [Description("Some signs of use, fully functional")]
    Good,
    [Description("Noticeable wear, but still works")]
    Fair
}


