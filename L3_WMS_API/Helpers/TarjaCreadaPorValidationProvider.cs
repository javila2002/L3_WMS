using L3_WMS_Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace L3_WMS_API.Helpers
{
    /// <summary>
    /// Evita validar el objeto Usuario anidado en Tarja.CreadaPor; solo se usa CreadaPorId.
    /// </summary>
    public class TarjaCreadaPorValidationProvider : IValidationMetadataProvider
    {
        public void CreateValidationMetadata(ValidationMetadataProviderContext context)
        {
            if (context.Key.ContainerType == typeof(Tarja) && context.Key.Name == nameof(Tarja.CreadaPor))
            {
                context.ValidationMetadata.ValidateChildren = false;
            }
        }
    }
}
