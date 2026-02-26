using LocalizarionApp.Resources;
using System.ComponentModel.DataAnnotations;

namespace LocalizarionApp.Mode;

public class ModelTest
{
    [Required(ErrorMessageResourceType =typeof(Resource),
        ErrorMessageResourceName ="Name_Input")]
    public string Name { get; set; }
}
