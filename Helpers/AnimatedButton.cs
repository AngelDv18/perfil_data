using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using System.Threading.Tasks;





namespace projectfinal.Helpers
{
    public class AnimatedButton : Button
    {
        public AnimatedButton()
        {
            // Subscribirse a los eventos
            this.Pressed += OnButtonPressed;
            this.Released += OnButtonReleased;
        }

        private async void OnButtonPressed(object sender, EventArgs e)
        {
            // Animación al presionar: reduce el botón ligeramente
            await this.ScaleTo(0.95, 100);
        }

        private async void OnButtonReleased(object sender, EventArgs e)
        {
            // Al soltar, vuelve a su tamaño original
            await this.ScaleTo(1, 100);
        }
    }
}

