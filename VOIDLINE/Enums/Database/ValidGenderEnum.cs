using System.ComponentModel;

namespace VOIDLINE.Enums.Database;

enum ValidGenderEnum
{
    Man, 
    Woman, 
    Boy, 
    Girl, 
    Unisex,

    [Description("No Gender")]
    No_Gender
}
