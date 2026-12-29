using Terraria;
using Terraria.Graphics.Light;
using Terraria.ModLoader;

namespace MyMenuTheme
{
    public class FpsBoost : ModSystem
    {
        const int DustLimit = 300;
        const int GoreLimit = 20;

        public override void OnWorldLoad()
        {
            if (Main.dedServ) return;
            Main.QueueMainThreadAction(() =>
            {
                Lighting.Mode = LightMode.Retro;
                Main.qaStyle = 3;
                Main.WaveQuality = 0;
                Main.BackgroundEnabled = false;
                Main.UseHeatDistortion = false;
                Main.UseStormEffects = false;
            });
        }

        public override void PostUpdateDusts()
        {
            if (Main.dedServ) return;
            for (int i = DustLimit; i < Main.maxDust; i++)
                Main.dust[i].active = false;
        }

        public override void PostUpdateGores()
        {
            if (Main.dedServ) return;
            for (int i = GoreLimit; i < Main.maxGore; i++)
                Main.gore[i].active = false;
        }
    }
}
