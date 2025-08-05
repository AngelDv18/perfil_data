using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Maui.Controls;
using System.Threading.Tasks;






namespace projectfinal.Helpers
{
    public class AnimatedContentView : ContentView
    {
        protected override void OnParentSet()
        {
            base.OnParentSet();
            // Cuando se asocia a un padre (se "muestra"), inicia la animación si aún está invisible.
            if (Parent != null && this.Opacity < 1)
            {
                AnimateFadeIn();
            }
        }

        private async void AnimateFadeIn()
        {
            await this.FadeTo(1, 500, Easing.CubicIn);
        }
    }
}

