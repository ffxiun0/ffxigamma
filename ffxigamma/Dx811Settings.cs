/*
 * Copyright (c) 2026 ffxiun0
 * https://opensource.org/licenses/MIT
 */
using System;
using System.IO;
using System.Windows.Forms;

namespace ffxigamma {
    public partial class Dx811Settings : Form {
        private Dx811Config config;

        public Dx811Settings() {
            InitializeComponent();
            Icon = Properties.Resources.Icon;
        }

        private void Dx811Settings_Load(object sender, EventArgs e) {
            config = LoadConfig();
            UpdateUI(config);
        }

        private Dx811Config LoadConfig() {
            try {
                return Dx811.LoadConfig();
            }
            catch (FileNotFoundException) { return new Dx811Config(); }
            catch (DirectoryNotFoundException) { return new Dx811Config(); }
            catch (InvalidOperationException) { return new Dx811Config(); }
            catch (Exception ex) {
                Popup.Exception(this, ex, Properties.Resources.ConfigLoadError);
                return new Dx811Config();
            }
        }

        private bool SaveConfig(Dx811Config config) {
            try {
                Dx811.SaveConfig(config);
                return true;
            }
            catch (Exception ex) {
                Popup.Exception(this, ex, Properties.Resources.ConfigSaveError);
                return false;
            }
        }

        private void UpdateUI(Dx811Config config) {
            uiGammaEnabled.Checked = config.GammaEnabled;
            uiGammaExponent.Text = config.GammaExponent.ToString("G17");
            uiLoggingEnabled.Checked = config.LoggingEnabled;
            uiDelayedReadback.Checked = config.DelayedReadback;
            uiGpuTiming.Checked = config.GpuTiming;
            uiShaderCache.Checked = config.ShaderCache;

            var enabled = !Dx811.IsExistsFFXIRootConfig();
            uiGammaEnabled.Enabled = enabled;
            uiGammaExponent.Enabled = enabled;
            uiLoggingEnabled.Enabled = enabled;
            uiDelayedReadback.Enabled = enabled;
            uiGpuTiming.Enabled = enabled;
            uiShaderCache.Enabled = enabled;
            uiReset.Enabled = enabled;
            uiOk.Enabled = enabled;
            if (enabled)
                uiInfo.Text = "設定は FFXI 再起動後に反映されます。";
            else
                uiInfo.Text = "FFXI のフォルダーに強制設定ファイルがあるため変更できません。";
        }

        private bool ApplyConfig(Dx811Config config) {
            double gexp;
            try {
                gexp = double.Parse(uiGammaExponent.Text);
            }
            catch (FormatException ex) {
                Popup.Error(this, ex.Message);
                return false;
            }

            config.GammaEnabled = uiGammaEnabled.Checked;
            config.GammaExponent = gexp;
            config.LoggingEnabled = uiLoggingEnabled.Checked;
            config.DelayedReadback = uiDelayedReadback.Checked;
            config.GpuTiming = uiGpuTiming.Checked;
            config.ShaderCache = uiShaderCache.Checked;

            return true;
        }

        private void uiReset_Click(object sender, EventArgs e) {
            config.Reset();
            UpdateUI(config);
        }

        private void uiOk_Click(object sender, EventArgs e) {
            if (!ApplyConfig(config))
                return;

            if (!SaveConfig(config))
                return;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
