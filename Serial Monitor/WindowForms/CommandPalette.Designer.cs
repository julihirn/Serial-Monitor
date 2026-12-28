namespace Serial_Monitor {
    partial class CommandPalette {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CommandPalette));
            btngridCommands = new ODModules.ButtonGrid();
            textBox1 = new TextBox();
            sltbSearch = new ODModules.SingleLineTextBox();
            SuspendLayout();
            // 
            // btngridCommands
            // 
            btngridCommands.AllowTextWrapping = true;
            btngridCommands.BackColor = Color.FromArgb(16, 16, 16);
            btngridCommands.BackColorCheckedNorth = Color.Orange;
            btngridCommands.BackColorCheckedSouth = Color.Orange;
            btngridCommands.BackColorDownNorth = Color.DimGray;
            btngridCommands.BackColorDownSouth = Color.DimGray;
            btngridCommands.BackColorHoverNorth = Color.SkyBlue;
            btngridCommands.BackColorHoverSouth = Color.SkyBlue;
            btngridCommands.BackColorNorth = Color.White;
            btngridCommands.BackColorSouth = Color.White;
            btngridCommands.BorderColorCheckedNorth = Color.Black;
            btngridCommands.BorderColorCheckedSouth = Color.Black;
            btngridCommands.BorderColorDownNorth = Color.Black;
            btngridCommands.BorderColorDownSouth = Color.Black;
            btngridCommands.BorderColorHoverNorth = Color.Black;
            btngridCommands.BorderColorHoverSouth = Color.Black;
            btngridCommands.BorderColorNorth = Color.Black;
            btngridCommands.BorderColorShadow = Color.FromArgb(120, 0, 0, 0);
            btngridCommands.BorderColorSouth = Color.Black;
            btngridCommands.BorderRadius = 5;
            btngridCommands.ButtonMouseDown = Color.FromArgb(100, 0, 0, 0);
            btngridCommands.ButtonMouseHover = Color.FromArgb(100, 255, 255, 255);
            btngridCommands.ButtonPadding = new Padding(5, 5, 0, 0);
            btngridCommands.ButtonSize = new Size(85, 55);
            btngridCommands.CenterButtons = false;
            btngridCommands.Columns = 5;
            btngridCommands.Dock = DockStyle.Fill;
            btngridCommands.Filter = null;
            btngridCommands.FixedColumns = false;
            btngridCommands.IconInline = false;
            btngridCommands.ImageHorizontalAlignment = ODModules.ButtonTextHorizontal.Center;
            btngridCommands.ImageSize = new Size(32, 32);
            btngridCommands.Location = new Point(0, 78);
            btngridCommands.Margin = new Padding(6);
            btngridCommands.Name = "btngridCommands";
            btngridCommands.Padding = new Padding(9, 11, 9, 11);
            btngridCommands.ScrollBarMouseDown = Color.FromArgb(64, 0, 0, 0);
            btngridCommands.ScrollBarNorth = Color.DarkTurquoise;
            btngridCommands.ScrollBarSouth = Color.DeepSkyBlue;
            btngridCommands.SecondaryFont = null;
            btngridCommands.Size = new Size(509, 291);
            btngridCommands.Style = ODModules.ButtonStyle.Round;
            btngridCommands.TabIndex = 0;
            btngridCommands.TextHorizontalAlignment = ODModules.ButtonTextHorizontal.Left;
            btngridCommands.TextVerticalAlignment = ODModules.ButtonTextVertical.Middle;
            btngridCommands.VerScroll = 0;
            btngridCommands.ButtonClicked += buttonGrid1_ButtonClicked;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(30, 30, 30);
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Dock = DockStyle.Top;
            textBox1.Enabled = false;
            textBox1.ForeColor = Color.White;
            textBox1.Location = new Point(0, 46);
            textBox1.Margin = new Padding(6);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Search";
            textBox1.Size = new Size(509, 32);
            textBox1.TabIndex = 1;
            textBox1.Visible = false;
            textBox1.TextChanged += textBox1_TextChanged;
            textBox1.KeyDown += textBox1_KeyDown;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // sltbSearch
            // 
            sltbSearch.AllowShortcuts = true;
            sltbSearch.BorderColor = Color.MediumSlateBlue;
            sltbSearch.BorderSize = 1;
            sltbSearch.CaretColor = Color.Black;
            sltbSearch.Dock = DockStyle.Top;
            sltbSearch.FocusLostClearSelection = true;
            sltbSearch.Location = new Point(0, 0);
            sltbSearch.MaskArrowKeyEvents = true;
            sltbSearch.MaxLength = 65535;
            sltbSearch.Name = "sltbSearch";
            sltbSearch.Padding = new Padding(5, 0, 0, 0);
            sltbSearch.PlaceholderForeColor = Color.DimGray;
            sltbSearch.PlaceHolderText = "Search for a Command";
            sltbSearch.SelectedBackColor = Color.LightGray;
            sltbSearch.SelectedBorderColor = Color.HotPink;
            sltbSearch.SelectionColor = Color.LightBlue;
            sltbSearch.Size = new Size(509, 46);
            sltbSearch.TabIndex = 1;
            sltbSearch.TextAlign = HorizontalAlignment.Left;
            sltbSearch.TextChanged += sltbSearch_TextChanged;
            sltbSearch.KeyDown += sltbSearch_KeyDown;
            sltbSearch.MouseDown += sltbSearch_MouseDown;
            // 
            // CommandPalette
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(509, 369);
            Controls.Add(btngridCommands);
            Controls.Add(textBox1);
            Controls.Add(sltbSearch);
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Margin = new Padding(6);
            Name = "CommandPalette";
            ShowInTaskbar = false;
            Text = "Command Palette";
            TopMost = true;
            FormClosed += CommandPalette_FormClosed;
            Load += CommandPalette_Load;
            SizeChanged += CommandPalette_SizeChanged;
            VisibleChanged += CommandPalette_VisibleChanged;
            KeyDown += CommandPalette_KeyDown;
            KeyPress += CommandPalette_KeyPress;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private ODModules.ButtonGrid btngridCommands;
        private TextBox textBox1;
        private ODModules.SingleLineTextBox sltbSearch;
    }
}