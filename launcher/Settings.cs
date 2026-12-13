using System;

namespace Killzone1Remastered
{
    sealed class Settings
    {
        public string Renderer = "d3d12";
        public string WindowMode = "borderless";
        public int Width = 2560;
        public int Height = 1440;
        public string Upscaler = "off";
        public string RenderScalePolicy = "quality";
        public string Mipmapping = "highest";
        public string Fsr3InputMode = "strict";
        public bool Glow = false;
        public bool LensBlur = false;
        public bool VSync = true;
        public int FpsLimit = 120;
        public int MasterVolume = 100;
        public int UpscalerSharpening = 0;
        public int Sharpen = 40;
        public int Upscale = 4;
        public int Anisotropy = 16;
        public bool ShowFps = false;
        public bool MotionBlur = false;
        public bool NoiseFilter = false;
        public bool SharpScaling = true;
        public bool Bilinear = true;
        public bool Fxaa = false;
        public bool Smaa = false;
        public bool TextureReplacement = true;
        public bool FramePacing = false;
        public int ThreadedGraphics = -1;
        public float RenderDistance = 2.0f;
        public float LodScale = 2.0f;
        // FOV ~98: sweep meno “stretto” del nativo ~87; WeaponFOV allineato.
        public float Fov = 98f;
        public float WeaponFov = 92f;
        // 1.0 = 0.05°/count lineare (kz_aim). Sens base ~3.0 con yaw calmo / pitch più alto.
        public float MouseSensitivity = 3.0f;
        // Yaw < 1 calma i flick al centro; pitch ~1.65–1.75 rende su/giù meno “molle”.
        public float MouseYawScale = 0.85f;
        public float MousePitchScale = 1.70f;
        public bool RawMouse = true;
        public bool InvertY = false;
        public float StickDeadzone = 0.18f;
        public float StickRange = 1.33f;
        public bool SkipIntro = true;
        public bool SkipLogos = true;
        public bool ClearVulkanCache = false;

        public static Settings LoadDefaults()
        {
            var s = new Settings();
            s.ApplyLocked120();
            return s;
        }

        public Settings Clone()
        {
            return (Settings)MemberwiseClone();
        }

        /// <summary>Base locked 120 + mouse lineare. Default stabile = UI nitida (D3D12), non Vulkan+FSR.</summary>
        public void ApplyLocked120()
        {
            // Default sicuro: D3D12. «Effetti full» (Vulkan+FSR1) resta opt-in — sotto carico GPU
            // starveva il callback SDL audio (crackling / audio rovinato).
            ApplyUiSharpProfile();
        }

        /// <summary>Effetti full: Vulkan+FSR1, Glow/Lens/Noise ON, MotionBlur OFF, mouse lineare. Opt-in (può stressare audio).</summary>
        public void ApplyEffectsFullProfile()
        {
            WindowMode = "borderless";
            Width = 2560; Height = 1440;
            Renderer = "vulkan";
            RenderScalePolicy = "quality";
            Upscale = 3;
            Upscaler = "fsr1";
            UpscalerSharpening = 20;
            Sharpen = 20;
            SharpScaling = true;
            Bilinear = true;
            Fxaa = false; Smaa = false;
            Glow = true;
            LensBlur = true;
            MotionBlur = false; // MotionBlur a 120 = feel “melassa” sugli sguardi ampi
            NoiseFilter = true;
            Anisotropy = 16; Mipmapping = "highest";
            TextureReplacement = true;
            VSync = true; FpsLimit = 120; FramePacing = false;
            // -1 = auto: ON su ISO USA (VIF1 worker), OFF su PAL (race note upstream).
            ThreadedGraphics = -1;
            RenderDistance = 2f; LodScale = 2f;
            Fov = 98f; WeaponFov = 92f;
            ApplyMouseLinearDefaults();
            StickDeadzone = 0.18f; StickRange = 1.33f;
            SkipIntro = true; SkipLogos = true;
            ClearVulkanCache = false;
            Fsr3InputMode = "strict";
        }

        /// <summary>UI nitida: D3D12 nativo + CAS, effetti post bassi/off, senza FSR sull'HUD. Default audio-safe.</summary>
        public void ApplyUiSharpProfile()
        {
            WindowMode = "borderless";
            Width = 2560; Height = 1440;
            Renderer = "d3d12";
            RenderScalePolicy = "quality";
            Upscale = 4;
            Upscaler = "off";
            UpscalerSharpening = 0;
            Sharpen = 40;
            SharpScaling = true;
            Bilinear = true;
            Fxaa = false; Smaa = false;
            Glow = false;
            LensBlur = false;
            MotionBlur = false;
            NoiseFilter = false;
            Anisotropy = 16; Mipmapping = "highest";
            TextureReplacement = true;
            VSync = true; FpsLimit = 120; FramePacing = false;
            // -1 = auto ON su USA: riduce hitch da VIF1/VU1 sincroni. Lascia 0 solo se black-load.
            ThreadedGraphics = -1;
            RenderDistance = 2f; LodScale = 2f;
            Fov = 98f; WeaponFov = 92f;
            ApplyMouseLinearDefaults();
            StickDeadzone = 0.18f; StickRange = 1.33f;
            SkipIntro = true; SkipLogos = true;
            ClearVulkanCache = false;
            Fsr3InputMode = "strict";
        }

        /// <summary>
        /// Mira lineare costante: path raw KBM 1:1 (kz_aim), niente accel/boost al centro.
        /// Sens 3.0 · Yaw 0.85 · Pitch 1.70 · RawMouse=1.
        /// </summary>
        public void ApplyMouseLinearDefaults()
        {
            MouseSensitivity = 3.0f;
            MouseYawScale = 0.85f;
            MousePitchScale = 1.70f;
            RawMouse = true;
            InvertY = false;
        }

        public void ApplyBalanced5070()
        {
            ApplyEffectsFullProfile();
        }
    }
}
