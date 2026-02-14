
namespace DMXtoMIDI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ipTextBox = new TextBox();
            ipLabel = new Label();
            dmxDataGridView = new DataGridView();
            IpButton = new Button();
            subnetMaskLabel = new Label();
            subnetTextBox = new TextBox();
            MidiDeviceComboBox = new ComboBox();
            MidiLabel = new Label();
            MidiLoadButton = new Button();
            MidiStartButton = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            MidiReloadButton = new Button();
            ((System.ComponentModel.ISupportInitialize)dmxDataGridView).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // ipTextBox
            // 
            ipTextBox.Location = new Point(94, 22);
            ipTextBox.Name = "ipTextBox";
            ipTextBox.Size = new Size(100, 23);
            ipTextBox.TabIndex = 0;
            ipTextBox.Text = "0";
            // 
            // ipLabel
            // 
            ipLabel.AutoSize = true;
            ipLabel.Location = new Point(32, 25);
            ipLabel.Name = "ipLabel";
            ipLabel.Size = new Size(52, 15);
            ipLabel.TabIndex = 2;
            ipLabel.Text = "IPアドレス";
            ipLabel.Click += ipLabel_Click;
            // 
            // dmxDataGridView
            // 
            dmxDataGridView.AllowUserToAddRows = false;
            dmxDataGridView.AllowUserToDeleteRows = false;
            dmxDataGridView.AllowUserToResizeColumns = false;
            dmxDataGridView.AllowUserToResizeRows = false;
            dmxDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dmxDataGridView.Location = new Point(404, 32);
            dmxDataGridView.MultiSelect = false;
            dmxDataGridView.Name = "dmxDataGridView";
            dmxDataGridView.ReadOnly = true;
            dmxDataGridView.RowHeadersVisible = false;
            dmxDataGridView.Size = new Size(177, 393);
            dmxDataGridView.TabIndex = 3;
            // 
            // IpButton
            // 
            IpButton.Location = new Point(217, 22);
            IpButton.Name = "IpButton";
            IpButton.Size = new Size(75, 65);
            IpButton.TabIndex = 4;
            IpButton.Text = "適用";
            IpButton.UseVisualStyleBackColor = true;
            IpButton.Click += IpButton_Click;
            // 
            // subnetMaskLabel
            // 
            subnetMaskLabel.AutoSize = true;
            subnetMaskLabel.Location = new Point(6, 67);
            subnetMaskLabel.Name = "subnetMaskLabel";
            subnetMaskLabel.Size = new Size(78, 15);
            subnetMaskLabel.TabIndex = 5;
            subnetMaskLabel.Text = "サブネットマスク";
            // 
            // subnetTextBox
            // 
            subnetTextBox.Location = new Point(94, 64);
            subnetTextBox.Name = "subnetTextBox";
            subnetTextBox.Size = new Size(100, 23);
            subnetTextBox.TabIndex = 6;
            subnetTextBox.Text = "0";
            // 
            // MidiDeviceComboBox
            // 
            MidiDeviceComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            MidiDeviceComboBox.FormattingEnabled = true;
            MidiDeviceComboBox.Location = new Point(63, 33);
            MidiDeviceComboBox.MaxDropDownItems = 12;
            MidiDeviceComboBox.Name = "MidiDeviceComboBox";
            MidiDeviceComboBox.Size = new Size(144, 23);
            MidiDeviceComboBox.TabIndex = 7;
            // 
            // MidiLabel
            // 
            MidiLabel.AutoSize = true;
            MidiLabel.Location = new Point(15, 36);
            MidiLabel.Name = "MidiLabel";
            MidiLabel.Size = new Size(44, 15);
            MidiLabel.TabIndex = 8;
            MidiLabel.Text = "デバイス";
            // 
            // MidiLoadButton
            // 
            MidiLoadButton.Location = new Point(217, 32);
            MidiLoadButton.Name = "MidiLoadButton";
            MidiLoadButton.Size = new Size(75, 24);
            MidiLoadButton.TabIndex = 9;
            MidiLoadButton.Text = "更新";
            MidiLoadButton.UseVisualStyleBackColor = true;
            MidiLoadButton.Click += MidiLoadButton_Click;
            // 
            // MidiStartButton
            // 
            MidiStartButton.Location = new Point(91, 339);
            MidiStartButton.Name = "MidiStartButton";
            MidiStartButton.Size = new Size(75, 55);
            MidiStartButton.TabIndex = 10;
            MidiStartButton.Text = "接続";
            MidiStartButton.UseVisualStyleBackColor = true;
            MidiStartButton.Click += MidiStartButton_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(subnetMaskLabel);
            groupBox1.Controls.Add(subnetTextBox);
            groupBox1.Controls.Add(ipTextBox);
            groupBox1.Controls.Add(ipLabel);
            groupBox1.Controls.Add(IpButton);
            groupBox1.Location = new Point(42, 43);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(298, 100);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "Art-Net";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(MidiDeviceComboBox);
            groupBox2.Controls.Add(MidiLabel);
            groupBox2.Controls.Add(MidiLoadButton);
            groupBox2.Location = new Point(42, 207);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(298, 82);
            groupBox2.TabIndex = 12;
            groupBox2.TabStop = false;
            groupBox2.Text = "MIDI";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // MidiReloadButton
            // 
            MidiReloadButton.Location = new Point(231, 339);
            MidiReloadButton.Name = "MidiReloadButton";
            MidiReloadButton.Size = new Size(75, 55);
            MidiReloadButton.TabIndex = 13;
            MidiReloadButton.Text = "MIDI更新";
            MidiReloadButton.UseVisualStyleBackColor = true;
            MidiReloadButton.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(601, 443);
            Controls.Add(MidiReloadButton);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(MidiStartButton);
            Controls.Add(dmxDataGridView);
            Name = "Form1";
            Text = " DMX Converter";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dmxDataGridView).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox ipTextBox;
        private Label ipLabel;
        private DataGridView dmxDataGridView;
        private Button IpButton;
        private Label subnetMaskLabel;
        private TextBox subnetTextBox;
        private ComboBox MidiDeviceComboBox;
        private Label MidiLabel;
        private Button MidiLoadButton;
        private Button MidiStartButton;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button MidiReloadButton;
    }
}
