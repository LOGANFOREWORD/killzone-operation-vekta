using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace Killzone1Remastered
{
    sealed class MainForm : Form
    {
        enum Page { Display, Graphics, Effects, Quality, World, Mouse, Audio }

        const int FormW = 1200;
        const int FormH = 780;
        const int CardW = 940;
        const int NavW = 220;
        const int ContentPad = 20;

        AccentButton[] _navBtns;
        Panel[] _pages;
        ChoiceChip _fsrOff, _fsr1, _fsr3;
        DarkCheck _glow, _lens, _noise, _motion, _vsync, _showFps, _framePace;
        DarkCheck _sharpScale, _bilinear, _fxaa, _smaa, _texRep, _skipIntro, _skipLogos;
        DarkCheck _rawMouse, _invertY, _clearCache;
        IntStepper _fps, _upscale, _volume, _upSharp, _cas, _aniso, _tg, _fov, _wfov, _width, _height;
        FloatStepper _mouse, _yawScale, _pitchScale, _rd, _lod, _stickDz, _stickRange;
        ComboBox _renderer, _policy, _mip, _winMode;

        public Settings Current { get; private set; }

        public MainForm(Settings initial)
        {
            Current = initial.Clone();
            Text = Loc.T("app_title", "Killzone - Operation Vekta");
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false; MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(FormW, FormH);
            Font = new Font("Segoe UI", 9.25f);
            BackColor = Theme.Bg; ForeColor = Theme.Text;
            DoubleBuffered = true; ShowIcon = false;

            var header = BuildHeader();
            var bottom = BuildBottom();
            Controls.Add(bottom);
            Controls.Add(header);

            var body = new BuffPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Bg,
                Padding = new Padding(0)
            };
            Controls.Add(body);
            body.BringToFront();
            bottom.BringToFront();
            header.SendToBack();

            var nav = new BuffPanel
            {
                Dock = DockStyle.Left,
                Width = NavW,
                BackColor = Theme.Nav,
                Padding = new Padding(0)
            };
            nav.Paint += (s, e) =>
            {
                using (var pen = new Pen(Theme.CardBorder))
                    e.Graphics.DrawLine(pen, nav.Width - 1, 0, nav.Width - 1, nav.Height);
            };

            var contentHost = new BuffPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Bg,
                Padding = new Padding(ContentPad, 16, ContentPad, 12)
            };
            body.Controls.Add(contentHost);
            body.Controls.Add(nav);

            // Colonna assoluta (no FlowLayout): evita paint multiplo nella stessa cella al primo layout
            // che lasciava scritte nav sovrapposte finché un hover non Invalidava il bottone.
            var navStack = new BuffPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Nav,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };
            nav.Controls.Add(navStack);

            string[] navLabels = {
                Loc.T("nav_display", "Display"),
                Loc.T("nav_graphics", "Graphics"),
                Loc.T("nav_effects", "Effetti"),
                Loc.T("nav_quality", "Qualità"),
                Loc.T("nav_fov", "FOV"),
                Loc.T("nav_mouse", "Mouse / Mira"),
                Loc.T("nav_audio", "Audio / Altro")
            };
            const int navBtnH = 44;
            const int navGap = 8;
            const int navPadX = 10;
            const int navPadY = 14;
            int navBtnW = NavW - (navPadX * 2);
            _navBtns = new AccentButton[navLabels.Length];
            for (int i = 0; i < navLabels.Length; i++)
            {
                int idx = i;
                var btn = new AccentButton
                {
                    Text = navLabels[i],
                    Kind = AccentButton.StyleKind.Nav,
                    AutoSize = false,
                    Margin = new Padding(0),
                    Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold),
                    BackColor = Theme.Nav,
                    Image = null,
                    NavActive = i == 0,
                    TabStop = true
                };
                btn.SetBounds(navPadX, navPadY + i * (navBtnH + navGap), navBtnW, navBtnH);
                btn.Click += (s, e) => ShowPage((Page)idx);
                _navBtns[i] = btn;
                navStack.Controls.Add(btn);
            }

            int noteY = navPadY + navLabels.Length * (navBtnH + navGap) + 4;
            var note = new Label
            {
                Text = Loc.T("nav_note", "English only\nPC-Extended\n--no-launcher"),
                AutoSize = false,
                Location = new Point(navPadX + 2, noteY),
                Size = new Size(navBtnW, 64),
                ForeColor = Theme.TextMuted,
                Font = new Font("Segoe UI", 8.25f),
                BackColor = Theme.Nav
            };
            navStack.Controls.Add(note);

            _pages = new Panel[7];
            _pages[0] = BuildPageDisplay();
            _pages[1] = BuildPageGraphics();
            _pages[2] = BuildPageEffects();
            _pages[3] = BuildPageQuality();
            _pages[4] = BuildPageWorld();
            _pages[5] = BuildPageMouse();
            _pages[6] = BuildPageAudio();

            foreach (var p in _pages)
            {
                p.Dock = DockStyle.Fill;
                p.Visible = false;
                contentHost.Controls.Add(p);
            }
            _pages[0].Visible = true;


            Shown += (s, e) =>
            {
                LayoutNavColumn();
                PurgeStartupPaintArtifacts();
            };
            Load += (s, e) => BeginInvoke(new Action(() =>
            {
                LayoutNavColumn();
                PurgeStartupPaintArtifacts();
            }));
        }

        /// <summary>
        /// Riposiziona sempre la nav in colonna fissa (niente FlowLayout / overlap al primo frame).
        /// </summary>
        void LayoutNavColumn()
        {
            if (_navBtns == null || _navBtns.Length == 0) return;
            Control stack = _navBtns[0].Parent;
            if (stack == null) return;
            const int btnH = 44, gap = 8, x = 10, startY = 14;
            int w = Math.Max(120, stack.ClientSize.Width - 20);
            for (int i = 0; i < _navBtns.Length; i++)
            {
                AccentButton btn = _navBtns[i];
                btn.AutoSize = false;
                btn.Margin = new Padding(0);
                btn.BackColor = Theme.Nav;
                btn.Image = null;
                btn.SetBounds(x, startY + i * (btnH + gap), w, btnH);
            }
            foreach (Control c in stack.Controls)
            {
                Label noteLbl = c as Label;
                if (noteLbl == null) continue;
                noteLbl.Location = new Point(x + 2, startY + _navBtns.Length * (btnH + gap) + 4);
                noteLbl.Size = new Size(w, 64);
                noteLbl.BackColor = Theme.Nav;
            }
        }

        /// <summary>
        /// Dopo layout: ripittura opaca di nav così non restano overlay/scritte stale del primo frame.
        /// </summary>
        void PurgeStartupPaintArtifacts()
        {
            if (_navBtns != null)
            {
                Control stack = _navBtns[0] != null ? _navBtns[0].Parent : null;
                if (stack != null)
                {
                    stack.Invalidate(true);
                    stack.Update();
                }
                for (int i = 0; i < _navBtns.Length; i++)
                {
                    AccentButton b = _navBtns[i];
                    if (b == null) continue;
                    b.BackColor = Theme.Nav;
                    b.Image = null;
                    b.Invalidate(true);
                    b.Update();
                }
            }
            Invalidate(true);
            Update();
            Refresh();
        }

        void ShowPage(Page page)
        {
            int idx = (int)page;
            for (int i = 0; i < _pages.Length; i++)
            {
                _pages[i].Visible = i == idx;
                _navBtns[i].NavActive = i == idx;
                _navBtns[i].BackColor = Theme.Nav;
                _navBtns[i].Image = null;
                _navBtns[i].Invalidate();
            }
        }

        Panel BuildPageDisplay()
        {
            var page = new BuffPanel { BackColor = Theme.Bg };
            var card = MakeCard(Loc.T("card_display", "Display / finestra"), CardW, 360);
            card.Location = new Point(0, 0);

            _winMode = MakeCombo(20, 68, 170, new[] { "borderless", "fullscreen", "windowed" }, Current.WindowMode);
            _width = new IntStepper(Current.Width, 640, 7680) { Location = new Point(220, 66) };
            _height = new IntStepper(Current.Height, 480, 4320) { Location = new Point(380, 66) };
            var btn1440 = new AccentButton { Text = "1440p", Kind = AccentButton.StyleKind.Secondary, Location = new Point(540, 66), Size = new Size(80, 32) };
            var btn1080 = new AccentButton { Text = "1080p", Kind = AccentButton.StyleKind.Secondary, Location = new Point(630, 66), Size = new Size(80, 32) };
            var btn4k = new AccentButton { Text = "4K", Kind = AccentButton.StyleKind.Secondary, Location = new Point(720, 66), Size = new Size(70, 32) };
            btn1440.Click += (s, e) => { _width.SetValue(2560); _height.SetValue(1440); };
            btn1080.Click += (s, e) => { _width.SetValue(1920); _height.SetValue(1080); };
            btn4k.Click += (s, e) => { _width.SetValue(3840); _height.SetValue(2160); };

            _vsync = MkCheck(Loc.T("label_vsync", "VSync"), Current.VSync, 20, 140, 100);
            _fps = new IntStepper(Current.FpsLimit, 0, 360) { Location = new Point(150, 138) };
            _showFps = MkCheck(Loc.T("label_show_fps", "ShowFPS"), Current.ShowFps, 320, 140, 120);
            _framePace = MkCheck(Loc.T("label_frame_pacing", "FramePacing"), Current.FramePacing, 460, 140, 150);

            _tg = new IntStepper(Current.ThreadedGraphics, -1, 1) { Location = new Point(20, 210) };
            _clearCache = MkCheck(Loc.T("label_clear_vk", "Clear Vulkan cache al Play"), Current.ClearVulkanCache, 200, 212, 300);

            // P0: UI nitida = percorso consigliato (Primary); Effetti full resta opt-in (Secondary).
            var btnUi = new AccentButton
            {
                Text = Loc.T("btn_ui_sharp", "UI nitida (D3D12+CAS)"), Kind = AccentButton.StyleKind.Primary,
                Location = new Point(20, 280), Size = new Size(220, 40)
            };
            var btnEffects = new AccentButton
            {
                Text = Loc.T("btn_effects_full", "Effetti full (FSR1)"), Kind = AccentButton.StyleKind.Secondary,
                Location = new Point(256, 280), Size = new Size(220, 40)
            };
            btnUi.Click += (s, e) => { Current.ApplyUiSharpProfile(); ReloadFromCurrent(); };
            btnEffects.Click += (s, e) => { Current.ApplyEffectsFullProfile(); ReloadFromCurrent(); };

            card.Controls.Add(MakeMuted(Loc.T("label_window_mode", "WindowMode"), 20, 50));
            card.Controls.Add(_winMode);
            card.Controls.Add(MakeMuted(Loc.T("label_width", "Width"), 220, 50));
            card.Controls.Add(_width);
            card.Controls.Add(MakeMuted(Loc.T("label_height", "Height"), 380, 50));
            card.Controls.Add(_height);
            card.Controls.Add(btn1440); card.Controls.Add(btn1080); card.Controls.Add(btn4k);
            card.Controls.Add(_vsync);
            card.Controls.Add(MakeMuted(Loc.T("label_fps_limit", "FpsLimit"), 150, 120));
            card.Controls.Add(_fps);
            card.Controls.Add(_showFps); card.Controls.Add(_framePace);
            card.Controls.Add(MakeMuted(Loc.T("label_threaded_gfx", "ThreadedGraphics (-1 / 0 / 1)"), 20, 192));
            card.Controls.Add(_tg); card.Controls.Add(_clearCache);
            card.Controls.Add(btnUi); card.Controls.Add(btnEffects);

            var hint = new Label
            {
                Text = Loc.T("tip_display_default",
                    "Default = «UI nitida» (D3D12+CAS, VSync on, audio-safe). «Effetti full» = Vulkan+FSR1 opt-in."),
                Location = new Point(0, 380), Size = new Size(CardW, 28),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.5f), BackColor = Theme.Bg
            };
            var hitch = new Label
            {
                Text = Loc.T("tip_hitch",
                    "Se stutter/hitch: VSync on + UI nitida + KZ_VU_CACHE_MB=256 (bat) + buffer audio 360/560. ISO meglio su SSD/NVMe."),
                Location = new Point(0, 406), Size = new Size(CardW, 28),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.5f), BackColor = Theme.Bg
            };
            var firstCompile = new Label
            {
                Text = Loc.T("tip_first_compile",
                    "Prima visita / hitch lungo: la recomp può compilare codice VU al volo (cache a freddo). Aspetta il primo caricamento; poi KZ_VU_CACHE_MB=256 aiuta le sessioni successive."),
                Location = new Point(0, 432), Size = new Size(CardW, 28),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.5f), BackColor = Theme.Bg
            };
            page.Controls.Add(card);
            page.Controls.Add(hint);
            page.Controls.Add(hitch);
            page.Controls.Add(firstCompile);
            return page;
        }

        Panel BuildPageGraphics()
        {
            var page = new BuffPanel { BackColor = Theme.Bg };
            var card = MakeCard(Loc.T("card_graphics", "Renderer / Upscaler"), CardW, 360);
            card.Location = new Point(0, 0);

            _fsrOff = new ChoiceChip { Caption = Loc.T("chip_off", "Off (nativo)"), Hint = Loc.T("chip_off_hint", "CAS / UI nitida"), Selected = Current.Upscaler == "off", Location = new Point(20, 54), Size = new Size(280, 58) };
            _fsr1 = new ChoiceChip { Caption = Loc.T("chip_fsr1", "FSR1"), Hint = Loc.T("chip_fsr1_hint", "Vulkan · stabile 120"), Selected = Current.Upscaler == "fsr1", Location = new Point(316, 54), Size = new Size(280, 58) };
            _fsr3 = new ChoiceChip { Caption = Loc.T("chip_fsr3", "FSR3 SR"), Hint = Loc.T("chip_fsr3_hint", "Ghost HUD possibile"), Selected = Current.Upscaler == "fsr3", Location = new Point(612, 54), Size = new Size(280, 58) };
            WireTriple(_fsrOff, _fsr1, _fsr3);

            _renderer = MakeCombo(20, 168, 150, new[] { "vulkan", "d3d12", "d3d11" }, Current.Renderer);
            _policy = MakeCombo(200, 168, 130, new[] { "quality", "balanced" }, Current.RenderScalePolicy);
            _upscale = new IntStepper(Current.Upscale, 0, 8) { Location = new Point(360, 166) };
            _upSharp = new IntStepper(Current.UpscalerSharpening, 0, 100) { Location = new Point(540, 166) };

            card.Controls.Add(_fsrOff); card.Controls.Add(_fsr1); card.Controls.Add(_fsr3);
            card.Controls.Add(MakeMuted(Loc.T("label_renderer", "Renderer"), 20, 148)); card.Controls.Add(_renderer);
            card.Controls.Add(MakeMuted(Loc.T("label_policy", "Policy"), 200, 148)); card.Controls.Add(_policy);
            card.Controls.Add(MakeMuted(Loc.T("label_upscale", "Upscale"), 360, 148)); card.Controls.Add(_upscale);
            card.Controls.Add(MakeMuted(Loc.T("label_fsr_sharp", "FSR sharp %"), 540, 148)); card.Controls.Add(_upSharp);

            var tip = new Label
            {
                Text = Loc.T("tip_graphics",
                    "Profilo locked 120 @1440p: Vulkan + FSR1 + Upscale=3 + SharpScaling.\n" +
                    "Alternativa UI nitida: D3D12 + Upscaler=off + CAS Sharpen alto (pagina Qualità).\n" +
                    "FSR1/FSR3 forzano Renderer=vulkan in scrittura ini."),
                Location = new Point(20, 230), Size = new Size(CardW - 60, 90),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.75f), BackColor = Theme.Card
            };
            card.Controls.Add(tip);
            page.Controls.Add(card);
            return page;
        }

        Panel BuildPageEffects()
        {
            var page = new BuffPanel { BackColor = Theme.Bg };
            var card = MakeCard(Loc.T("card_effects", "Effetti post (bloom / grain / blur)"), CardW, 300);
            card.Location = new Point(0, 0);

            _glow = MkCheck(Loc.T("label_glow", "Glow (bloom)"), Current.Glow, 20, 58, 160);
            _lens = MkCheck(Loc.T("label_lens", "LensBlur"), Current.LensBlur, 210, 58, 130);
            _noise = MkCheck(Loc.T("label_noise", "NoiseFilter"), Current.NoiseFilter, 370, 58, 140);
            _motion = MkCheck(Loc.T("label_motion", "MotionBlur"), Current.MotionBlur, 540, 58, 140);

            var btnFx = new AccentButton
            {
                Text = Loc.T("btn_effects_ps2", "Effetti PS2 ON"), Kind = AccentButton.StyleKind.Secondary,
                Location = new Point(20, 120), Size = new Size(180, 38)
            };
            btnFx.Click += (s, e) =>
            {
                _glow.Checked = true; _lens.Checked = true; _noise.Checked = true; _motion.Checked = true;
            };
            var btnFluid = new AccentButton
            {
                Text = Loc.T("btn_fluid_120", "Fluidità 120 (Glow+Lens, no Motion)"), Kind = AccentButton.StyleKind.Secondary,
                Location = new Point(216, 120), Size = new Size(320, 38)
            };
            btnFluid.Click += (s, e) =>
            {
                _glow.Checked = true; _lens.Checked = true; _noise.Checked = true; _motion.Checked = false;
            };

            var tip = new Label
            {
                Text = Loc.T("tip_effects",
                    "Glow = alone emissivo reale. Noise = film grain (on/off). LensBlur = blur lente.\n" +
                    "MotionBlur spesso toglie fluidità a 120 FPS — default Remastered = OFF.\n" +
                    "Nessuna chiave Smoke/Fog: la nebbia scala con RenderDistance."),
                Location = new Point(20, 190), Size = new Size(CardW - 60, 80),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.75f), BackColor = Theme.Card
            };

            card.Controls.Add(_glow); card.Controls.Add(_lens); card.Controls.Add(_noise); card.Controls.Add(_motion);
            card.Controls.Add(btnFx); card.Controls.Add(btnFluid); card.Controls.Add(tip);
            page.Controls.Add(card);
            return page;
        }

        Panel BuildPageQuality()
        {
            var page = new BuffPanel { BackColor = Theme.Bg };
            var card = MakeCard(Loc.T("card_quality", "Qualità / AA / texture"), CardW, 300);
            card.Location = new Point(0, 0);

            _sharpScale = MkCheck(Loc.T("label_sharp_scaling", "SharpScaling"), Current.SharpScaling, 20, 58, 150);
            _bilinear = MkCheck(Loc.T("label_bilinear", "Bilinear"), Current.Bilinear, 190, 58, 120);
            _fxaa = MkCheck(Loc.T("label_fxaa", "FXAA"), Current.Fxaa, 330, 58, 100);
            _smaa = MkCheck(Loc.T("label_smaa", "SMAA"), Current.Smaa, 450, 58, 100);
            _texRep = MkCheck(Loc.T("label_tex_rep", "TextureReplacement"), Current.TextureReplacement, 570, 58, 200);

            _cas = new IntStepper(Current.Sharpen, 0, 100) { Location = new Point(20, 140) };
            _mip = MakeCombo(220, 142, 140, new[] { "highest", "ps2" }, Current.Mipmapping);
            _aniso = new IntStepper(Current.Anisotropy, 0, 16) { Location = new Point(400, 140) };

            card.Controls.Add(_sharpScale); card.Controls.Add(_bilinear); card.Controls.Add(_fxaa);
            card.Controls.Add(_smaa); card.Controls.Add(_texRep);
            card.Controls.Add(MakeMuted(Loc.T("label_cas", "CAS Sharpen %"), 20, 120)); card.Controls.Add(_cas);
            card.Controls.Add(MakeMuted(Loc.T("label_mip", "Mipmapping"), 220, 120)); card.Controls.Add(_mip);
            card.Controls.Add(MakeMuted(Loc.T("label_aniso", "Anisotropy"), 400, 120)); card.Controls.Add(_aniso);

            var tip = new Label
            {
                Text = Loc.T("tip_quality",
                    "SMAA solo D3D11 (su Vulkan/D3D12 ignorato). SharpScaling+CAS aiutano UI e scale.\nTextureReplacement = HD pack se presente in PC-Extended."),
                Location = new Point(20, 200), Size = new Size(CardW - 60, 60),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.75f), BackColor = Theme.Card
            };
            card.Controls.Add(tip);
            page.Controls.Add(card);
            return page;
        }

        Panel BuildPageWorld()
        {
            var page = new BuffPanel { BackColor = Theme.Bg };
            var card = MakeCard(Loc.T("card_world", "Distanza / LOD / FOV"), CardW, 290);
            card.Location = new Point(0, 0);

            _rd = new FloatStepper(Current.RenderDistance, 1f, 2f, 0.1f) { Location = new Point(20, 70) };
            _lod = new FloatStepper(Current.LodScale, 1f, 4f, 0.25f) { Location = new Point(240, 70) };
            _fov = new IntStepper((int)Current.Fov, 0, 130) { Location = new Point(20, 150) };
            _wfov = new IntStepper((int)Current.WeaponFov, 0, 120) { Location = new Point(240, 150) };

            card.Controls.Add(MakeMuted(Loc.T("label_render_dist", "RenderDistance"), 20, 52)); card.Controls.Add(_rd);
            card.Controls.Add(MakeMuted(Loc.T("label_lod", "LodScale"), 240, 52)); card.Controls.Add(_lod);
            card.Controls.Add(MakeMuted(Loc.T("label_fov", "FOV (0=default)"), 20, 132)); card.Controls.Add(_fov);
            card.Controls.Add(MakeMuted(Loc.T("label_weapon_fov", "WeaponFOV"), 240, 132)); card.Controls.Add(_wfov);

            var tip = new Label
            {
                Text = Loc.T("tip_world",
                    "FOV 98 / WeaponFOV 92: sweep meno stretto del nativo (~87). Se troppo fish-eye, scendi a 95/90.\n" +
                    "RenderDistance alza anche fog. LodScale = mesh dettagliate più lontano."),
                Location = new Point(20, 210), Size = new Size(CardW - 60, 55),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.75f), BackColor = Theme.Card
            };
            card.Controls.Add(tip);
            page.Controls.Add(card);
            return page;
        }

        Panel BuildPageMouse()
        {
            var page = new BuffPanel { BackColor = Theme.Bg };
            var card = MakeCard(Loc.T("card_mouse", "Mouse / Mira"), CardW, 360);
            card.Location = new Point(0, 0);

            // UI semplificata: jargon (YawScale / linear / hot) nascosto; mappato dietro label chiare.
            _mouse = new FloatStepper(Current.MouseSensitivity, 0.05f, 10f, 0.1f) { Location = new Point(20, 72) };
            _pitchScale = new FloatStepper(Current.MousePitchScale, 0.05f, 5f, 0.05f) { Location = new Point(20, 148) };
            _yawScale = new FloatStepper(Current.MouseYawScale, 0.05f, 5f, 0.05f) { Location = new Point(0, 0), Visible = false, Size = new Size(1, 1) };
            _rawMouse = MkCheck(Loc.T("label_raw_mouse", "Raw mouse (consigliato)"), Current.RawMouse, 220, 74, 240);
            _invertY = MkCheck(Loc.T("label_invert_y", "Inverti asse Y"), Current.InvertY, 480, 74, 160);
            _stickDz = new FloatStepper(Current.StickDeadzone, 0f, 0.5f, 0.02f) { Location = new Point(20, 250) };
            _stickRange = new FloatStepper(Current.StickRange, 0.5f, 2f, 0.05f) { Location = new Point(240, 250) };

            var btnReset = new AccentButton
            {
                Text = Loc.T("btn_mouse_default", "Predefinito"), Kind = AccentButton.StyleKind.Primary,
                Location = new Point(700, 70), Size = new Size(140, 34)
            };
            btnReset.Click += (s, e) =>
            {
                Current.ApplyMouseLinearDefaults();
                _mouse.SetValue(Current.MouseSensitivity);
                _yawScale.SetValue(Current.MouseYawScale);
                _pitchScale.SetValue(Current.MousePitchScale);
                _rawMouse.Checked = true;
                _invertY.Checked = false;
            };

            card.Controls.Add(MakeMuted(Loc.T("label_sens_h", "Sensibilità (orizzontale)"), 20, 52));
            card.Controls.Add(_mouse);
            card.Controls.Add(_rawMouse);
            card.Controls.Add(_invertY);
            card.Controls.Add(btnReset);
            card.Controls.Add(MakeMuted(Loc.T("label_sens_v", "Sensibilità verticale"), 20, 128));
            card.Controls.Add(_pitchScale);
            card.Controls.Add(MakeMuted(Loc.T("label_pad_dz", "Pad · deadzone (opz.)"), 20, 230));
            card.Controls.Add(_stickDz);
            card.Controls.Add(MakeMuted(Loc.T("label_pad_range", "Pad · range (opz.)"), 240, 230));
            card.Controls.Add(_stickRange);

            var tip = new Label
            {
                Text = Loc.T("tip_mouse",
                    "Movimenti larghi = stessa risposta del mouse, non curva joypad.\n" +
                    "Flick ampi restano lineari (delta × sens), mai clamp stick ±1 / accel pad. Predefinito: 3.0 · vert. 1.70 · raw on."),
                Location = new Point(20, 300), Size = new Size(CardW - 60, 48),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.75f), BackColor = Theme.Card
            };
            card.Controls.Add(tip);
            page.Controls.Add(card);
            return page;
        }

        Panel BuildPageAudio()
        {
            var page = new BuffPanel { BackColor = Theme.Bg };
            var card = MakeCard(Loc.T("card_audio", "Audio / boot"), CardW, 260);
            card.Location = new Point(0, 0);

            _volume = new IntStepper(Current.MasterVolume, 0, 100) { Location = new Point(20, 70) };
            _skipIntro = MkCheck(Loc.T("label_skip_intro", "SkipIntro"), Current.SkipIntro, 220, 72, 130);
            _skipLogos = MkCheck(Loc.T("label_skip_logos", "SkipLogos"), Current.SkipLogos, 380, 72, 130);

            card.Controls.Add(MakeMuted(Loc.T("label_volume", "Volume %"), 20, 52)); card.Controls.Add(_volume);
            card.Controls.Add(_skipIntro); card.Controls.Add(_skipLogos);

            var tip = new Label
            {
                Text = Loc.T("tip_audio_lang",
                    "Gioco: English (boot USA SCUS-97402). Nessuno switch lingua → emulatore.\n" +
                    "IT reale solo fuori da questo EXE (PCSX2 + SCES-52004 via bat separato).\n" +
                    "Audio: KZ_AUDIO_BUFFER_MS=360 / KZ_AUDIO_HIGH_MS=560 (già nel bat Remastered)."),
                Location = new Point(20, 130), Size = new Size(CardW - 60, 90),
                ForeColor = Theme.TextMuted, Font = new Font("Segoe UI", 8.75f), BackColor = Theme.Card
            };
            card.Controls.Add(tip);
            page.Controls.Add(card);
            return page;
        }

        void ReloadFromCurrent()
        {
            SetCombo(_winMode, Current.WindowMode);
            _width.SetValue(Current.Width); _height.SetValue(Current.Height);
            _vsync.Checked = Current.VSync; _fps.SetValue(Current.FpsLimit);
            _showFps.Checked = Current.ShowFps; _framePace.Checked = Current.FramePacing;
            _fsrOff.Selected = Current.Upscaler == "off";
            _fsr1.Selected = Current.Upscaler == "fsr1";
            _fsr3.Selected = Current.Upscaler == "fsr3";
            _fsrOff.Invalidate(); _fsr1.Invalidate(); _fsr3.Invalidate();
            SetCombo(_renderer, Current.Renderer); SetCombo(_policy, Current.RenderScalePolicy);
            _upscale.SetValue(Current.Upscale); _upSharp.SetValue(Current.UpscalerSharpening);
            _glow.Checked = Current.Glow; _lens.Checked = Current.LensBlur;
            _noise.Checked = Current.NoiseFilter; _motion.Checked = Current.MotionBlur;
            _sharpScale.Checked = Current.SharpScaling; _bilinear.Checked = Current.Bilinear;
            _fxaa.Checked = Current.Fxaa; _smaa.Checked = Current.Smaa; _texRep.Checked = Current.TextureReplacement;
            _cas.SetValue(Current.Sharpen); SetCombo(_mip, Current.Mipmapping); _aniso.SetValue(Current.Anisotropy);
            _rd.SetValue(Current.RenderDistance); _lod.SetValue(Current.LodScale);
            _tg.SetValue(Current.ThreadedGraphics); _clearCache.Checked = Current.ClearVulkanCache;
            _fov.SetValue((int)Current.Fov); _wfov.SetValue((int)Current.WeaponFov);
            _mouse.SetValue(Current.MouseSensitivity); _rawMouse.Checked = Current.RawMouse; _invertY.Checked = Current.InvertY;
            _yawScale.SetValue(Current.MouseYawScale); _pitchScale.SetValue(Current.MousePitchScale);
            _stickDz.SetValue(Current.StickDeadzone); _stickRange.SetValue(Current.StickRange);
            _volume.SetValue(Current.MasterVolume); _skipIntro.Checked = Current.SkipIntro; _skipLogos.Checked = Current.SkipLogos;
        }

        static void WireTriple(ChoiceChip a, ChoiceChip b, ChoiceChip c)
        {
            a.SelectedChanged += (s, e) => { b.Selected = false; c.Selected = false; b.Invalidate(); c.Invalidate(); };
            b.SelectedChanged += (s, e) => { a.Selected = false; c.Selected = false; a.Invalidate(); c.Invalidate(); };
            c.SelectedChanged += (s, e) => { a.Selected = false; b.Selected = false; a.Invalidate(); b.Invalidate(); };
        }

        static void SetCombo(ComboBox cb, string v)
        {
            for (int i = 0; i < cb.Items.Count; i++)
                if (string.Equals(cb.Items[i].ToString(), v, StringComparison.OrdinalIgnoreCase))
                { cb.SelectedIndex = i; return; }
            if (cb.Items.Count > 0) cb.SelectedIndex = 0;
        }

        ComboBox MakeCombo(int x, int y, int w, string[] items, string selected)
        {
            var cb = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(x, y), Width = w, Height = 28,
                BackColor = Color.FromArgb(32, 35, 42), ForeColor = Theme.Text, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.25f)
            };
            foreach (string it in items) cb.Items.Add(it);
            SetCombo(cb, selected);
            return cb;
        }

        DarkCheck MkCheck(string text, bool on, int x, int y, int w)
        {
            return new DarkCheck { Text = text, Checked = on, Location = new Point(x, y), Width = w };
        }

        Panel BuildBottom()
        {
            var wrap = new BuffPanel { Dock = DockStyle.Bottom, Height = 96, BackColor = Theme.BgRaised };
            wrap.Paint += (s, e) => { using (var pen = new Pen(Theme.CardBorder)) e.Graphics.DrawLine(pen, 0, 0, wrap.Width, 0); };
            var play = new AccentButton
            {
                Text = Loc.T("btn_play", "▶  PLAY"), Kind = AccentButton.StyleKind.Primary,
                Location = new Point(20, 16), Size = new Size(180, 46),
                Font = new Font("Segoe UI Semibold", 12.5f, FontStyle.Bold)
            };
            play.Click += (s, e) => { CaptureSettings(); DialogResult = DialogResult.OK; Close(); };
            var apply = new AccentButton { Text = Loc.T("btn_apply", "Applica"), Kind = AccentButton.StyleKind.Secondary, Location = new Point(216, 20), Size = new Size(110, 38) };
            apply.Click += (s, e) => { CaptureSettings(); DialogResult = DialogResult.Ignore; Close(); };
            var folder = new AccentButton { Text = Loc.T("btn_folder", "Apri cartella"), Kind = AccentButton.StyleKind.Secondary, Location = new Point(340, 20), Size = new Size(140, 38) };
            folder.Click += (s, e) => { try { Process.Start("explorer.exe", Program.ExtendedDir); } catch (Exception ex) { MessageBox.Show(ex.Message); } };
            var cancel = new AccentButton { Text = Loc.T("btn_close", "Chiudi"), Kind = AccentButton.StyleKind.Secondary, Location = new Point(494, 20), Size = new Size(110, 38) };
            cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            bool isoOk = File.Exists(Program.IsoUsa);
            var statusIso = new Label
            {
                Text = isoOk
                    ? Loc.T("status_iso_ok", "●  ISO USA OK  ·  Play → killzone.exe --no-launcher  ·  locked 120 ·  Show=0")
                    : Loc.T("status_iso_missing", "●  ISO USA mancante"),
                Location = new Point(640, 22), Size = new Size(540, 22),
                ForeColor = isoOk ? Theme.Ok : Theme.Accent,
                Font = new Font("Segoe UI Semibold", 8.5f), BackColor = Theme.BgRaised
            };
            var statusPath = new Label
            {
                Text = Program.GameRoot, Location = new Point(640, 48), Size = new Size(540, 20),
                ForeColor = Theme.TextMuted, Font = new Font("Consolas", 8.25f), BackColor = Theme.BgRaised
            };
            wrap.Controls.Add(play); wrap.Controls.Add(apply); wrap.Controls.Add(folder); wrap.Controls.Add(cancel);
            wrap.Controls.Add(statusIso); wrap.Controls.Add(statusPath);
            AcceptButton = play; CancelButton = cancel;
            return wrap;
        }

        BuffPanel BuildHeader()
        {
            var header = new BuffPanel { Dock = DockStyle.Top, Height = 72, BackColor = Theme.BgRaised };
            header.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                using (var brush = new LinearGradientBrush(new Rectangle(0, 0, header.Width, header.Height),
                    Theme.BgRaised, Color.FromArgb(22, 18, 14), LinearGradientMode.ForwardDiagonal))
                    g.FillRectangle(brush, header.ClientRectangle);
                using (var accent = new SolidBrush(Theme.Accent))
                    g.FillRectangle(accent, 0, 0, 5, header.Height);
                using (var fTitle = new Font("Segoe UI Semibold", 16f, FontStyle.Bold))
                using (var fSub = new Font("Segoe UI", 8.5f))
                using (var bTitle = new SolidBrush(Theme.Text))
                using (var bSub = new SolidBrush(Theme.TextMuted))
                {
                    g.DrawString(Loc.T("app_hero", "KILLZONE - OPERATION VEKTA"), fTitle, bTitle, 22, 12);
                    g.DrawString(Loc.T("app_subtitle", "1200×780 · locked 120 · UI nitida · PC-Extended · English · --no-launcher"), fSub, bSub, 24, 44);
                }
                using (var pen = new Pen(Theme.CardBorder))
                    g.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };
            return header;
        }

        void CaptureSettings()
        {
            Current.WindowMode = _winMode.SelectedItem != null ? _winMode.SelectedItem.ToString() : "borderless";
            Current.Width = _width.Value;
            Current.Height = _height.Value;
            Current.VSync = _vsync.Checked;
            Current.FpsLimit = _fps.Value;
            Current.ShowFps = _showFps.Checked;
            Current.FramePacing = _framePace.Checked;
            Current.Upscaler = _fsr3.Selected ? "fsr3" : (_fsr1.Selected ? "fsr1" : "off");
            Current.Fsr3InputMode = Current.Upscaler == "fsr3" ? "experimental" : "strict";
            Current.Renderer = _renderer.SelectedItem != null ? _renderer.SelectedItem.ToString() : "vulkan";
            Current.RenderScalePolicy = _policy.SelectedItem != null ? _policy.SelectedItem.ToString() : "quality";
            Current.Upscale = _upscale.Value;
            Current.UpscalerSharpening = _upSharp.Value;
            Current.Glow = _glow.Checked;
            Current.LensBlur = _lens.Checked;
            Current.NoiseFilter = _noise.Checked;
            Current.MotionBlur = _motion.Checked;
            Current.SharpScaling = _sharpScale.Checked;
            Current.Bilinear = _bilinear.Checked;
            Current.Fxaa = _fxaa.Checked;
            Current.Smaa = _smaa.Checked;
            Current.TextureReplacement = _texRep.Checked;
            Current.Sharpen = _cas.Value;
            Current.Mipmapping = _mip.SelectedItem != null ? _mip.SelectedItem.ToString() : "highest";
            Current.Anisotropy = _aniso.Value <= 0 ? 0 : (_aniso.Value <= 2 ? 2 : (_aniso.Value <= 4 ? 4 : (_aniso.Value <= 8 ? 8 : 16)));
            Current.RenderDistance = _rd.Value;
            Current.LodScale = _lod.Value;
            Current.ThreadedGraphics = _tg.Value;
            Current.ClearVulkanCache = _clearCache.Checked;
            Current.Fov = _fov.Value;
            Current.WeaponFov = _wfov.Value;
            Current.MouseSensitivity = _mouse.Value;
            Current.MouseYawScale = _yawScale.Value;
            Current.MousePitchScale = _pitchScale.Value;
            Current.RawMouse = _rawMouse.Checked;
            Current.InvertY = _invertY.Checked;
            Current.StickDeadzone = _stickDz.Value;
            Current.StickRange = _stickRange.Value;
            Current.MasterVolume = _volume.Value;
            Current.SkipIntro = _skipIntro.Checked;
            Current.SkipLogos = _skipLogos.Checked;
        }

        CardPanel MakeCard(string title, int w, int h)
        {
            return new CardPanel { Title = title, Size = new Size(w, h), Anchor = AnchorStyles.Top | AnchorStyles.Left };
        }

        Label MakeMuted(string text, int x, int y)
        {
            int tw = TextRenderer.MeasureText(text, new Font("Segoe UI", 8.5f)).Width + 8;
            return new Label
            {
                Text = text, AutoSize = false, Location = new Point(x, y),
                Size = new Size(Math.Max(160, tw), 16),
                ForeColor = Theme.TextSoft, BackColor = Theme.Card, Font = new Font("Segoe UI", 8.5f)
            };
        }
    }
}
