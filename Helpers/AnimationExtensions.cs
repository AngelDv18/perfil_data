using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;




namespace projectfinal.Helpers
{
    public static class AnimationExtensions
    {
        /// <summary>
        /// Ejecuta una animación de "shake" sobre un elemento visual.
        /// </summary>
        /// <param name="element">El elemento a animar.</param>
        /// <param name="duration">Duración base en milisegundos.</param>
        /// <param name="shakeCount">Número de sacudidas.</param>
        /// <param name="translation">Cuánto se desliza el elemento.</param>
        public static async Task Shake(this VisualElement element, uint duration = 50, int shakeCount = 4, double translation = 15)
        {
            if (element == null)
                return;

            uint eachDuration = duration;
            // Alterna la traslación de izquierda a derecha para crear el efecto shake.
            for (int i = 0; i < shakeCount; i++)
            {
                await element.TranslateTo(-translation, 0, eachDuration);
                await element.TranslateTo(translation, 0, eachDuration);
            }
            await element.TranslateTo(0, 0, eachDuration);
        }
    }
}
