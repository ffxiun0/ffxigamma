namespace ffxigamma {
    partial class Dx811Settings {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.uiGammaEnabled = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.uiGammaExponent = new System.Windows.Forms.TextBox();
            this.uiLoggingEnabled = new System.Windows.Forms.CheckBox();
            this.uiDelayedReadback = new System.Windows.Forms.CheckBox();
            this.uiShaderCache = new System.Windows.Forms.CheckBox();
            this.uiOk = new System.Windows.Forms.Button();
            this.uiCancel = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.uiGpuTiming = new System.Windows.Forms.CheckBox();
            this.uiReset = new System.Windows.Forms.Button();
            this.uiInfo = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiGammaEnabled
            // 
            this.uiGammaEnabled.AutoSize = true;
            this.uiGammaEnabled.Location = new System.Drawing.Point(12, 12);
            this.uiGammaEnabled.Name = "uiGammaEnabled";
            this.uiGammaEnabled.Size = new System.Drawing.Size(200, 16);
            this.uiGammaEnabled.TabIndex = 0;
            this.uiGammaEnabled.Text = "DX811 のガンマ補正を有効にする(&G)";
            this.uiGammaEnabled.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "ガンマ値(&V):";
            // 
            // uiGammaExponent
            // 
            this.uiGammaExponent.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uiGammaExponent.Location = new System.Drawing.Point(88, 34);
            this.uiGammaExponent.Name = "uiGammaExponent";
            this.uiGammaExponent.Size = new System.Drawing.Size(214, 19);
            this.uiGammaExponent.TabIndex = 2;
            // 
            // uiLoggingEnabled
            // 
            this.uiLoggingEnabled.AutoSize = true;
            this.uiLoggingEnabled.Location = new System.Drawing.Point(6, 62);
            this.uiLoggingEnabled.Name = "uiLoggingEnabled";
            this.uiLoggingEnabled.Size = new System.Drawing.Size(66, 16);
            this.uiLoggingEnabled.TabIndex = 2;
            this.uiLoggingEnabled.Text = "診断ログ";
            this.uiLoggingEnabled.UseVisualStyleBackColor = true;
            // 
            // uiDelayedReadback
            // 
            this.uiDelayedReadback.AutoSize = true;
            this.uiDelayedReadback.Location = new System.Drawing.Point(6, 18);
            this.uiDelayedReadback.Name = "uiDelayedReadback";
            this.uiDelayedReadback.Size = new System.Drawing.Size(92, 16);
            this.uiDelayedReadback.TabIndex = 0;
            this.uiDelayedReadback.Text = "遅延読み戻し";
            this.uiDelayedReadback.UseVisualStyleBackColor = true;
            // 
            // uiShaderCache
            // 
            this.uiShaderCache.AutoSize = true;
            this.uiShaderCache.Location = new System.Drawing.Point(6, 40);
            this.uiShaderCache.Name = "uiShaderCache";
            this.uiShaderCache.Size = new System.Drawing.Size(113, 16);
            this.uiShaderCache.TabIndex = 1;
            this.uiShaderCache.Text = "シェーダーキャッシュ";
            this.uiShaderCache.UseVisualStyleBackColor = true;
            // 
            // uiOk
            // 
            this.uiOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.uiOk.Location = new System.Drawing.Point(146, 214);
            this.uiOk.Name = "uiOk";
            this.uiOk.Size = new System.Drawing.Size(75, 23);
            this.uiOk.TabIndex = 6;
            this.uiOk.Text = "OK";
            this.uiOk.UseVisualStyleBackColor = true;
            this.uiOk.Click += new System.EventHandler(this.uiOk_Click);
            // 
            // uiCancel
            // 
            this.uiCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.uiCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.uiCancel.Location = new System.Drawing.Point(227, 214);
            this.uiCancel.Name = "uiCancel";
            this.uiCancel.Size = new System.Drawing.Size(75, 23);
            this.uiCancel.TabIndex = 7;
            this.uiCancel.Text = "キャンセル";
            this.uiCancel.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.uiGpuTiming);
            this.groupBox1.Controls.Add(this.uiLoggingEnabled);
            this.groupBox1.Controls.Add(this.uiDelayedReadback);
            this.groupBox1.Controls.Add(this.uiShaderCache);
            this.groupBox1.Location = new System.Drawing.Point(12, 66);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(290, 116);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "高度な設定";
            // 
            // uiGpuTiming
            // 
            this.uiGpuTiming.AutoSize = true;
            this.uiGpuTiming.Location = new System.Drawing.Point(6, 84);
            this.uiGpuTiming.Name = "uiGpuTiming";
            this.uiGpuTiming.Size = new System.Drawing.Size(121, 16);
            this.uiGpuTiming.TabIndex = 3;
            this.uiGpuTiming.Text = "GPU タイミングのログ";
            this.uiGpuTiming.UseVisualStyleBackColor = true;
            // 
            // uiReset
            // 
            this.uiReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.uiReset.Location = new System.Drawing.Point(65, 214);
            this.uiReset.Name = "uiReset";
            this.uiReset.Size = new System.Drawing.Size(75, 23);
            this.uiReset.TabIndex = 5;
            this.uiReset.Text = "全て初期化";
            this.uiReset.UseVisualStyleBackColor = true;
            this.uiReset.Click += new System.EventHandler(this.uiReset_Click);
            // 
            // uiInfo
            // 
            this.uiInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.uiInfo.AutoSize = true;
            this.uiInfo.Location = new System.Drawing.Point(10, 193);
            this.uiInfo.Name = "uiInfo";
            this.uiInfo.Size = new System.Drawing.Size(198, 12);
            this.uiInfo.TabIndex = 4;
            this.uiInfo.Text = "設定は FFXI 再起動後に反映されます。";
            // 
            // Dx811Settings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.uiCancel;
            this.ClientSize = new System.Drawing.Size(314, 249);
            this.Controls.Add(this.uiInfo);
            this.Controls.Add(this.uiReset);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.uiCancel);
            this.Controls.Add(this.uiOk);
            this.Controls.Add(this.uiGammaExponent);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.uiGammaEnabled);
            this.MinimumSize = new System.Drawing.Size(330, 288);
            this.Name = "Dx811Settings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DX811 設定";
            this.Load += new System.EventHandler(this.Dx811Settings_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox uiGammaEnabled;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox uiGammaExponent;
        private System.Windows.Forms.CheckBox uiLoggingEnabled;
        private System.Windows.Forms.CheckBox uiDelayedReadback;
        private System.Windows.Forms.CheckBox uiShaderCache;
        private System.Windows.Forms.Button uiOk;
        private System.Windows.Forms.Button uiCancel;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox uiGpuTiming;
        private System.Windows.Forms.Button uiReset;
        private System.Windows.Forms.Label uiInfo;
    }
}